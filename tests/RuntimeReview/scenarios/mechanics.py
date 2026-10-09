"""Actual payment, granted-effect, draw and damage-only cases; a prepared isolated combat is required."""
import argparse
import time
from pathlib import Path
from protocol import Session

def check_payment(s):
    # Pre-payment usability, no refund, and no preview side effects.
    s.clean('Heavy')
    s.spawn('TECHNIQUE_STRIKE')
    s.probe('energy', amount=1)
    card = s.combat()['hand'][0]
    assert card['cost'] == 1 and card['can_play'], card
    before = s.probe('snapshot')
    s.play('TECHNIQUE_STRIKE')
    after = s.probe('snapshot')
    assert after['energy'] == 0 and after['heavy'] == before['heavy'] + 1, after
    assert any(c['id'].endswith('TECHNIQUE_STRIKE') for c in after['piles']['Exhaust']), after
    s.clean('Light')
    s.spawn('TECHNIQUE_STRIKE')
    s.probe('energy', amount=1)
    card = s.combat()['hand'][0]
    assert card['cost'] == 2 and not card['can_play'], card
    s.clean('Light')
    s.power('MutualBenefitPower')
    s.power('MaintenanceOilPower')
    s.spawn('TECHNIQUE_STRIKE')
    s.probe('energy', amount=1)
    before = s.probe('snapshot')
    for _ in range(6):
        assert s.combat()['hand'][0]['cost'] == 0
    assert s.has_power('MUTUAL_BENEFIT_POWER') and s.has_power('MAINTENANCE_OIL_POWER')
    assert s.probe('snapshot') == before, 'preview changed counts, piles or energy'
    s.play('TECHNIQUE_STRIKE')
    after = s.probe('snapshot')
    assert after['energy'] == 1 and after['heavy'] == before['heavy'] + 3, after
    assert not s.has_power('MUTUAL_BENEFIT_POWER') and not s.has_power('MAINTENANCE_OIL_POWER')
    print('PASS Technique Strike: actual pre-payment reduction, Light refusal, dual/oil 0-cost and pure previews')


def check_eligibility(s):
    s.clean('Light')
    s.power('MutualBenefitPower')
    s.spawn('BLADE_ECHO')
    s.play('BLADE_ECHO')
    assert s.has_power('MUTUAL_BENEFIT_POWER'), 'teaching-only card consumed pending dual'
    s.power('HeronDanceVeilPower')
    s.spawn('FROSTWIND_HOWL')
    before = s.probe('snapshot')
    s.play('FROSTWIND_HOWL')
    after = s.probe('snapshot')
    assert not s.has_power('MUTUAL_BENEFIT_POWER'), 'suppressed non-parity card failed to swallow dual'
    assert (after['light'], after['heavy']) == (before['light'], before['heavy'])
    print('PASS dual eligibility: meta card defers; suppression consumes even without an executable side')


def check_granted_heavy(s):
    s.clean('Light')
    s.power('BladeResolvePower', 4)
    s.power('MutualBenefitPower')
    s.power('MaintenanceOilPower')
    s.raw('STRIKE_IRONCLAD')
    before = s.probe('snapshot')
    initial_hp = s.combat()['enemies'][0]['hp']
    assert s.combat()['hand'][0]['stats']['damage'] == 18, s.combat()['hand'][0]
    s.play_raw('STRIKE_IRONCLAD')
    after = s.probe('snapshot')
    assert initial_hp - s.combat()['enemies'][0]['hp'] == 18
    assert after['heavy'] == before['heavy'] + 3, after
    s.clean('Heavy')
    s.power('BladeResolvePower', 4)
    s.power('HeronDanceVeilPower')
    s.raw('STRIKE_IRONCLAD')
    before = s.probe('snapshot')
    initial_hp = s.combat()['enemies'][0]['hp']
    assert s.combat()['hand'][0]['stats']['damage'] == 6
    s.play_raw('STRIKE_IRONCLAD')
    assert initial_hp - s.combat()['enemies'][0]['hp'] == 6
    assert s.probe('snapshot')['heavy'] == before['heavy']
    s.clean('Light')
    s.power('WeakPointDefensePower', 4)
    s.power('MutualBenefitPower')
    s.power('MaintenanceOilPower')
    s.raw('DEFEND_IRONCLAD')
    before = s.probe('snapshot')
    assert s.combat()['hand'][0]['stats']['block'] == 17
    s.play_raw('DEFEND_IRONCLAD')
    assert s.combat()['block'] == 17
    assert s.probe('snapshot')['heavy'] == before['heavy'] + 3
    print('PASS granted Heavy: actual/preview damage and block, oil magnification, suppression and one-play registration')


