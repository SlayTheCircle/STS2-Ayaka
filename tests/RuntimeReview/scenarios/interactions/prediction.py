"""Measure the installed predictor against real card plays; disagreements are findings, not passes."""
import argparse
import json
from pathlib import Path
from tests.RuntimeReview.scenarios.protocol import Session

ATTACKS = (
    'AYAKA_STRIKE', 'BINGHUA_BLOOM', 'BINGHUA_BLOSSOM', 'FROSTWIND_EXTINCTION',
    'FROSTBLADE_WELCOME', 'TOTAL_OFFENSIVE', 'BINGHUA_BURST', 'SHATTER_SHACKLES',
    'SWORD_SHADOW_BLUR', 'TECHNIQUE_STRIKE', 'LAST_STAND', 'CRISIS_RESOLVE',
    'CAUTIOUS_DECISION', 'TANGLE_SLASH', 'BLIZZARD_BLIND', 'FROSTWIND_GRIT',
    'EDGE_UNSHEATHED', 'FROSTGUARD_SLASH', 'GIVE_AND_TAKE', 'SHIELD_FORWARD',
    'SWORD_FLURRY', 'BINGHUA_SUBURI', 'TWIN_SPIRAL_STAB', 'FROSTSTORM_SWEEP',
    'BLADE_SPINE_BLOW', 'BINGHUA_STRIKE', 'BLADE_SURGE', 'IAI_DRAW',
    'SNOWSHADE_STORM', 'ASHFALL_SWEEP', 'ASSAULT_COVER', 'FROZEN_EXPANSE',
    'SKY_CLEAVER', 'UNEXPECTED_BLOW', 'FROSTWIND_RETURN',
)


def measure(s, name, kind='Light', upgrade=False, powers=(), enemy_vulnerable=0,
            enemy_block=0, original=False, options=None, target_index=0):
    # Every row starts a fresh actual battle, including history and relic latches.
    s.fight('CULTISTS_NORMAL')
    if name == 'TOTAL_OFFENSIVE':
        s.raw('STRIKE_IRONCLAD')
        s.play_raw('STRIKE_IRONCLAD')
        s.raw('DEFEND_IRONCLAD')
        s.play_raw('DEFEND_IRONCLAD')
    s.clean(kind)
    settings = {
        'PredictBaseGameCardsOnly': False, 'InvokeBaseGameHookListenersOnly': False,
        'InferCardOnPlayEffectsEnabled': True, 'CombatDamagePredictionEnabled': True,
        'ShowDriftWarnings': False,
    }
    settings.update(options or {})
    s.probe('foreseer_options', **settings)
    for power, amount in powers:
        s.power(power, amount)
    if enemy_vulnerable:
        s.rpc('debug_console', {'command': f'power VULNERABLE_POWER {enemy_vulnerable} {target_index + 1}'})
    if enemy_block:
        s.rpc('debug_console', {'command': f'block {enemy_block} {target_index + 1}'})
    # Give draw effects concrete candidates and keep scaling effects nonzero.
    s.raw('WOUND', 'Draw', 10)
    if name == 'SNOWSHADE_STORM':
        s.spawn('FROSTVEIL_GATE', count=2)
    # 2026-10-27 平衡:霜风重临计数堆由消耗牌堆改为弃牌堆;落雪如灰仍数消耗牌堆。
    if name == 'FROSTWIND_RETURN':
        s.spawn('FROSTVEIL_GATE', 'Discard', 2)
    if name == 'ASHFALL_SWEEP':
        s.spawn('FROSTVEIL_GATE', 'Exhaust', 2)
    entry = name if original else 'STS2_AYAKA_CARD_' + name
    s.probe('spawn', entry=entry, pile='Hand', upgrade=upgrade)
    s.probe('energy', amount=3 if name in ('FROZEN_EXPANSE', 'WHIRLWIND') else 20)
    forecast = s.probe('forecast', entry=entry, repeat=5, segments=True, target_index=target_index)
    assert forecast['unchanged'], ('prediction mutated real state', name, forecast)
    assert forecast['deterministic'], ('repeated prediction changed result', name, forecast)
    history_start = len(s.probe('prediction_snapshot')['damage_history'])
    before = s.combat()
    card = next(c for c in before['hand'] if c['id'] == 'CARD.' + entry)
    args = {'card': card['uid']}
    if card['target_type'] == 'AnyEnemy':
        args['target'] = before['enemies'][target_index]['uid']
    result = s.rpc('play_card', args)
    for _ in range(12):
        if 'card_select' not in result:
            break
        assert result['card_select']['min'] == 0, result
        result = s.rpc('select_cards', {'cards': []})
    assert 'card_select' not in result, result
    after = s.combat()
    actual_lines = s.probe('prediction_snapshot')['damage_history'][history_start:]
    actual = [b['hp'] - a['hp'] for b, a in zip(before['enemies'], after['enemies'])]
    predicted = sum(t['unblocked'] for t in forecast['predicted'])
    predicted_by_target = [0] * len(actual)
    predicted_lines_by_target = [[] for _ in actual]
    player_lines = []
    player_predicted = 0
    for target in forecast['predicted']:
        if target['target_index'] == -1:
            player_lines = target['lines']; player_predicted += target['unblocked']; continue
        assert 0 <= target['target_index'] < len(actual), target
        predicted_by_target[target['target_index']] += target['unblocked']
        predicted_lines_by_target[target['target_index']] = target['lines']
    actual_lines_by_target = [[] for _ in actual]
    for line in actual_lines:
        if line['target_index'] == -1: continue
        actual_lines_by_target[line['target_index']].append({'total': line['total'], 'unblocked': line['unblocked']})
    segments = sum(seg['amount'] for t in forecast['segments'] for seg in t['segments']
                   if seg['color'].lower().startswith('e8c91a'))
    assert segments == int(predicted), (name, segments, predicted)
    player_actual_hp_loss = before['hp'] - after['hp']
    if name == 'LAST_STAND' and forecast['predicted']:
        assert player_predicted == player_actual_hp_loss, ('self HP forecast differs', name, forecast, before, after)
    return {
        'card': name, 'kind': kind, 'upgrade': upgrade, 'powers': powers,
        'enemy_vulnerable': enemy_vulnerable, 'enemy_block': enemy_block,
        'options': options or {}, 'target_index': target_index,
        'projection_present': forecast['projection_present'], 'preview_vars': forecast['preview_vars'],
        'predicted': sum(predicted_by_target), 'actual': sum(actual), 'actual_by_target': actual,
        'prediction_lines': forecast['predicted'], 'segment_total': segments,
        'predicted_by_target': predicted_by_target,
        'actual_lines': actual_lines, 'hits_equal': predicted_lines_by_target == actual_lines_by_target,
        'player_prediction_lines': player_lines, 'player_predicted': player_predicted,
        'player_actual_hp_loss': player_actual_hp_loss,
        'equal': predicted_by_target == actual, 'pure': forecast['unchanged'],
        'deterministic': forecast['deterministic'],
        'risk': forecast['risk'], 'risk_reasons': forecast['risk_reasons'],
        'profile': forecast['profile'], 'unavailable_reason': forecast.get('unavailable_reason'),
    }


