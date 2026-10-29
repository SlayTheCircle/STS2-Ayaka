"""Round-trip actual run saves at a room boundary; protects upgraded identity, keywords and costs."""
import argparse
import time
from pathlib import Path
from protocol import Session


def selected_deck(s):
    names = {'BINGHUA_BRILLIANCE', 'UNEXPECTED_BLOW', 'IAI_DRAW'}
    return {name: next(c for c in s.rpc('get_deck')['cards']
                      if c['id'] == 'CARD.STS2_AYAKA_CARD_' + name)
            for name in names}


def verify_cards(cards):
    brilliance = cards['BINGHUA_BRILLIANCE']
    assert brilliance['upgrade_level'] == 1 and brilliance['cost'] == 1
    assert 'Ethereal' not in brilliance['keywords'] and brilliance['type'] == 'Power'
    unexpected = cards['UNEXPECTED_BLOW']
    assert unexpected['upgrade_level'] == 1 and unexpected['stats_base']['damage'] == 28
    iai = cards['IAI_DRAW']
    assert iai['upgrade_level'] == 1 and iai['cost'] == 0
    assert 'Retain' in iai['keywords'] and 'Exhaust' in iai['keywords']


def run(port, evidence, checkpoint):
    with evidence.open('w') as log:
        s = Session(port, log)
        s.wait_play()
        for name in ('BINGHUA_BRILLIANCE', 'UNEXPECTED_BLOW', 'IAI_DRAW'):
            s.probe('deck', entry='STS2_AYAKA_CARD_' + name, upgrade=True)
        before = selected_deck(s)
        verify_cards(before)
        s.rpc('debug_force_leave')
        assert not s.rpc('get_state')['combat_in_progress']
        saved = s.rpc('save_checkpoint', {'path': str(checkpoint.resolve())})
        assert saved['type'] == 'ok' and saved['bytes'] > 0, saved
        s.rpc('load_checkpoint', {'path': str(checkpoint.resolve())})
        restored = selected_deck(s)
        verify_cards(restored)
        # Compare player-visible saved contracts; runtime instance uids necessarily change on reload.
        for name in before:
            for field in ('id', 'upgrade_level', 'cost', 'type', 'keywords', 'stats_base'):
                assert restored[name][field] == before[name][field], (name, field, before[name], restored[name])
        s.rpc('debug_console', {'command': 'room Monster'})
        s.wait_play()
        snapshot = s.probe('snapshot')
        assert snapshot['light'] == 0 and snapshot['heavy'] == 0 and snapshot['next'] == 'Light', snapshot
        print('PASS save replay: actual upgraded cards restore their identities, Retain/Exhaust keywords, 28 damage and costs; fresh combat starts with fresh parity')


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--port', type=int, required=True)
    p.add_argument('--evidence', type=Path, required=True)
    p.add_argument('--checkpoint', type=Path, required=True)
    args = p.parse_args()
    run(args.port, args.evidence, args.checkpoint)
