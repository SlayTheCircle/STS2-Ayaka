"""Actual CardPlay/Draw hooks, derived damage and simultaneous damage/replay/relic listeners."""
import argparse
from pathlib import Path
from ..protocol import Session


def check_directed_hooks(s, target_pile):
    s.fight('SLIMES_NORMAL')
    s.prepare()
    s.power('BinghuaBrilliancePower')
    s.power('ForThePeoplePower')
    s.power('SpeedsterPower', 3)
    s.power('CorrosiveWavePower', 2)
    s.raw('WOUND', 'Draw')
    s.raw('DEFEND_IRONCLAD', target_pile)
    s.raw('STRIKE_IRONCLAD')
    before = s.probe('snapshot')
    targets = s.combat()['enemies']
    target_uid = next(e['uid'] for e in targets if e['targetable'])
    hp = {e['uid']: e['hp'] for e in targets}
    s.play_raw('STRIKE_IRONCLAD')
    after = s.probe('snapshot')
    assert after['drawn'] == before['drawn'] + 1
    assert [c['id'] for c in after['piles']['Hand']] == ['DEFEND_IRONCLAD']
    assert [c['id'] for c in after['piles']['Draw']] == ['WOUND']
    for enemy in s.combat()['enemies']:
        assert hp[enemy['uid']] - enemy['hp'] == (15 if enemy['uid'] == target_uid else 3)
        assert sum(p['amount'] for p in enemy['powers'] if p['id'] == 'POWER.POISON_POWER') == 2
    assert after['energy'] == before['energy'] - 1 and after['next'] == 'Heavy'
    assert s.amount('HERON_HAIRPIN_DEXTERITY_POWER') == 1
    print('PASS directed Draw hooks:', target_pile, 'one Draw, Speedster/CorrosiveWave once, no duplicate derived damage')


def check_calm_replay_relic(s):
    s.fight('SLIMES_NORMAL')
    s.prepare()
    s.power('ForThePeoplePower')
    s.power('CalmFocusPower', 2)
    s.power('DuplicationPower')
    s.rpc('debug_console', {'command': 'damage 9 0'})
    s.raw('WOUND', 'Draw', 10)
    s.raw('STRIKE_IRONCLAD')
    before = s.probe('snapshot')
    combat = s.combat()
    target = next(e for e in combat['enemies'] if e['targetable'])
    s.zero(s.play_raw('STRIKE_IRONCLAD'), 'CALM_FOCUS_POWER', choices=4)
    after = s.probe('snapshot')
    current = s.combat()
    assert target['hp'] - next(e['hp'] for e in current['enemies'] if e['uid'] == target['uid']) == 24
    assert current['hp'] == combat['hp'] + 8
    assert after['drawn'] == before['drawn'] + 8 and len(after['piles']['Hand']) == 8
    assert after['energy'] == before['energy'] - 1 and after['next'] == 'Light'
    assert after['light'] == before['light'] and after['heavy'] == before['heavy']
    assert s.amount('HERON_HAIRPIN_DEXTERITY_POWER') == 1
    assert 'card_select' not in s.rpc('get_state')
    print('PASS simultaneous replay/damage/Calm/relic: four damage callbacks, eight heal/Draw, four optional choices, one payment and one relic award')


def run(port, evidence, checkpoint):
    with evidence.open('w') as log:
        s = Session(port, log)
        s.rpc('load_checkpoint', {'path': str(checkpoint.resolve())})
        check_directed_hooks(s, 'Draw')
        check_directed_hooks(s, 'Discard')
        check_calm_replay_relic(s)


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--port', type=int, required=True)
    p.add_argument('--evidence', type=Path, required=True)
    p.add_argument('--checkpoint', type=Path, required=True)
    args = p.parse_args()
    run(args.port, args.evidence, args.checkpoint)
