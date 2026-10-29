"""Positive selections use native uids and pile transitions; includes pool limits, magnification and auto-play."""
import argparse
from pathlib import Path
from protocol import Session


def fixture(s, kind=None, turn_start=False):
    s.fight('CULTISTS_NORMAL' if turn_start else 'SLIMES_NORMAL')
    s.prepare(kind)
    return s.probe('reset')  # Remove the parity-setup card while keeping its actual play history.


def select(s, response, count, entry='WOUND', *, maximum=None, pool=None, mandatory=False):
    choice = s.choice(response)
    if mandatory:
        assert choice['min'] == choice['max'] == count and not choice['cancelable'], choice
    else:
        assert choice['min'] == 0 and choice['cancelable'], choice
    options = [c for c in choice['options'] if c['id'] == 'CARD.' + entry]
    if maximum is not None:
        assert choice['max'] == maximum, choice
    if pool is not None:
        assert len(options) == pool, choice
    assert len(options) >= count and count <= choice['max'], (choice, count)
    selected = [c['uid'] for c in options[:count]]
    return s.rpc('select_cards', {'cards': selected}), selected


def in_pile(s, pile, selected):
    cards = s.combat()['hand'] if pile == 'Hand' else s.rpc('get_pile', {'pile': pile.lower()})['cards']
    assert set(selected).issubset({c['uid'] for c in cards}), (pile, selected, cards)
    return cards


def hand_card_cases(s, upgrade=False):
    cases = [('FALLING_CHERRY_SNOW', None, 2, 'Hand', 0),
             ('SHIELD_FORWARD', 'Light', 1, 'Exhaust', 0),
             ('SNOWBOUND_GATE', None, 3, 'Exhaust', 0),
             ('BLADE_SURGE', None, 1, 'Discard', 0),
             ('ASSAULT_COVER', 'Light', 1, 'Discard', 1),
             ('COMPOSED_BREATHING', 'Heavy', 1, 'Discard', 3),
             ('ALL_IN_GAMBLE', 'Heavy', 5, 'Discard', 5)]
    if upgrade:
        cases = [('FALLING_CHERRY_SNOW', None, 2, 'Hand', 0),
                 ('SHIELD_FORWARD', 'Light', 2, 'Exhaust', 0),
                 ('COMPOSED_BREATHING', 'Heavy', 1, 'Discard', 4),
                 ('ALL_IN_GAMBLE', 'Heavy', 5, 'Discard', 6)]
    for name, kind, maximum, destination, draw in cases:
        for pool in sorted({1, max(1, maximum - 1), maximum, maximum + 1}):
            for count in sorted({1, min(2, pool, maximum), min(pool, maximum)}):
                if name == 'ALL_IN_GAMBLE' and count != min(pool, maximum):
                    continue
                fixture(s, kind)
                drawn = min(draw, pool)
                s.raw('WOUND', 'Hand', pool - drawn)
                if drawn:
                    s.raw('WOUND', 'Draw', drawn)
                s.probe('spawn', entry='STS2_AYAKA_CARD_' + name, pile='Hand', upgrade=upgrade)
                before_hand = s.combat()['hand'] if name in ('FALLING_CHERRY_SNOW', 'ALL_IN_GAMBLE') else []
                before = s.probe('snapshot')
                limit = min(pool, maximum) if name == 'ALL_IN_GAMBLE' else maximum
                response = s.play(name)
                if name == 'ALL_IN_GAMBLE' and 'card_select' not in response:
                    # 必发且全部候选都必须选取时原版不弹窗;候选超过需求时才验证不可取消提示。
                    assert pool <= maximum, (name, pool, maximum, response)
                    selected = [c['uid'] for c in before_hand if c['id'] == 'CARD.WOUND']
                else:
                    response, selected = select(s, response, count, maximum=limit, pool=pool,
                                                mandatory=name == 'ALL_IN_GAMBLE')
                s.wait_play()
                after = s.probe('snapshot')
                if name == 'FALLING_CHERRY_SNOW':
                    hand = s.combat()['hand']
                    hand_uids = {c['uid'] for c in hand}
                    unselected = [c['uid'] for c in before_hand
                                  if c['id'] == 'CARD.WOUND' and c['uid'] not in selected]
                    assert set(unselected).issubset(hand_uids), (unselected, hand)
                    assert not set(selected).intersection(hand_uids), (selected, hand)
                    transformed = [c for c in hand if c['id'].endswith('FROSTVEIL_GATE')]
                    assert len(transformed) == count, (selected, hand)
                else:
                    in_pile(s, destination, selected)
                assert after['drawn'] == before['drawn'] + drawn + (count if name == 'SNOWBOUND_GATE' else 0)
                assert len(after['piles']['Hand']) == pool - count + (count if name in ('SNOWBOUND_GATE', 'FALLING_CHERRY_SNOW') else 0)
                assert 'card_select' not in s.rpc('get_state')
                if name == 'ALL_IN_GAMBLE':
                    assert after['energy'] == before['energy'] + 3
                    assert sum(c['id'].endswith(name) for c in after['piles']['Exhaust']) == 1
                print('PASS hand selection:', name, 'upgraded=', upgrade, 'pool=', pool, 'selected=', count)


