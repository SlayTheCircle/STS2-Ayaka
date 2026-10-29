"""v0.2.0 behavior regressions through real card actions; prepared isolated combat required."""
import argparse
from pathlib import Path
from .protocol import Session


def roster(s):
    state = s.probe('balance_state')
    assert len(state['active']) == 92, state
    retired = {'STS2_AYAKA_CARD_TEST_THE_EDGE', 'STS2_AYAKA_CARD_HERON_WISH'}
    assert not retired.intersection(state['active'])
    assert {c['id'] for c in state['retired']} == retired
    assert all(not c['generated'] for c in state['retired'])
    multiplayer = {'HERON_INVITATION', 'FROSTBLADE_WELCOME', 'COMMISSION_COURTESY', 'SPRING_BREEZE', 'SHARED_FEAST'}
    assert all('STS2_AYAKA_CARD_' + name not in state['singleplayer'] for name in multiplayer)
    print('PASS active roster, retired ModelDb identity/pool and singleplayer exclusion')


def thaw(s):
    s.clean()
    s.spawn('THAWING_SNOW'); s.play('THAWING_SNOW')
    energy = s.combat()['energy']
    for i in range(3):
        s.raw('SLIMED'); s.probe('exhaust', index=0)
        assert s.combat()['energy'] == energy + int(i == 2)
        assert s.probe('balance_state')['remainder'] == (i + 1) % 3
    s.raw('SLIMED'); s.probe('exhaust', index=0)
    s.rpc('end_turn'); s.wait_play()
    assert s.probe('balance_state')['remainder'] == 1
    s.power('ThawingSnowPower')
    energy = s.combat()['energy']
    for i in range(2):
        s.raw('SLIMED'); s.probe('exhaust', index=0)
    assert s.combat()['energy'] == energy + 2
    print('PASS arbitrary Exhaust, three-card threshold, cross-turn remainder and stacked energy')


def attributes(s):
    s.clean()
    s.spawn('DAILY_DILIGENCE'); s.play('DAILY_DILIGENCE')
    s.raw('STRIKE_IRONCLAD'); s.play_raw('STRIKE_IRONCLAD')
    assert s.amount('POWER.STRENGTH_POWER') == 1
    s.rpc('end_turn'); s.wait_play()
    assert s.amount('POWER.STRENGTH_POWER') == 1 and not s.has_power('DAILY_DILIGENCE_POWER')
    s.clean(); s.spawn('MEASURED_BREATH'); s.play('MEASURED_BREATH')
    energy = s.combat()['energy']
    s.raw('DEFEND_IRONCLAD'); s.play_raw('DEFEND_IRONCLAD')
    assert s.combat()['energy'] == energy and s.amount('POWER.DEXTERITY_POWER') == 1
    print('PASS ordinary Strength survives listener removal; every Defend grants energy and Dexterity')


def vow_and_gate(s):
    s.clean()
    s.power('FrostwindEdgePower', 10)
    s.spawn('FROSTVOW'); s.play('FROSTVOW')
    hp = sum(e['hp'] for e in s.combat()['enemies'])
    s.spawn('FROSTVEIL_GATE')
    assert hp - sum(e['hp'] for e in s.combat()['enemies']) == 2
    s.probe('exhaust', index=0)
    assert hp - sum(e['hp'] for e in s.combat()['enemies']) == 6
    s.clean()
    s.spawn('FROSTVEIL_GATE', count=3)
    before = s.probe('snapshot')
    s.rpc('end_turn'); s.wait_play()
    after = s.probe('snapshot')
    # 2026-10-27 平衡:门扉去掉虚无,回合末不再自耗,保留在手且不产生成长复制。
    assert after['exhausted_gates'] == before['exhausted_gates']
    assert after['generated_gates'] == before['generated_gates']
    hand_gates = [c for c in after['piles']['Hand'] if c['id'].endswith('FROSTVEIL_GATE')]
    assert len(hand_gates) == 3 and all(c['damage'] == 5 for c in hand_gates), hand_gates
    print('PASS Frostvow damage excludes gate bonus; gates lose Ethereal, stay retained without growth copies')


def gate_thresholds(s):
    for upgrade, generated, damage in [(False, 2, 23), (True, 4, 25)]:
        s.clean()
        s.probe('spawn', entry='STS2_AYAKA_CARD_SNOWCREST_ICE', pile='Hand', upgrade=upgrade)
        s.play('SNOWCREST_ICE')
        assert len(s.probe('snapshot')['piles']['Draw']) == generated
        s.spawn('FROSTVEIL_GATE', count=3)
        before = s.combat()['enemies']
        s.rpc('end_turn'); s.wait_play()
        after = s.combat()['enemies']
        assert all(b['hp'] - a['hp'] == damage for b, a in zip(before, after)), (before, after)
        # 2026-10-27 平衡:去虚无后门扉回合末结算伤害并保留在手(生成的门扉下回合还会被抽起,故为>=3)。
        held = s.probe('snapshot')
        hand_gates = [c for c in held['piles']['Hand'] if c['id'].endswith('FROSTVEIL_GATE')]
        assert len(hand_gates) >= 3 and all(c['damage'] == 5 for c in hand_gates), hand_gates
    print('PASS Snowcrest generates 2/4; three held gates trigger 8/10 damage and stay in hand without Ethereal')


