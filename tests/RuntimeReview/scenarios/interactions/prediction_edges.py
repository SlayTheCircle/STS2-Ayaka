"""Regression for deterministic feedback and explicit withholding; uses real CardPlay, never a substitute oracle."""
import argparse
import json
from pathlib import Path
from tests.RuntimeReview.scenarios.protocol import Session
from tests.RuntimeReview.scenarios.interactions.prediction import measure


def cases():
    yield dict(name='AYAKA_STRIKE', powers=[('VigorPower', 3), ('ForThePeoplePower', 1)])
    yield dict(name='AYAKA_STRIKE', powers=[('BladeResolvePower', 4), ('MaintenanceOilPower', 1), ('MutualBenefitPower', 1), ('BladeEchoPower', 1)])
    yield dict(name='AYAKA_STRIKE', powers=[('ComboMomentumPower', 1), ('DuplicationPower', 1)])
    yield dict(name='AYAKA_STRIKE', powers=[('BladeFinessePower', 1), ('BladeResolvePower', 4), ('DuplicationPower', 1)])
    yield dict(name='FROSTWIND_GRIT', powers=[('NoBlockThisTurnPower', 1)])
    yield dict(name='FROSTWIND_GRIT', powers=[('FrailPower', 1)])
    yield dict(name='FROSTWIND_GRIT', enemy_block=3)
    yield dict(name='GIVE_AND_TAKE', powers=[('MaintenanceOilPower', 1)])
    yield dict(name='BINGHUA_BURST', kind='Heavy', powers=[('MutualBenefitPower', 1), ('MaintenanceOilPower', 1), ('BladeFinessePower', 1)])
    yield dict(name='SHATTER_SHACKLES', enemy_vulnerable=3, powers=[('StrengthPower', 2)])
    yield dict(name='EDGE_UNSHEATHED', enemy_vulnerable=3, enemy_block=4)
    yield dict(name='TANGLE_SLASH', enemy_block=12, powers=[('StrengthPower', 2), ('WeakPower', 1)])
    yield dict(name='TECHNIQUE_STRIKE', kind='Heavy', powers=[('BladeFinessePower', 1)])
    yield dict(name='SWORD_SHADOW_BLUR', kind='Heavy', powers=[('NoDrawPower', 1)])
    # Unknown draw feedback is withheld, not assigned a guessed zero.
    yield dict(name='SWORD_SHADOW_BLUR', kind='Heavy', powers=[('DenseFootworkPower', 1)])
    yield dict(name='AYAKA_STRIKE', powers=[('CalmFocusPower', 1)])


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--port', type=int, required=True)
    parser.add_argument('--evidence', type=Path, required=True)
    parser.add_argument('--summary', type=Path, required=True)
    args = parser.parse_args()
    rows = []
    with args.evidence.open('w') as log:
        s = Session(args.port, log)
        try:
            for parameters in cases():
                row = measure(s, **parameters)
                if row['unavailable_reason']:
                    assert not row['prediction_lines'] and row['segment_total'] == 0, row
                else:
                    assert row['equal'] and row['hits_equal'], row
                rows.append(row)
                args.summary.write_text(json.dumps(rows, ensure_ascii=False, indent=2) + '\n')
                print(f"PASS {len(rows)} {row['card']} {row['kind']} "
                      f"{row['unavailable_reason'] or 'target and hit results equal'}", flush=True)
        finally:
            s.conn.close()


if __name__ == '__main__':
    main()
