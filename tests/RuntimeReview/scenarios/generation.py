"""Observe parity-gated generation, delivered card identities, and upgraded damage in a real combat."""
import argparse
from pathlib import Path
from protocol import Session


def check_frostguard(s):
    for kind, dual, oil, suppressed, expected in [
        ('Light', False, False, False, 1), ('Heavy', False, False, False, 0),
        ('Heavy', True, False, False, 1), ('Light', False, True, False, 3),
        ('Light', True, True, True, 0),
    ]:
        s.clean(kind)
        if dual: s.power('MutualBenefitPower')
        if oil: s.power('MaintenanceOilPower')
        if suppressed: s.power('HeronDanceVeilPower')
        s.spawn('AYAKA_DEFEND')
        s.spawn('FROSTGUARD_SLASH')
        before = s.probe('snapshot')
        s.play('FROSTGUARD_SLASH')
        after = s.probe('snapshot')
        gates = [c for c in after['piles']['Hand'] if c['id'].endswith('FROSTVEIL_GATE')]
        assert len(gates) == expected and after['generated_gates'] == before['generated_gates'] + expected, after
    print('PASS Frostguard: only actual Light sides generate; dual, oil and suppression use the same count')


def check_generated_identities(s):
    for name, generated, count in [('FROSTWIND_DANCE', 'FROSTWIND_GRACE', 2), ('BINGHUA_GUARD', 'BINGHUA_SUBURI', 1)]:
        for upgraded in (False, True):
            s.clean()
            s.probe('spawn', entry='STS2_AYAKA_CARD_' + name, pile='Hand', upgrade=upgraded)
            card = s.combat()['hand'][0]
            assert any(h.get('card', {}).get('id', '').endswith(generated) for h in card['hover_tips']), card
            s.play(name)
            after = s.probe('snapshot')
            expected = count + (1 if name == 'FROSTWIND_DANCE' and upgraded else 0)
            destination = 'Draw' if name == 'BINGHUA_GUARD' else 'Hand'
            other = 'Hand' if destination == 'Draw' else 'Draw'
            assert [c['id'] for c in after['piles'][destination]] == ['STS2_AYAKA_CARD_' + generated] * expected, after
            assert not after['piles'][other], after
    print('PASS generated identities: both upgrades generate the intended model into the approved pile and expose its hover card')


def check_upgraded_damage(s):
    for name, damage in [('UNEXPECTED_BLOW', 28), ('SWORD_SHADOW_BLUR', 17)]:
        s.clean('Heavy')
        s.spawn('AYAKA_DEFEND')
        s.probe('spawn', entry='STS2_AYAKA_CARD_' + name, pile='Hand', upgrade=True)
        before = s.combat()
        target = next(e for e in before['enemies'] if e['targetable'])
        s.play(name)
        enemy = next(e for e in s.combat()['enemies'] if e['uid'] == target['uid'])
        assert target['hp'] - enemy['hp'] == damage, (name, target, enemy)
    print('PASS upgraded damage: Unexpected Blow reaches 28; Sword Shadow Blur keeps 9 extra for 8 + 9')


def run(port, evidence):
    with evidence.open('w') as log:
        s = Session(port, log)
        check_frostguard(s)
        check_generated_identities(s)
        check_upgraded_damage(s)


if __name__ == '__main__':
    p = argparse.ArgumentParser()
    p.add_argument('--port', required=True, type=int)
    p.add_argument('--evidence', required=True, type=Path)
    args = p.parse_args()
    run(args.port, args.evidence)
