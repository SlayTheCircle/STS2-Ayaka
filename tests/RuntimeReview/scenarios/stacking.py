"""Observe combat-history thresholds, stacking payouts and turn cleanup in the real host."""
import argparse
import time
from pathlib import Path
from protocol import Session

def activate_sword_art(s):
    # Actual upgraded card applies the two-card threshold and preserves a stronger existing effect.
    s.probe('spawn', entry='STS2_AYAKA_CARD_KAMISATO_SWORD_ART', pile='Hand', upgrade=True)
    s.play('KAMISATO_SWORD_ART')


def check_sword_art(s):
    # One card before activation contributes to the next pair; unrelated cards never award.
    s.fight()
    s.raw('STRIKE_IRONCLAD')
    s.play_raw('STRIKE_IRONCLAD')
    activate_sword_art(s)
    s.raw('DEFEND_IRONCLAD', 'Draw', 3)
    s.raw('DEFEND_IRONCLAD')
    before = s.probe('snapshot')
    s.play_raw('DEFEND_IRONCLAD')
    assert s.probe('snapshot')['drawn'] == before['drawn'] + 1
    s.raw('DEFLECT')
    before = s.probe('snapshot')
    s.play_raw('DEFLECT')
    assert s.probe('snapshot')['drawn'] == before['drawn'], 'unrelated card repeated an old reward'
    activate_sword_art(s)
    s.raw('STRIKE_IRONCLAD')
    before = s.probe('snapshot')
    s.play_raw('STRIKE_IRONCLAD')
    assert s.probe('snapshot')['drawn'] == before['drawn']
    s.raw('DEFEND_IRONCLAD')
    before = s.probe('snapshot')
    s.play_raw('DEFEND_IRONCLAD')
    assert s.probe('snapshot')['drawn'] == before['drawn'] + 1
    print('PASS sword-art: prior progress counts, only advancing cards award, repeated application preserves progress')

    s.fight()
    for _ in range(2):
        s.raw('STRIKE_IRONCLAD')
        s.play_raw('STRIKE_IRONCLAD')
    before = s.probe('snapshot')
    activate_sword_art(s)
    assert s.probe('snapshot')['drawn'] == before['drawn'], 'activation granted past complete rewards'
    print('PASS sword-art: activation does not retroactively grant completed rewards')


def check_hairpin(s):
    # Consecutive first-round combats must each fire both relic locks again.
    relic_results = []
    for _ in range(2):
        s.fight()
        s.raw('DEFEND_IRONCLAD')
        s.play_raw('DEFEND_IRONCLAD')
        strength = s.amount('HERON_HAIRPIN_STRENGTH_POWER')
        s.raw('STRIKE_IRONCLAD')
        s.play_raw('STRIKE_IRONCLAD')
        dexterity = s.amount('HERON_HAIRPIN_DEXTERITY_POWER')
        relic_results.append((strength, dexterity))
    assert relic_results == [(1, 1), (1, 1)], relic_results
    print('PASS hairpin: both first-round triggers fire in both consecutive combats')


def check_dance(s):
    s.prepare()
    s.power('FrostwindDancePower')
    s.power('FrostwindDancePower')
    s.spawn('AYAKA_DEFEND', 'Draw', 4)
    s.spawn('FROSTWIND_HOWL')
    before = s.probe('snapshot')
    s.play('FROSTWIND_HOWL')
    after = s.probe('snapshot')
    assert after['drawn'] == before['drawn'] + 4 and s.amount('FROSTWIND_DANCE_POWER') == 2
    print('PASS Frostwind Dance: repeated application stacks draw amount')


def check_focus(s):
    s.fight()
    s.power('CalmFocusPower')
    s.power('CalmFocusPower')
    s.raw('DEFEND_IRONCLAD', 'Draw', 2)
    s.raw('STRIKE_IRONCLAD')
    s.rpc('debug_console', {'command': 'damage 10 0'})
    before = s.probe('snapshot')
    hp = s.rpc('get_combat')['hp']
    after = s.zero(s.play_raw('STRIKE_IRONCLAD'), 'CALM_FOCUS_POWER')
    assert after['drawn'] == before['drawn'] + 2
    assert s.rpc('get_combat')['hp'] == hp + 2
    assert s.amount('CALM_FOCUS_POWER') == 2
    print('PASS Calm Focus: stacked heal/draw and optional discard use the same amount')


def check_vow(s):
    s.fight()
    s.power('FrostvowPower')
    s.power('FrostvowPower')
    hp = sum(e['hp'] for e in s.combat()['enemies'])
    s.spawn('FROSTVEIL_GATE')
    assert hp - sum(e['hp'] for e in s.combat()['enemies']) == 2
    s.probe('exhaust', index=0)
    assert hp - sum(e['hp'] for e in s.combat()['enemies']) == 6
    print('PASS Frostvow: one random enemy receives the stacked amount per generation/exhaust')


def check_stillness(s):
    s.fight()
    s.spawn('AYAKA_DEFEND')
    s.spawn('STILLNESS_STANCE', count=2)
    s.play('STILLNESS_STANCE')
    s.play('STILLNESS_STANCE')
    assert s.amount('STILLNESS_ENERGY_POWER') == 2 and s.amount('RETAIN_HAND_POWER') == 1
    # 2026-10-27 平衡:新增延迟抽牌标记,与能量标记同栈同清。
    assert s.amount('STILLNESS_DRAW_POWER') == 2
    s.rpc('end_turn')
    deadline = time.monotonic() + 10
    while s.amount('STILLNESS_ENERGY_POWER') and time.monotonic() < deadline:
        time.sleep(.05)
    assert s.rpc('get_combat')['energy'] == 5 and s.amount('STILLNESS_ENERGY_POWER') == 0
    assert s.amount('STILLNESS_DRAW_POWER') == 0
    assert s.amount('RETAIN_HAND_POWER') == 0
    print('PASS Stillness: energy/draw markers stack to 2, hand retention lasts one turn and payout removes markers')


def run(port, evidence):
    with evidence.open('w') as log:
        s = Session(port, log)
        check_sword_art(s)
        check_hairpin(s)
        check_dance(s)
        check_focus(s)
        check_vow(s)
        check_stillness(s)


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--port', required=True, type=int)
    p.add_argument('--evidence', required=True, type=Path)
    args = p.parse_args()
    run(args.port, args.evidence)