def cases(group):
    if group in ('all', 'cards'):
        for name in ATTACKS:
            for upgrade in (False, True):
                for kind in ('Light', 'Heavy'):
                    yield {'name': name, 'kind': kind, 'upgrade': upgrade}
    if group in ('all', 'combinations'):
        for name in ('STRIKE_IRONCLAD', 'TWIN_STRIKE', 'WHIRLWIND', 'SWORD_BOOMERANG'):
            yield {'name': name, 'original': True}
        for powers in (
            [('StrengthPower', 2)], [('WeakPower', 1)],
            [('HeronDanceVeilPower', 1)], [('MaintenanceOilPower', 1)],
            [('MutualBenefitPower', 1)], [('MutualBenefitPower', 1), ('MaintenanceOilPower', 1)],
            [('HeronDanceVeilPower', 1), ('MutualBenefitPower', 1), ('MaintenanceOilPower', 1)],
            [('ForThePeoplePower', 1)], [('BladeResolvePower', 4)], [('DuplicationPower', 1)],
        ):
            yield {'name': 'AYAKA_STRIKE', 'powers': powers}
        for name in ('TECHNIQUE_STRIKE', 'SWORD_SHADOW_BLUR', 'BINGHUA_BURST'):
            for powers in ([('BladeEchoPower', 1)], [('MaintenanceOilPower', 1)],
                           [('BladeEchoPower', 1), ('MaintenanceOilPower', 1), ('MutualBenefitPower', 1)]):
                yield {'name': name, 'kind': 'Heavy', 'powers': powers}
        for name in ('AYAKA_STRIKE', 'TECHNIQUE_STRIKE'):
            for kind in ('Light', 'Heavy'):
                yield {'name': name, 'kind': kind, 'enemy_vulnerable': 2, 'enemy_block': 2}
        for target in (0, 1):
            yield {'name': 'AYAKA_STRIKE', 'target_index': target}
        for options in ({'PredictBaseGameCardsOnly': True}, {'InferCardOnPlayEffectsEnabled': False},
                        {'ShowDriftWarnings': True}, {'CombatDamagePredictionEnabled': False}):
            yield {'name': 'AYAKA_STRIKE', 'options': options}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--port', type=int, required=True)
    parser.add_argument('--evidence', type=Path, required=True)
    parser.add_argument('--summary', type=Path, required=True)
    parser.add_argument('--strict', action='store_true', help='Fail any shown forecast whose target/hit results disagree')
    parser.add_argument('--group', choices=('all', 'cards', 'combinations'), default='all')
    args = parser.parse_args()
    rows = []
    with args.evidence.open('w') as log:
        s = Session(args.port, log)
        try:
            for parameters in cases(args.group):
                row = measure(s, **parameters)
                if args.strict and not row['unavailable_reason'] and not row['options'].get('PredictBaseGameCardsOnly') and row['options'].get('CombatDamagePredictionEnabled', True):
                    assert row['equal'] and row['hits_equal'], ('shown forecast differs from actual play', row)
                rows.append(row)
                args.summary.write_text(json.dumps(rows, ensure_ascii=False, indent=2) + '\n')
                print(f"MEASURE {len(rows)} {row['card']} {row['kind']} upgrade={row['upgrade']} "
                      f"predict={row['predicted']} actual={row['actual']} pure={row['pure']}", flush=True)
        finally:
            s.conn.close()
    print(f"COMPLETE {len(rows)} measurements; {sum(not r['equal'] for r in rows)} disagreements; "
          f"{sum(r['pure'] for r in rows)} state-preserving predictions", flush=True)


if __name__ == '__main__':
    main()
