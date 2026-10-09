"""Damage duplication keeps native modifiers/listeners while leaving non-damage effects and payment single."""
import argparse
from pathlib import Path
from protocol import Session


def first_target(s):
    return next(e for e in s.combat()['enemies'] if e['targetable'])


def hp_of(s, uid):
    return next(e['hp'] for e in s.combat()['enemies'] if e['uid'] == uid)


def check_modifiers(s):
    s.clean('Light')
    s.power('ForThePeoplePower')
    s.power('StrengthPower', 2)
    s.power('VigorPower', 3)
    s.power('RagePower', 3)
    s.rpc('debug_console', {'command': 'power VULNERABLE_POWER 2 1'})
    s.rpc('debug_console', {'command': 'power THORNS_POWER 1 1'})
    s.raw('TWIN_STRIKE')
    before = s.probe('snapshot')
    combat = s.combat()
    target = first_target(s)
    s.play_raw('TWIN_STRIKE')
    after = s.probe('snapshot')
    assert target['hp'] - hp_of(s, target['uid']) == 60, 'each of four hits must keep Strength, Vigor and Vulnerable'
    assert combat['hp'] - s.combat()['hp'] == 4, 'native Thorns must observe all four real hits'
    assert not s.has_power('VIGOR_POWER'), 'Vigor must be consumed through the native attack lifecycle'
    assert s.combat()['block'] == 3, 'AfterCardPlayed Rage ran more than once'
    assert after['energy'] == before['energy'] - 1 and after['next'] == 'Heavy'
    s.rpc('debug_console', {'command': 'power THORNS_POWER -1 1'})
    print('PASS multi-hit duplication: four modified hits and four native damage callbacks, one payment and one non-damage card callback')


def check_extra_segment(s):
    s.clean('Heavy')
    s.power('ForThePeoplePower')
    s.power('StrengthPower', 2)
    s.spawn('TECHNIQUE_STRIKE')
    before = s.probe('snapshot')
    target = first_target(s)
    s.play('TECHNIQUE_STRIKE')
    after = s.probe('snapshot')
    assert target['hp'] - hp_of(s, target['uid']) == 22, 'both main and independent Heavy damage segments must duplicate'
    assert s.amount('TECHNIQUE_STRIKE_POWER') == 1, 'non-damage global discount was duplicated'
    assert sum(c['id'].endswith('TECHNIQUE_STRIKE') for c in after['piles']['Exhaust']) == 1
    assert after['heavy'] == before['heavy'] + 1 and after['energy'] == before['energy'] - 1
    print('PASS independent segments: main and Heavy damage duplicate, discount/self-exhaust/parity/payment remain single')


def check_draw(s):
    s.clean('Light')
    s.power('ForThePeoplePower')
    s.raw('POMMEL_STRIKE')
    s.raw('DEFLECT', 'Draw', 3)
    before = s.probe('snapshot')
    target = first_target(s)
    s.play_raw('POMMEL_STRIKE')
    after = s.probe('snapshot')
    assert target['hp'] - hp_of(s, target['uid']) == 18
    assert after['drawn'] == before['drawn'] + 1 and len(after['piles']['Hand']) == 1
    assert after['energy'] == before['energy'] - 1 and after['next'] == 'Heavy'
    print('PASS damage with Draw: native damage duplicates, draw/history/payment/parity occur only once')


def check_non_strike_aoe(s):
    s.fight('SLIMES_NORMAL')
    s.clean('Light')
    s.power('ForThePeoplePower')
    s.power('RagePower', 3)
    s.spawn('FROSTSTORM_SWEEP')
    before = s.probe('snapshot')
    targets = {e['uid']: e['hp'] for e in s.combat()['enemies']}
    s.play('FROSTSTORM_SWEEP')
    after = s.probe('snapshot')
    enemies = s.combat()['enemies']
    assert all(targets[e['uid']] - e['hp'] == 10 for e in enemies), enemies
    assert all(sum(p['amount'] for p in e['powers'] if p['id'] == 'POWER.VULNERABLE_POWER') == 1 for e in enemies)
    assert after['energy'] == before['energy'] - 2 and after['next'] == 'Heavy'
    assert s.combat()['block'] == 3
    print('PASS non-Strike AoE: damage/side effect/payment remain single for every target')


def check_non_strike_random(s):
    s.fight('SLIMES_NORMAL')
    s.clean('Light')
    s.power('ForThePeoplePower')
    s.raw('SWORD_BOOMERANG')
    before = s.probe('snapshot')
    total_hp = sum(e['hp'] for e in s.combat()['enemies'])
    s.play_raw('SWORD_BOOMERANG')
    after = s.probe('snapshot')
    assert total_hp - sum(e['hp'] for e in s.combat()['enemies']) == 9
    assert after['energy'] == before['energy'] - 1 and after['next'] == 'Heavy'
    print('PASS non-Strike random multi-hit: three native random hits retain total nine damage')


def check_first_hit_kill(s):
    s.fight('SLIMES_NORMAL')
    s.clean('Light')
    target = first_target(s)
    s.rpc('debug_console', {'command': f'damage {target["hp"] - 5} 1'})
    target = first_target(s)
    assert target['hp'] == 5, target
    s.power('ForThePeoplePower')
    s.power('RagePower', 3)
    s.raw('POMMEL_STRIKE')
    s.raw('DEFLECT', 'Draw', 3)
    before = s.probe('snapshot')
    survivors = {e['uid']: e['hp'] for e in s.combat()['enemies'] if e['uid'] != target['uid']}
    s.play_raw('POMMEL_STRIKE')
    after = s.probe('snapshot')
    enemies = s.combat()['enemies']
    assert not any(e['uid'] == target['uid'] and e['alive'] for e in enemies), enemies
    assert all(e['hp'] == survivors[e['uid']] for e in enemies if e['uid'] in survivors), enemies
    assert after['drawn'] == before['drawn'] + 1 and len(after['piles']['Hand']) == 1
    assert after['energy'] == before['energy'] - 1 and after['next'] == 'Heavy'
    assert s.combat()['block'] == 3
    print('PASS first-hit kill: no retargeted damage; Draw/Rage/payment/card history run once')


def run(port, evidence, checkpoint, targets_only=False):
    with evidence.open('w') as log:
        s = Session(port, log)
        s.rpc('load_checkpoint', {'path': str(checkpoint.resolve())})
        if not targets_only:
            s.fight()
            check_modifiers(s)
            check_extra_segment(s)
            check_draw(s)
        check_non_strike_aoe(s)
        check_non_strike_random(s)
        check_first_hit_kill(s)


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--port', type=int, required=True)
    p.add_argument('--evidence', type=Path, required=True)
    p.add_argument('--checkpoint', type=Path, required=True)
    p.add_argument('--targets-only', action='store_true')
    args = p.parse_args()
    run(args.port, args.evidence, args.checkpoint, args.targets_only)