def check_directed_draw(s):
    # Directed Draw must leave nonmatching draw order intact and emit actual draw history.
    s.clean()
    s.power('BinghuaBrilliancePower')
    s.raw('SLIMED', 'Draw')
    s.raw('DEFEND_IRONCLAD', 'Draw')
    s.raw('WOUND', 'Draw')
    s.raw('STRIKE_IRONCLAD')
    before = s.probe('snapshot')
    s.play_raw('STRIKE_IRONCLAD')
    after = s.probe('snapshot')
    assert after['drawn'] == before['drawn'] + 1
    assert [c['id'] for c in after['piles']['Draw']] == ['SLIMED', 'WOUND']
    assert [c['id'] for c in after['piles']['Hand']] == ['DEFEND_IRONCLAD']
    s.clean()
    s.power('BinghuaBrilliancePower')
    s.raw('SLIMED', 'Draw')
    s.raw('DEFEND_IRONCLAD', 'Discard')
    s.raw('STRIKE_IRONCLAD')
    before = s.probe('snapshot')
    s.play_raw('STRIKE_IRONCLAD')
    after = s.probe('snapshot')
    assert after['drawn'] == before['drawn'] + 1
    assert [c['id'] for c in after['piles']['Hand']] == ['DEFEND_IRONCLAD']
    s.clean()
    s.power('BinghuaBrilliancePower')
    s.power('NoDrawPower')
    s.raw('SLIMED', 'Draw')
    s.raw('DEFEND_IRONCLAD', 'Discard')
    s.raw('STRIKE_IRONCLAD')
    before = s.probe('snapshot')
    s.play_raw('STRIKE_IRONCLAD')
    after = s.probe('snapshot')
    assert after['drawn'] == before['drawn']
    assert after['piles']['Draw'] == before['piles']['Draw']
    assert after['piles']['Discard'][0]['id'] == 'DEFEND_IRONCLAD'
    s.clean()
    s.power('BinghuaBrilliancePower')
    s.raw('SLIMED', 'Hand', 9)
    s.raw('POMMEL_STRIKE')
    s.raw('WOUND', 'Draw')
    s.raw('SLIMED', 'Draw')
    s.raw('DEFEND_IRONCLAD', 'Discard')
    before = s.probe('snapshot')
    s.play_raw('POMMEL_STRIKE')
    after = s.probe('snapshot')
    assert after['drawn'] == before['drawn'] + 1, 'full hand allowed an additional directed draw'
    assert [c['id'] for c in after['piles']['Draw']] == ['SLIMED'], 'full hand reshuffled a nontarget pile'
    assert after['piles']['Discard'][0]['id'] == 'DEFEND_IRONCLAD'
    s.clean()
    s.power('BinghuaBrilliancePower')
    s.raw('SLIMED', 'Draw')
    s.raw('WOUND', 'Discard')
    s.raw('STRIKE_IRONCLAD')
    before = s.probe('snapshot')
    s.play_raw('STRIKE_IRONCLAD')
    after = s.probe('snapshot')
    assert after['drawn'] == before['drawn'] and after['all_cards'] == before['all_cards']
    assert after['piles']['Draw'] == before['piles']['Draw']
    print('PASS directed draw: history, stable nonmatch order, discard search, no-draw and no-target behavior')


def check_damage_only(s):
    s.clean('Light')
    s.power('ForThePeoplePower')
    s.spawn('AYAKA_STRIKE')
    assert 'Ethereal' in s.combat()['hand'][0]['keywords'], s.combat()['hand'][0]
    before = s.probe('snapshot')
    initial_hp = s.combat()['enemies'][0]['hp']
    s.play('AYAKA_STRIKE')
    after = s.probe('snapshot')
    assert initial_hp - s.combat()['enemies'][0]['hp'] == 6, 'Light Strike should hit for 3 twice'
    assert after['light'] == before['light'] + 1, 'damage copy became a second card play/parity effect'
    assert after['energy'] == before['energy'] - 1
    print('PASS For the People: new-card Ethereal and copied damage without additional play, parity or payment')


def check_extra_damage(s):
    s.clean('Heavy')
    s.spawn('SWORD_SHADOW_BLUR')
    initial_hp = s.combat()['enemies'][0]['hp']
    s.play('SWORD_SHADOW_BLUR')
    assert initial_hp - s.combat()['enemies'][0]['hp'] == 14, '5 + independent 9 must total 14'
    print('PASS Sword Shadow Blur: separate Heavy damage is added to the main hit')


def run(port, evidence):
    with evidence.open('w') as log:
        s = Session(port, log)
        check_payment(s)
        check_eligibility(s)
        check_granted_heavy(s)
        check_directed_draw(s)
        check_damage_only(s)
        check_extra_damage(s)


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--port', required=True, type=int)
    p.add_argument('--evidence', required=True, type=Path)
    args = p.parse_args()
    run(args.port, args.evidence)
