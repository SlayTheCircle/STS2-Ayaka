"""Observe real zero-card choices and their consequences through Harness; needs a prepared combat."""
import argparse
import time
from pathlib import Path
from protocol import Session

def check_card_choices(s, cancel=False):
    cases = [
        ('TEST_THE_EDGE', None, 1), ('SHIELD_FORWARD', 'Light', 1),
        ('SNOWBOUND_GATE', None, 1), ('HERON_COMPASSION', None, 2),
        ('BLADE_SURGE', None, 1), ('ASSAULT_COVER', 'Light', 1),
        ('COMPOSED_BREATHING', 'Heavy', 1), ('ALL_IN_GAMBLE', 'Heavy', 1),
        ('IAI_DRAW', 'Heavy', 2),
    ]
    for name, kind, choices in cases:
        before = s.prepare(kind)
        s.spawn('AYAKA_DEFEND')
        if name == 'IAI_DRAW':
            s.spawn('AYAKA_STRIKE', 'Discard')
            s.spawn('AYAKA_DEFEND', 'Discard')
        if name == 'HERON_COMPASSION':
            s.spawn('AYAKA_DEFEND', 'Draw')
            s.spawn('AYAKA_STRIKE', 'Discard')
        if name == 'COMPOSED_BREATHING':
            s.spawn('AYAKA_DEFEND', 'Draw', 3)
        s.spawn(name)
        after = s.zero(s.play(name), name, choices, cancel=cancel)
        # Only the Heavy All-In self-exhausts; chosen candidates must never be consumed/discarded.
        assert any(c['id'] == 'STS2_AYAKA_CARD_AYAKA_DEFEND' for c in after['piles']['Hand']), name
        if name == 'ALL_IN_GAMBLE':
            assert any(c['id'].endswith(name) for c in after['piles']['Exhaust']), after
            assert after['energy'] == before['energy'] + 3, after
        elif name == 'SNOWBOUND_GATE':
            assert sum(c['id'].endswith('FROSTVEIL_GATE') for c in after['piles']['Draw']) == 5, after
        elif name == 'HERON_COMPASSION':
            assert len(after['piles']['Draw']) == 1 and after['drawn'] == before['drawn'], after
        elif name == 'IAI_DRAW':
            assert len(after['piles']['Discard']) == 3, after
        print('PASS zero choice:', name)


def check_damage_and_family_choices(s, cancel=False):
    for power, card in [('CalmFocusPower', 'AYAKA_STRIKE'), ('FrostwindGritPower', 'FROSTWIND_HOWL')]:
        s.prepare()
        s.spawn('AYAKA_DEFEND')
        s.spawn('AYAKA_DEFEND', 'Draw', 2)
        s.probe('power', name=power, amount=2 if power == 'CalmFocusPower' else 1)
        s.spawn(card)
        before = s.probe('snapshot')
        after = s.zero(s.play(card), power.replace('Power', '').upper().replace('CALMFOCUS', 'CALM_FOCUS').replace('FROSTWINDGRIT', 'FROSTWIND_GRIT') + '_POWER', cancel=cancel)
        assert len(after['piles']['Hand']) == 3 and after['drawn'] == before['drawn'] + 2, after
        print('PASS zero choice:', power)


def check_turn_start_choices(s, cancel=False):
    for power in ('DutyBoundPower', 'FrozenMilesPower'):
        s.prepare()
        s.spawn('AYAKA_DEFEND')
        s.spawn('AYAKA_DEFEND', 'Draw', 7)
        s.probe('power', name=power, amount=2 if power == 'DutyBoundPower' else 1)
        before = s.probe('snapshot')
        response = s.rpc('end_turn')
        suffix = 'DUTY_BOUND_POWER' if power == 'DutyBoundPower' else 'FROZEN_MILES_POWER'
        after = s.zero(response, suffix, cancel=cancel)
        if power == 'DutyBoundPower':
            assert after['drawn'] == before['drawn'] + 7, after
        else:
            assert any(c['id'].endswith('FROSTVEIL_GATE') for c in after['piles']['Hand']), after
        print('PASS zero choice:', power)
    print('PASS: all current card/Power hosts returned actual empty selections and continued required effects')


def run(port, evidence, cancel=False):
    with evidence.open('w') as log:
        s = Session(port, log)
        check_card_choices(s, cancel)
        check_damage_and_family_choices(s, cancel)
        check_turn_start_choices(s, cancel)
        if cancel:
            print('PASS actual cancel: all hosts preserve the same required followups as confirming zero cards')


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--port', required=True, type=int)
    p.add_argument('--evidence', required=True, type=Path)
    p.add_argument('--cancel', action='store_true', help='Use the native selector cancel path instead of confirming an empty list')
    args = p.parse_args()
    run(args.port, args.evidence, args.cancel)