def recover_case(s, strike_pool, defend_pool, count):
    fixture(s, 'Heavy')
    s.spawn('AYAKA_STRIKE', 'Discard', strike_pool)
    s.spawn('AYAKA_DEFEND', 'Discard', defend_pool)
    s.spawn('IAI_DRAW')
    response, strikes = select(s, s.play('IAI_DRAW'), count, 'STS2_AYAKA_CARD_AYAKA_STRIKE', maximum=3, pool=strike_pool)
    _, defends = select(s, response, 1, 'STS2_AYAKA_CARD_AYAKA_DEFEND', maximum=1, pool=defend_pool)
    hand = in_pile(s, 'Hand', strikes + defends)
    assert all(c['cost'] == 0 for c in hand)
    other = in_pile(s, 'Discard', [])
    assert all(c['cost'] == 1 for c in other if c['id'].endswith(('AYAKA_STRIKE', 'AYAKA_DEFEND')))
    print('PASS recovery selection:', count, 'Strikes plus one Defend, pools=', strike_pool, defend_pool)


def two_pile_case(s, upgrade, pool, count):
    fixture(s)
    s.raw('WOUND', 'Draw', pool)
    s.raw('WOUND', 'Discard', pool)
    s.probe('spawn', entry='STS2_AYAKA_CARD_HERON_COMPASSION', pile='Hand', upgrade=upgrade)
    before = s.probe('snapshot')
    response, first = select(s, s.play('HERON_COMPASSION'), count, maximum=2 if upgrade else 1, pool=pool)
    _, second = select(s, response, count, maximum=2 if upgrade else 1, pool=pool)
    after = s.probe('snapshot')
    in_pile(s, 'Exhaust', first + second)
    # Selected Wounds leave both piles; each exhausted pair restores one energy instead of drawing.
    assert after['drawn'] == before['drawn']
    assert after['energy'] == before['energy'] - 1 + count
    assert not after['piles']['Hand']
    print('PASS independent positive choices:', upgrade, count, 'from each pile, pool=', pool)


def recover_and_two_piles(s):
    for count in (1, 2, 3):
        recover_case(s, 4, 2, count)
    for upgrade, count in ((False, 1), (True, 1), (True, 2)):
        two_pile_case(s, upgrade, 3, count)


def recovery_boundaries(s):
    for pool, count in ((1, 0), (1, 1), (2, 1), (2, 2), (3, 3)):
        recover_case(s, pool, 1, count)
    for upgrade, pool, count in ((False, 1, 1), (True, 1, 1), (True, 2, 1), (True, 2, 2)):
        two_pile_case(s, upgrade, pool, count)


def power_cases(s):
    for name, maximum in [('CalmFocusPower', 3), ('FrostwindGritPower', 1),
                          ('DutyBoundPower', 2)]:
        turn_start = name == 'DutyBoundPower'
        for pool in sorted({1, maximum, maximum + 1}):
            for count in sorted({1, min(2, maximum, pool), min(maximum, pool)}):
                fixture(s, turn_start=turn_start)
                s.power(name, 3 if name == 'CalmFocusPower' else 1)
                if turn_start:
                    s.raw('WOUND', 'Draw', pool)
                    response = s.rpc('end_turn')
                else:
                    drawn = min(pool, 3) if name == 'CalmFocusPower' else 0
                    s.raw('WOUND', 'Hand', pool - drawn)
                    if drawn:
                        s.raw('WOUND', 'Draw', drawn)
                    card = 'AYAKA_STRIKE' if name == 'CalmFocusPower' else 'FROSTWIND_GRACE'
                    s.spawn(card)
                    response = s.play(card)
                _, chosen = select(s, response, count, maximum=maximum, pool=pool)
                s.wait_play()
                in_pile(s, 'Discard' if name == 'CalmFocusPower' else 'Exhaust', chosen)
                after = s.probe('snapshot')
                expected_hand = pool - count
                assert len(after['piles']['Hand']) == expected_hand, (name, pool, count, after)
                print('PASS Power selection:', name, 'pool=', pool, 'selected=', count)


