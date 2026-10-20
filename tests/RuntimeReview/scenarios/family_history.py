"""Owner combat history survives turns; dual-field cards advance each group once, without replaying old rewards."""
import argparse
from pathlib import Path
from protocol import Session


def activate_sword_art(s):
    # Actual upgraded card applies the two-card threshold and preserves a stronger existing effect.
    s.probe('spawn', entry='STS2_AYAKA_CARD_KAMISATO_SWORD_ART', pile='Hand', upgrade=True)
    s.play('KAMISATO_SWORD_ART')


def play_dual(s, earns):
    s.spawn('BINGHUA_STRIKE')
    before = s.probe('snapshot')
    s.play('BINGHUA_STRIKE')
    after = s.probe('snapshot')
    assert after['drawn'] - before['drawn'] == int(earns), (before, after)
    assert after['energy'] - before['energy'] == -1 + int(earns), (before, after)


def run(port, evidence, checkpoint):
    with evidence.open('w') as log:
        s = Session(port, log)
        s.rpc('load_checkpoint', {'path': str(checkpoint.resolve())})
        s.fight()
        s.spawn('BINGHUA_STRIKE')
        s.play('BINGHUA_STRIKE')
        activate_sword_art(s)
        s.raw('DEFLECT', 'Draw', 8)
        play_dual(s, True)
        s.raw('DEFLECT')
        before = s.probe('snapshot')
        s.play_raw('DEFLECT')
        after = s.probe('snapshot')
        assert (after['drawn'], after['energy']) == (before['drawn'], before['energy'])
        s.rpc('end_turn')
        s.wait_play()
        assert s.has_power('KAMISATO_SWORD_ART_POWER')
        play_dual(s, False)
        activate_sword_art(s)
        play_dual(s, True)
        print('PASS dual fields across turns: each Binghua Strike advances both groups once; only plays 2/4 award, unrelated cards and reapplication never replay rewards')

        s.fight()
        s.spawn('BINGHUA_BLOOM')
        s.play('BINGHUA_BLOOM')
        activate_sword_art(s)
        s.spawn('FROSTWIND_GRACE')
        before = s.probe('snapshot')
        s.play('FROSTWIND_GRACE')
        after = s.probe('snapshot')
        assert after['energy'] == before['energy'] + 1 and after['drawn'] == before['drawn'], (before, after)
        print('PASS independent family group: prior Binghua plus Frostwind pays one energy reward without a Strike/Defend draw reward')


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--port', type=int, required=True)
    p.add_argument('--evidence', type=Path, required=True)
    p.add_argument('--checkpoint', type=Path, required=True)
    args = p.parse_args()
    run(args.port, args.evidence, args.checkpoint)
