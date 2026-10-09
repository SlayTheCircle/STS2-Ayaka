"""Native event options: lethal HP boundary and attack-only/free removal, using the actual owner and buttons."""
import argparse
import time
from collections import Counter
from pathlib import Path
from protocol import Session


def enter(s, checkpoint, hp, no_attacks=False):
    s.rpc('load_checkpoint', {'path': str(checkpoint.resolve())})
    s.probe('event_setup', hp=hp, no_attacks=no_attacks)
    state = s.rpc('debug_console', {'command': 'event STS2_AYAKA_EVENT_RUSHING_RIVER'})
    deadline = time.monotonic() + 10
    while not all(o['enabled'] for o in state['event']['options']) and time.monotonic() < deadline:
        time.sleep(.05)
        state = s.rpc('get_state')
    assert all(o['enabled'] for o in state['event']['options']), state
    actual = s.probe('event_snapshot')
    assert actual['owner'] == actual['player'] and all(o['button_matches'] for o in actual['options']), actual
    return state, actual


def run(port, evidence, checkpoint, warning_only=False):
    with evidence.open('w') as log:
        s = Session(port, log)
        _, before = enter(s, checkpoint, 9)
        freeze = before['options'][0]
        assert not freeze['lethal'] and freeze['kill_glow_alpha'] == 0, before
        s.rpc('choose_event', {'option_index': 0})
        after = s.probe('event_snapshot')
        assert after['hp'] == 1 and after['finished'], after
        print('PASS HP9: no lethal glow, exactly 8 HP lost and event completes')

        _, before = enter(s, checkpoint, 80)
        s.rpc('choose_event', {'option_index': 1})
        after = s.probe('event_snapshot')
        removed = Counter(c['id'] for c in before['deck']) - Counter(c['id'] for c in after['deck'])
        assert sum(removed.values()) == 1
        assert all(c['type'] == 'Attack' for c in before['deck'] if c['id'] in removed), (removed, before)
        assert after['hp'] == 80 and after['finished'], after
        print('PASS wade: only one real Attack is removed, no HP charge')

        state, before = enter(s, checkpoint, 80, no_attacks=True)
        assert before['options'][1]['key'].endswith('WADE_FREE'), before
        assert '没有攻击牌' in state['event']['options'][1]['description'], state
        s.rpc('choose_event', {'option_index': 1})
        after = s.probe('event_snapshot')
        assert after['deck'] == before['deck'] and after['hp'] == 80 and after['finished'], after
        print('PASS free wade: explicit empty-pool text, no non-Attack removed, no replacement punishment')

        _, before = enter(s, checkpoint, 8)
        freeze = before['options'][0]
        assert freeze['lethal'] and freeze['kill_glow_alpha'] > 0, before
        if warning_only:
            print('PASS HP8 lethal metadata and actual button glow; SKIP lethal settlement in the reconstructed host')
            return
        state = s.rpc('choose_event', {'option_index': 0})
        deadline = time.monotonic() + 10
        while 'game_over' not in state and time.monotonic() < deadline:
            time.sleep(.05)
            state = s.rpc('get_state')
        assert state['player']['hp'] == 0 and state['game_over']['victory'] is False, state
        print('PASS HP8: actual native lethal warning and terminal loss agree with the 8 HP charge')


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--port', type=int, required=True)
    p.add_argument('--evidence', type=Path, required=True)
    p.add_argument('--checkpoint', type=Path, required=True)
    p.add_argument('--warning-only', action='store_true', help='Observe HP8 warning only; does not establish successful death settlement')
    args = p.parse_args()
    run(args.port, args.evidence, args.checkpoint, args.warning_only)
