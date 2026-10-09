"""Real AttackCommand/Power damage-hook coverage; these probes do not perform CardPlay."""
import argparse
from pathlib import Path
from ..protocol import Session


def check_targets(s, mode, hits):
    s.fight('SLIMES_NORMAL')
    s.prepare()
    s.power('ForThePeoplePower')
    s.raw('STRIKE_IRONCLAD')
    before = s.probe('snapshot')
    targets = {e['uid']: e['hp'] for e in s.combat()['enemies']}
    result = s.probe('attack', entry='STRIKE_IRONCLAD', targets=mode, hits=hits)
    after = s.probe('snapshot')
    assert result['source'] == 'STRIKE_IRONCLAD' and not result['has_card_play']
    assert len(result['hits']) == hits * 2 and all(r['damage'] == 6 for group in result['hits'] for r in group)
    enemies = s.combat()['enemies']
    if mode == 'all':
        assert all(targets[e['uid']] - e['hp'] == 12 for e in enemies)
        assert all(len(group) == len(targets) for group in result['hits'])
    else:
        assert sum(targets[e['uid']] - e['hp'] for e in enemies) == 24
        assert all(len(group) == 1 for group in result['hits'])
    assert after['energy'] == before['energy'] and after['next'] == before['next']
    assert after['light'] == before['light'] and after['heavy'] == before['heavy']
    assert after['piles'] == before['piles']
    print('PASS native attack damage hook:', mode, 'source Strike, doubled hit results without playing/paying the card')


def run(port, evidence, checkpoint):
    with evidence.open('w') as log:
        s = Session(port, log)
        s.rpc('load_checkpoint', {'path': str(checkpoint.resolve())})
        check_targets(s, 'all', 1)
        check_targets(s, 'random', 2)


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--port', type=int, required=True)
    p.add_argument('--evidence', type=Path, required=True)
    p.add_argument('--checkpoint', type=Path, required=True)
    args = p.parse_args()
    run(args.port, args.evidence, args.checkpoint)