def repeated_and_auto(s):
    fixture(s, 'Light')
    s.power('MaintenanceOilPower')
    s.raw('WOUND', 'Hand', 6)
    s.probe('spawn', entry='STS2_AYAKA_CARD_SHIELD_FORWARD', pile='Hand', upgrade=True)
    response = s.play('SHIELD_FORWARD')
    chosen = []
    for count, pool in ((1, 6), (2, 5), (0, 3)):
        response, ids = select(s, response, count, maximum=2, pool=pool)
        chosen += ids
    in_pile(s, 'Exhaust', chosen)
    assert len(s.probe('snapshot')['piles']['Hand']) == 3
    assert s.probe('snapshot')['light'] == 3
    print('PASS oil choices: three real optional prompts, selecting 1/2/0 consumes exactly three cards')

    fixture(s, 'Heavy')
    s.power('MaintenanceOilPower')
    s.raw('WOUND', 'Hand', 5)
    s.raw('WOUND', 'Draw', 5)
    s.spawn('ALL_IN_GAMBLE')
    chosen = ([c['uid'] for c in s.combat()['hand'] if c['id'] == 'CARD.WOUND']
              + [c['uid'] for c in s.rpc('get_pile', {'pile': 'draw'})['cards'] if c['id'] == 'CARD.WOUND'])
    s.play('ALL_IN_GAMBLE')  # 油膏三次重击需弃15张,现有10张全部由原版自动选取,不弹窗。
    in_pile(s, 'Discard', chosen)
    after = s.probe('snapshot')
    assert not after['piles']['Hand'] and after['heavy'] == 3
    assert sum(c['id'].endswith('ALL_IN_GAMBLE') for c in after['piles']['Exhaust']) == 1
    print('PASS magnified mandatory discard: oil All-In auto-selects all ten available cards and self-exhausts once')

    fixture(s, 'Light')
    s.spawn('ALL_IN_GAMBLE', 'Draw')
    s.raw('WOUND', 'Draw', 5)
    s.raw('HAVOC')
    before = s.probe('snapshot')
    chosen = [c['uid'] for c in s.rpc('get_pile', {'pile': 'draw'})['cards'] if c['id'] == 'CARD.WOUND']
    s.play_raw('HAVOC')  # 自动打出的孤注一掷抽5后同样全部必弃,无选择窗口。
    in_pile(s, 'Discard', chosen)
    after = s.probe('snapshot')
    assert not after['piles']['Hand'] and after['energy'] == before['energy'] + 2
    assert sum(c['id'].endswith('ALL_IN_GAMBLE') for c in after['piles']['Exhaust']) == 1
    print('PASS native auto-play mandatory discard: Havoc child auto-selects all five, preserves draw/energy and exhausts once')


def run(port, evidence, checkpoint, group):
    with evidence.open('w') as log:
        s = Session(port, log)
        s.rpc('load_checkpoint', {'path': str(checkpoint.resolve())})
        if group in ('all', 'cards'):
            hand_card_cases(s)
        if group in ('all', 'upgrades'):
            hand_card_cases(s, upgrade=True)
        if group in ('all', 'recovery'):
            recover_and_two_piles(s)
        if group in ('all', 'recovery-boundaries'):
            recovery_boundaries(s)
        if group in ('all', 'powers'):
            power_cases(s)
        if group in ('all', 'repeated'):
            repeated_and_auto(s)
        print('PASS selection matrix:', group)


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--port', type=int, required=True)
    p.add_argument('--evidence', type=Path, required=True)
    p.add_argument('--checkpoint', type=Path, required=True)
    p.add_argument('--group', choices=('all', 'cards', 'upgrades', 'recovery', 'recovery-boundaries', 'powers', 'repeated'), default='all')
    args = p.parse_args()
    run(args.port, args.evidence, args.checkpoint, args.group)