def sword_art(s):
    s.fight('CULTISTS_NORMAL')
    s.raw('DEFLECT', 'Draw', 10)
    s.spawn('KAMISATO_SWORD_ART'); s.play('KAMISATO_SWORD_ART')
    assert s.probe('balance_state')['threshold'] == 3
    for i in range(3):
        s.raw('STRIKE_IRONCLAD')
        before = s.probe('snapshot')['drawn']; s.play_raw('STRIKE_IRONCLAD')
        assert s.probe('snapshot')['drawn'] - before == int(i == 2)
    s.probe('spawn', entry='STS2_AYAKA_CARD_KAMISATO_SWORD_ART', pile='Hand', upgrade=True)
    s.play('KAMISATO_SWORD_ART')
    assert s.probe('balance_state')['threshold'] == 2
    s.spawn('KAMISATO_SWORD_ART'); s.play('KAMISATO_SWORD_ART')
    assert s.probe('balance_state')['threshold'] == 2
    print('PASS base three-card reward; upgraded two-card threshold wins and cannot be downgraded')


def recovery(s):
    s.clean('Heavy')
    s.raw('STRIKE_IRONCLAD', 'Draw'); s.raw('STRIKE_IRONCLAD', 'Discard')
    s.raw('DEFEND_IRONCLAD', 'Draw'); s.spawn('IAI_DRAW')
    response = s.play('IAI_DRAW')
    choice = s.choice(response)
    strikes = [c['uid'] for c in choice['options'] if c['id'].endswith('STRIKE_IRONCLAD')]
    assert len(strikes) == 2
    response = s.rpc('select_cards', {'cards': strikes})
    defense = next(c['uid'] for c in s.choice(response)['options'] if c['id'].endswith('DEFEND_IRONCLAD'))
    s.rpc('select_cards', {'cards': [defense]})
    assert len(s.combat()['hand']) == 3 and all(c['cost'] == 0 for c in s.combat()['hand'])
    s.play_raw('STRIKE_IRONCLAD')
    assert next(c for c in s.rpc('get_pile', {'pile': 'discard'})['cards'] if c['uid'] == strikes[0])['cost'] == 1
    s.clean(); s.raw('DEFLECT', 'Draw', 3); s.raw('SLIMED', 'Discard')
    s.spawn('HERON_COMPASSION'); response = s.play('HERON_COMPASSION')
    first = s.choice(response)['options'][0]['uid']
    response = s.rpc('select_cards', {'cards': [first]})
    second = s.choice(response)['options'][0]['uid']
    before = s.probe('snapshot')
    s.rpc('select_cards', {'cards': [second]})
    # 2026-10-27 平衡:每组奖励由抽1张改为恢复1点能量。
    assert s.probe('snapshot')['drawn'] == before['drawn'] and s.probe('snapshot')['energy'] == before['energy'] + 1
    assert s.combat()['block'] == 6
    s.clean(); s.power('DexterityPower', 2)
    s.raw('WOUND', 'Draw', 2); s.raw('DEFLECT', 'Draw', 3); s.raw('SLIMED', 'Discard', 2)
    s.probe('spawn', entry='STS2_AYAKA_CARD_HERON_COMPASSION', pile='Hand', upgrade=True)
    response = s.play('HERON_COMPASSION')
    chosen = [c['uid'] for c in s.choice(response)['options'] if c['id'].endswith('WOUND')]
    response = s.rpc('select_cards', {'cards': chosen})
    chosen = [c['uid'] for c in s.choice(response)['options'] if c['id'].endswith('SLIMED')]
    before = s.probe('snapshot')
    s.rpc('select_cards', {'cards': chosen})
    assert s.combat()['block'] == 20
    assert s.probe('snapshot')['drawn'] == before['drawn'] and s.probe('snapshot')['energy'] == before['energy'] + 2
    print('PASS Iai both piles, one-use this-turn discount; compassion rewards energy per pair separately, including Dexterity')


def winter_and_flow(s):
    for upgrade, expected in [(False, 6), (True, 8)]:
        s.fight('CULTISTS_NORMAL'); s.clean()
        s.probe('spawn', entry='STS2_AYAKA_CARD_WINTER_BITE', pile='Hand', upgrade=upgrade)
        s.play('WINTER_BITE')
        s.rpc('debug_console', {'command': 'power VULNERABLE_POWER 2 1'})
        before = s.combat()['enemies']
        s.rpc('end_turn'); s.wait_play(); after = s.combat()['enemies']
        assert before[0]['hp'] - after[0]['hp'] == expected, (before, after)
        assert all(b['hp'] == a['hp'] for b, a in zip(before[1:], after[1:])), (before, after)
    s.clean(); s.spawn('ENDLESS_FLOW'); s.play('ENDLESS_FLOW')
    s.raw('STRIKE_IRONCLAD', 'Draw'); s.raw('DEFEND_IRONCLAD', 'Draw'); s.raw('DEFLECT', 'Draw', 8)
    before = s.probe('snapshot')['drawn']
    s.rpc('end_turn'); s.wait_play()
    assert len(s.combat()['hand']) == 7 and s.probe('snapshot')['drawn'] == before + 5
    assert all(c['cost'] == 0 for c in s.combat()['hand'] if c['id'].endswith(('STRIKE_IRONCLAD', 'DEFEND_IRONCLAD')))
    print('PASS winter 3/4 multipliers and no-damage first Vulnerable; flow moves two cards before five ordinary draws')


def run(port, evidence):
    with evidence.open('w') as log:
        s = Session(port, log)
        roster(s); thaw(s); attributes(s); vow_and_gate(s); gate_thresholds(s); sword_art(s); recovery(s); winter_and_flow(s)
        s.clean()
        result = s.probe('cooperative_suite')
        assert result['type'] == 'ayaka_cooperative' and len(result['passed']) == 2, result
        print('PASS offline cooperative real-command suite:', result)

if __name__ == '__main__':
    p = argparse.ArgumentParser(); p.add_argument('--port', type=int, required=True); p.add_argument('--evidence', type=Path, required=True)
    args = p.parse_args(); run(args.port, args.evidence)
