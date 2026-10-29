"""Empty candidate pools must skip the selector and preserve unconditional effects, without a zero-max UI."""
import argparse
from pathlib import Path
from protocol import Session


def no_choice(s, response):
    assert 'card_select' not in response, response
    s.wait_play()
    state = s.rpc('get_state')
    assert state['combat_in_progress'] and 'card_select' not in state, state
    return s.probe('snapshot')


def empty(s, kind=None):
    # Cultists add no statuses before the next turn; Slimes would populate the supposedly empty pool.
    s.fight('CULTISTS_NORMAL')
    s.prepare(kind)
    # Parity setup may have played Slimed into Discard. Remove that fixture too.
    return s.probe('reset')


def run(port, evidence):
    with evidence.open('w') as log:
        s = Session(port, log)
        # 2026-10-27:一试锋芒已于0.2.0退役且不再进入 ModelDb.AllCards,空候选夹具换成落樱飞雪。
        for name, kind in [('FALLING_CHERRY_SNOW', None), ('SHIELD_FORWARD', 'Light'),
                           ('HERON_COMPASSION', None), ('BLADE_SURGE', None),
                           ('ASSAULT_COVER', 'Light'), ('COMPOSED_BREATHING', 'Heavy'),
                           ('ALL_IN_GAMBLE', 'Heavy'), ('IAI_DRAW', 'Heavy')]:
            before = empty(s, kind)
            s.spawn(name)
            after = no_choice(s, s.play(name))
            assert after['drawn'] == before['drawn'], 'empty piles should not invent drawn cards'
            assert not after['piles']['Hand'], (name, after)
            if name == 'ALL_IN_GAMBLE':
                assert len(after['piles']['Exhaust']) == 1 and after['energy'] == before['energy'] + 3
            print('PASS empty candidates:', name)

        for power, card in [('CalmFocusPower', 'AYAKA_STRIKE'), ('FrostwindGritPower', 'FROSTWIND_GRACE')]:
            empty(s)
            s.power(power)
            s.spawn(card)
            no_choice(s, s.play(card))
            print('PASS empty candidates:', power)

        for power in ('DutyBoundPower', 'FrozenMilesPower'):
            before = empty(s)
            s.power(power)
            after = no_choice(s, s.rpc('end_turn'))
            assert after['drawn'] == before['drawn']
            if power == 'FrozenMilesPower':
                assert [c['id'] for c in after['piles']['Hand']] == ['STS2_AYAKA_CARD_FROSTVEIL_GATE']
            print('PASS empty candidates:', power)
        print('Snowbound Gate has no empty-candidate case: its preceding generation always supplies five selectable gates')


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--port', type=int, required=True)
    p.add_argument('--evidence', type=Path, required=True)
    args = p.parse_args()
    run(args.port, args.evidence)
