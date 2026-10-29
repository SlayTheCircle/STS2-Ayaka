"""Actual partial/max choices, independent piles, and recovery cost are observed after native actions."""
import argparse
from pathlib import Path
from protocol import Session


def choose(s, response, entries):
    options = s.choice(response)['options']
    selected = []
    for entry in entries:
        card = next(c for c in options if c['id'].endswith(entry) and c['uid'] not in selected)
        selected.append(card['uid'])
    return s.rpc('select_cards', {'cards': selected})


def check_quantity_payout(s):
    for count in (1, 2, 3):
        s.clean()
        s.spawn('AYAKA_DEFEND', count=count)
        s.spawn('SNOWBOUND_GATE')
        before = s.probe('snapshot')
        choose(s, s.play('SNOWBOUND_GATE'), ['AYAKA_DEFEND'] * count)
        after = s.probe('snapshot')
        assert len(after['piles']['Exhaust']) == count
        assert after['drawn'] == before['drawn'] + count
        assert len(after['piles']['Hand']) == count
    print('PASS selected quantity: Snowbound Gate draws for actual 1, middle and maximum exhaust amounts (max 3)')


def check_independent_piles(s):
    s.clean()
    s.spawn('AYAKA_DEFEND', 'Draw', 2)
    s.spawn('AYAKA_STRIKE', 'Discard', 2)
    s.probe('spawn', entry='STS2_AYAKA_CARD_HERON_COMPASSION', pile='Hand', upgrade=True)
    before = s.probe('snapshot')
    response = choose(s, s.play('HERON_COMPASSION'), [])
    choose(s, response, ['AYAKA_STRIKE', 'AYAKA_STRIKE'])
    after = s.probe('snapshot')
    assert len(after['piles']['Exhaust']) == 2
    # 2026-10-27 平衡:每组奖励由抽1张牌改为恢复1点能量;1费打出+1回能=能量持平,且不再抽牌。
    assert after['drawn'] == before['drawn']
    assert after['energy'] == before['energy']
    assert s.combat()['block'] == 8, s.combat()['block']
    assert len(after['piles']['Hand']) == 0
    print('PASS independent piles: skipping draw-pile choice still allows a real discard-pile choice and payout')


def check_recovered_cost(s):
    s.clean('Heavy')
    s.spawn('AYAKA_DEFEND')
    s.spawn('AYAKA_STRIKE', 'Discard', 2)
    s.spawn('AYAKA_DEFEND', 'Discard')
    s.spawn('IAI_DRAW')
    response = choose(s, s.play('IAI_DRAW'), ['AYAKA_STRIKE'])
    s.zero(response, 'IAI_DRAW')
    recovered = next(c for c in s.combat()['hand'] if c['id'].endswith('AYAKA_STRIKE'))
    other = next(c for c in s.rpc('get_pile', {'pile': 'discard'})['cards'] if c['id'].endswith('AYAKA_STRIKE'))
    assert recovered['cost'] == 0 and other['cost'] == 1, (recovered, other)
    # First-play cleanup removes the recovery discount; a fresh recovery grants it again.
    uid = recovered['uid']
    s.play('AYAKA_STRIKE')
    restored = next(c for c in s.rpc('get_pile', {'pile': 'discard'})['cards'] if c['uid'] == uid)
    assert restored['cost'] == 1, restored
    s.spawn('IAI_DRAW')
    response = s.play('IAI_DRAW')
    response = s.rpc('select_cards', {'cards': [uid]})
    s.zero(response, 'IAI_DRAW')
    recovered = next(c for c in s.combat()['hand'] if c['uid'] == uid)
    assert recovered['cost'] == 0, recovered
    s.rpc('end_turn')
    s.wait_play()
    all_cards = s.combat()['hand'] + s.rpc('get_pile', {'pile': 'discard'})['cards'] + s.rpc('get_pile', {'pile': 'draw'})['cards']
    restored = next(c for c in all_cards if c['uid'] == uid)
    assert restored['cost'] == 1, restored  # 2026-10-27 平衡:免费窗口限本回合,回合末清理恢复原费用。
    print('PASS Iai recovery: only selected instance becomes 0, clears after one play, and expires at end of turn when unplayed')


def run(port, evidence):
    with evidence.open('w') as log:
        s = Session(port, log)
        check_quantity_payout(s)
        check_independent_piles(s)
        check_recovered_cost(s)


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--port', required=True, type=int)
    p.add_argument('--evidence', required=True, type=Path)
    args = p.parse_args()
    run(args.port, args.evidence)
