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
    # 2026-10-27 平衡:弱点防御光环改无条件独立 Power,防御牌不再参与轻重结算
    s.clean('Light')
    s.power('WeakPointDefenseAuraPower', 4)
    s.raw('DEFEND_IRONCLAD')
    before = s.probe('snapshot')
    assert s.combat()['hand'][0]['stats']['block'] == 9
    s.play_raw('DEFEND_IRONCLAD')
    assert s.combat()['block'] == 9
    assert s.probe('snapshot')['heavy'] == before['heavy']
    print('PASS granted Heavy and unconditional parry aura: actual/preview damage and block, oil magnification, suppression and one-play registration')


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
    # Mirror 0.3.0 试玩反馈:弱点防御作为防御系能力牌,自身也必须携带 Defend 标签。
    s.clean()
    s.power('BinghuaBrilliancePower')
    s.raw('STRIKE_IRONCLAD', 'Draw')
    s.spawn('WEAK_POINT_DEFENSE')
    before = s.probe('snapshot')
    s.play('WEAK_POINT_DEFENSE')
    after = s.probe('snapshot')
    assert after['drawn'] == before['drawn'] + 1
    assert [c['id'] for c in after['piles']['Hand']] == ['STRIKE_IRONCLAD']
    assert s.has_power('WEAK_POINT_DEFENSE_AURA_POWER') and not s.has_power('PARRY_DEFENSE_POWER')
    print('PASS directed draw: history, stable nonmatch order, discard search, no-draw, no-target and Defend-tagged power')


def check_all_in_gamble_power(s):
    # 专属 Power 保留原版费用与清理行为,但不再显示原版 Borrowed Time 资源身份。
    s.clean('Light')
    s.spawn('ALL_IN_GAMBLE')
    s.play('ALL_IN_GAMBLE')
    assert s.has_power('ALL_IN_GAMBLE_POWER')
    assert not s.has_power('BORROWED_TIME_POWER')
    s.spawn('AYAKA_DEFEND')
    card = next(c for c in s.combat()['hand'] if c['id'].endswith('AYAKA_DEFEND'))
    assert card['cost'] == 2, card
    s.rpc('end_turn')
    s.wait_play()
    assert not s.has_power('ALL_IN_GAMBLE_POWER')
    print('PASS All-in Gamble: custom power identity, cost increase and end-of-turn removal')


def check_frostwind_return_zero_hits(s):
    # A0 实局反馈:0 门扉时预览不得把力量/易伤算成一次不存在的攻击。
    s.clean()
    s.power('StrengthPower', 2)
    s.rpc('debug_console', {'command': 'power VULNERABLE_POWER 2 1'})
    s.raw('WOUND', 'Discard')
    s.spawn('FROSTWIND_RETURN')
    before = s.combat()
    card = next(c for c in before['hand'] if c['id'].endswith('FROSTWIND_RETURN'))
    assert card['stats']['calculateddamage'] == 0, card
    assert all(t['damage'] == 0 for t in card['damage_by_target']), card
    hp = [e['hp'] for e in before['enemies']]
    s.play('FROSTWIND_RETURN')
    assert [e['hp'] for e in s.combat()['enemies']] == hp

    # 正对照:1 门扉仍是一段 2 伤,力量与首个敌人的易伤正常生效。
    s.spawn('FROSTVEIL_GATE', 'Discard')
    s.spawn('FROSTWIND_RETURN')
    before = s.combat()
    card = next(c for c in before['hand'] if c['id'].endswith('FROSTWIND_RETURN'))
    assert card['stats']['calculateddamage'] == 4, card
    assert [t['damage'] for t in card['damage_by_target']] == [6, 4], card
    hp = [e['hp'] for e in before['enemies']]
    s.play('FROSTWIND_RETURN')
    assert [e['hp'] for e in s.combat()['enemies']] == [hp[0] - 6, hp[1] - 4]
    print('PASS Frostwind Return: zero-hit preview suppression and one-hit strength/vulnerable control')


def check_sky_cleaver_return(s):
    # 0.3.0 卡面与实际去向同为手牌,不再误写/送入弃牌堆。
    s.clean()
    s.spawn('SKY_CLEAVER')
    s.probe('exhaust', index=0)
    assert any(c['id'].endswith('SKY_CLEAVER') for c in s.probe('snapshot')['piles']['Exhaust'])
    s.rpc('end_turn')
    s.wait_play()
    hand = s.probe('snapshot')['piles']['Hand']
    assert any(c['id'].endswith('SKY_CLEAVER') for c in hand)
    assert any(c['id'].endswith('FROSTVEIL_GATE') for c in hand)
    print('PASS Sky Cleaver: card and generated Gate both return to hand at end of turn')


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
        check_all_in_gamble_power(s)
        check_frostwind_return_zero_hits(s)
        check_sky_cleaver_return(s)
        check_damage_only(s)
        check_extra_damage(s)


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--port', required=True, type=int)
    p.add_argument('--evidence', required=True, type=Path)
    args = p.parse_args()
    run(args.port, args.evidence)
