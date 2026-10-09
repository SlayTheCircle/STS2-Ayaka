"""Real cost/trigger combinations protect first-Heavy echo, suppression, oil and parity listener counts."""
import argparse
from pathlib import Path
from protocol import Session


def vulnerable(s):
    return [sum(p['amount'] for p in e['powers'] if p['id'] == 'POWER.VULNERABLE_POWER')
            for e in s.combat()['enemies'] if e['targetable']]


def check_heavy(s, kind, modifiers, fires, cost):
    s.fight('SLIMES_NORMAL')
    s.clean(kind)
    s.power('BladeFinessePower')
    for name in modifiers:
        s.power(name)
    s.spawn('TECHNIQUE_STRIKE')
    s.probe('energy', amount=max(1, cost))
    before = s.probe('snapshot')
    hp = s.combat()['enemies'][0]['hp']
    for _ in range(4):
        card = s.combat()['hand'][0]
        assert card['cost'] == cost and card['can_play'], card
    assert s.probe('snapshot') == before, 'combined previews changed state'
    s.play('TECHNIQUE_STRIKE')
    after = s.probe('snapshot')
    assert after['energy'] == before['energy'] - cost
    assert hp - s.combat()['enemies'][0]['hp'] == 4 + 3 * fires
    assert after['heavy'] == fires and after['light'] == 0
    assert all(n == fires for n in vulnerable(s)), 'listener count diverged from actual Heavy fires'
    assert not s.has_power('MUTUAL_BENEFIT_POWER')
    if 'MaintenanceOilPower' in modifiers:
        assert s.has_power('MAINTENANCE_OIL_POWER') == (fires == 0)
    location = 'Exhaust' if fires else 'Discard'
    assert any(c['id'].endswith('TECHNIQUE_STRIKE') for c in after['piles'][location])
    print('PASS payment combination:', kind, modifiers, 'fires=', fires, 'cost=', cost)


def check_auto(s):
    s.fight('SLIMES_NORMAL')
    s.clean('Light')
    for name in ('BladeEchoPower', 'MaintenanceOilPower', 'MutualBenefitPower', 'BladeFinessePower'):
        s.power(name)
    s.spawn('TECHNIQUE_STRIKE', 'Draw')
    s.raw('HAVOC')
    s.probe('energy', amount=1)
    hp = sum(e['hp'] for e in s.combat()['enemies'])
    s.play_raw('HAVOC')
    after = s.probe('snapshot')
    assert after['energy'] == 0 and after['heavy'] == 4
    assert hp - sum(e['hp'] for e in s.combat()['enemies']) == 16, 'random auto-target must lose exactly the child damage in total'
    assert all(n == 4 for n in vulnerable(s))
    assert not s.has_power('MAINTENANCE_OIL_POWER') and not s.has_power('MUTUAL_BENEFIT_POWER')
    print('PASS free auto-play: oil/dual/echo child fires four times without spending or refunding child energy')


def check_light_listeners(s):
    s.fight('SLIMES_NORMAL')
    s.clean('Light')
    for name in ('MaintenanceOilPower', 'LightRulesHeavyPower', 'ComboMomentumPower'):
        s.power(name)
    s.spawn('FROSTGUARD_SLASH')
    before = s.probe('snapshot')
    s.play('FROSTGUARD_SLASH')
    after = s.probe('snapshot')
    assert after['light'] == 3 and after['heavy'] == 0
    assert after['energy'] == before['energy'], 'first-Light energy should pay once even under oil'
    assert s.amount('COMBO_MOMENTUM_STRENGTH_POWER') == 3
    assert after['generated_gates'] == before['generated_gates'] + 3
    s.raw('DEFLECT')
    s.play_raw('DEFLECT')
    s.spawn('FROSTGUARD_SLASH')
    before = s.probe('snapshot')
    s.play('FROSTGUARD_SLASH')
    after = s.probe('snapshot')
    assert after['light'] == 4 and after['energy'] == before['energy'] - 1
    assert s.amount('COMBO_MOMENTUM_STRENGTH_POWER') == 4
    print('PASS Light listeners: oil fires each listener three times, first-Light energy pays once and never repeats later in the turn')


def run(port, evidence):
    with evidence.open('w') as log:
        s = Session(port, log)
        check_heavy(s, 'Heavy', ('BladeEchoPower',), 2, 0)
        check_heavy(s, 'Heavy', ('BladeEchoPower', 'MaintenanceOilPower'), 4, 0)
        check_heavy(s, 'Light', ('BladeEchoPower', 'MutualBenefitPower'), 2, 0)
        check_heavy(s, 'Heavy', ('BladeEchoPower', 'MaintenanceOilPower', 'MutualBenefitPower', 'HeronDanceVeilPower'), 0, 2)
        check_auto(s)
        check_light_listeners(s)


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--port', type=int, required=True)
    p.add_argument('--evidence', type=Path, required=True)
    args = p.parse_args()
    run(args.port, args.evidence)
