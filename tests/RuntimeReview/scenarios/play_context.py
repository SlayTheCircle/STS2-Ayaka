"""Actual nested auto-play and replay protect CardPlay identity and multi-hit registration."""
import argparse
from pathlib import Path
from protocol import Session


def target_hp(s):
    return next(e['hp'] for e in s.combat()['enemies'] if e['targetable'])


def check_replay(s):
    s.clean('Light')
    s.power('BladeResolvePower', 4)
    s.power('DuplicationPower')
    s.raw('STRIKE_IRONCLAD')
    before = s.probe('snapshot')
    hp = target_hp(s)
    s.play_raw('STRIKE_IRONCLAD')
    after = s.probe('snapshot')
    assert hp - target_hp(s) == 16, 'replay should be Light 6 followed by granted Heavy 10'
    assert after['heavy'] == before['heavy'] + 1, 'extra CardPlay lost or duplicated its Heavy registration'
    assert after['energy'] == before['energy'] - 1, 'replay charged resources again'
    assert after['next'] == 'Light', 'both actual plays must advance history'
    print('PASS replay: one model has two distinct plays, separate parity and one real Heavy registration')


def check_nested(s):
    s.clean('Light')
    s.power('BladeResolvePower', 4)
    s.power('MutualBenefitPower')
    s.power('MaintenanceOilPower')
    s.raw('STRIKE_IRONCLAD', 'Draw')
    s.raw('HAVOC')
    before = s.probe('snapshot')
    hp = target_hp(s)
    s.play_raw('HAVOC')
    after = s.probe('snapshot')
    assert hp - target_hp(s) == 18, 'nested Strike must inherit the deferred dual/oil, not the outer no-effect context'
    assert after['heavy'] == before['heavy'] + 3
    assert after['light'] == before['light']
    assert after['energy'] == before['energy'] - 1, 'auto-play refunded or spent resources'
    assert after['next'] == 'Light'
    s.raw('STRIKE_IRONCLAD')
    hp = target_hp(s)
    s.play_raw('STRIKE_IRONCLAD')
    assert hp - target_hp(s) == 6, 'completed nested context contaminated the next card'
    assert s.probe('snapshot')['heavy'] == after['heavy']
    print('PASS nested auto-play: deferred marker resolves in the child, context clears and the next preview/play stays clean')


def check_multi_hit(s):
    s.clean('Heavy')
    s.power('BladeResolvePower', 4)
    s.raw('TWIN_STRIKE')
    before = s.probe('snapshot')
    hp = target_hp(s)
    s.play_raw('TWIN_STRIKE')
    after = s.probe('snapshot')
    assert hp - target_hp(s) == 18, 'both real hits must receive the granted bonus'
    assert after['heavy'] == before['heavy'] + 1, 'multiple damage hook queries registered one play more than once'
    print('PASS multi-hit: granted damage applies to both hits and registers only one Heavy effect')


def run(port, evidence):
    with evidence.open('w') as log:
        s = Session(port, log)
        check_replay(s)
        check_nested(s)
        check_multi_hit(s)


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--port', type=int, required=True)
    p.add_argument('--evidence', type=Path, required=True)
    args = p.parse_args()
    run(args.port, args.evidence)
