"""Protect semantic tooltip coverage and preview identity in the actual loaded game models."""
from pathlib import Path
import argparse
import collections
import json
import re

from .protocol import Session

GOLD = re.compile(r'\[gold\](.*?)\[/gold\]')
PREVIEWS = {
    'FrostveilGate': ['FrostguardSlash', 'FrostwindReturn', 'SkyCleaver', 'SnowshadeStorm',
                     'SnowboundGate', 'FrostwindTorrent', 'HomewardBlizzard', 'SacredSakuraSnow',
                     'SharedFeast', 'FrostwindEdge', 'FrozenMiles', 'SnowcrestIce',
                     'FrostwindEdgePower', 'FrozenMilesPower', 'SnowcrestIcePower'],
    'AyakaStrike': ['ForThePeople'],
    'AyakaDefend': ['AyakaDefendStrengthPower'],
    'BinghuaSuburi': ['BinghuaGuard'],
    'FrostwindGrace': ['FrostwindDance'],
    'ComboMomentum': ['ComboMomentumStrengthPower'],
    'DailyDiligence': ['DailyDiligenceStrengthPower'],
    'TangleSlash': ['TangleSlashStrengthPower'],
}

# A gold term denotes a concept or a specific card. Test the native IDs rather than just titles.
CONCEPTS = {
    '活力': 'POWER.VIGOR_POWER', 'vigor': 'POWER.VIGOR_POWER', '활력': 'POWER.VIGOR_POWER',
    '力量': 'POWER.STRENGTH_POWER', 'strength': 'POWER.STRENGTH_POWER', '힘': 'POWER.STRENGTH_POWER',
    '敏捷': 'POWER.DEXTERITY_POWER', 'dexterity': 'POWER.DEXTERITY_POWER', '민첩': 'POWER.DEXTERITY_POWER',
    '易伤': 'POWER.VULNERABLE_POWER', 'vulnerable': 'POWER.VULNERABLE_POWER', '취약': 'POWER.VULNERABLE_POWER',
    '虚弱': 'POWER.WEAK_POWER', 'weak': 'POWER.WEAK_POWER', '약화': 'POWER.WEAK_POWER',
    '脆弱': 'POWER.FRAIL_POWER', 'frail': 'POWER.FRAIL_POWER', '손상': 'POWER.FRAIL_POWER',
    '无实体': 'POWER.INTANGIBLE_POWER', 'intangible': 'POWER.INTANGIBLE_POWER', '불가침': 'POWER.INTANGIBLE_POWER',
    '再生': 'POWER.REGEN_POWER', 'regen': 'POWER.REGEN_POWER', '재생': 'POWER.REGEN_POWER',
    '格挡': 'static_hover_tips.BLOCK.', 'block': 'static_hover_tips.BLOCK.', '방어도': 'static_hover_tips.BLOCK.',
    '击晕': 'intents.STUN.', 'stun': 'intents.STUN.', '기절': 'intents.STUN.',
    '消耗': 'card_keywords.EXHAUST.', 'exhaust': 'card_keywords.EXHAUST.', 'exhausted': 'card_keywords.EXHAUST.', '소멸': 'card_keywords.EXHAUST.',
    '虚无': 'card_keywords.ETHEREAL.', 'ethereal': 'card_keywords.ETHEREAL.', '휘발성': 'card_keywords.ETHEREAL.',
    '保留': 'card_keywords.RETAIN.', 'retain': 'card_keywords.RETAIN.', '보존': 'card_keywords.RETAIN.',
    '固有': 'card_keywords.INNATE.', 'innate': 'card_keywords.INNATE.', '선천성': 'card_keywords.INNATE.',
    '不能被打出': 'card_keywords.UNPLAYABLE.', 'unplayable': 'card_keywords.UNPLAYABLE.', '사용불가': 'card_keywords.UNPLAYABLE.',
    '轻击': 'card_keywords.STS2_AYAKA_KEYWORD_LIGHT_HIT.', 'light hit': 'card_keywords.STS2_AYAKA_KEYWORD_LIGHT_HIT.', '경격': 'card_keywords.STS2_AYAKA_KEYWORD_LIGHT_HIT.',
    '重击': 'card_keywords.STS2_AYAKA_KEYWORD_HEAVY_HIT.', 'heavy hit': 'card_keywords.STS2_AYAKA_KEYWORD_HEAVY_HIT.', '중격': 'card_keywords.STS2_AYAKA_KEYWORD_HEAVY_HIT.',
    '冰华': 'card_keywords.STS2_AYAKA_KEYWORD_FAMILY_BINGHUA.', 'frostbloom': 'card_keywords.STS2_AYAKA_KEYWORD_FAMILY_BINGHUA.', '빙화': 'card_keywords.STS2_AYAKA_KEYWORD_FAMILY_BINGHUA.',
    '霜风': 'card_keywords.STS2_AYAKA_KEYWORD_FAMILY_FROSTWIND.', 'frostwind': 'card_keywords.STS2_AYAKA_KEYWORD_FAMILY_FROSTWIND.', '서리바람': 'card_keywords.STS2_AYAKA_KEYWORD_FAMILY_FROSTWIND.',
    'frostblooms': 'card_keywords.STS2_AYAKA_KEYWORD_FAMILY_BINGHUA.',
    'frostwinds': 'card_keywords.STS2_AYAKA_KEYWORD_FAMILY_FROSTWIND.',
    '绫华初始卡牌': 'card_keywords.STS2_AYAKA_KEYWORD_FAMILY_STARTING_CARDS.',
    'ayaka starting card': 'card_keywords.STS2_AYAKA_KEYWORD_FAMILY_STARTING_CARDS.',
    '아야카 초기 카드': 'card_keywords.STS2_AYAKA_KEYWORD_FAMILY_STARTING_CARDS.',
}


def verify(rows, baseline=None, lang=None):
    assert len(rows) == 243
    assert collections.Counter(r['kind'] for r in rows) == {'card': 183, 'power': 52, 'relic': 5, 'potion': 3}
    models = collections.defaultdict(list)
    inherited_duplicates = 0
    for row in rows:
        models[row['model']].append(row)
        ids = [t['id'] for t in row['tips']]
        assert len(ids) == len(set(ids)), (row['model'], 'duplicate rendered ID', ids)
        duplicate_ids = {tip for tip, count in collections.Counter(row['raw_tip_ids']).items() if count > 1}
        # Temporary attribute powers include the origin relic's tips and their native attribute.
        # The standard UI removes that one inherited duplicate by ID.
        if duplicate_ids:
            assert row['model'] in ['HeronFanDexterityPower', 'HeronFanStrengthPower',
                                    'HeronHairpinDexterityPower', 'HeronHairpinStrengthPower']
            attribute = 'DEXTERITY' if 'Dexterity' in row['model'] else 'STRENGTH'
            assert duplicate_ids == {'POWER.' + attribute + '_POWER'}, (row['model'], duplicate_ids)
            inherited_duplicates += 1
    assert len(models) == 152
    if lang == 'kor':
        for row in rows:
            if row['model'] == 'NoBlockThisTurnPower':
                continue
            for field in ('title', 'description'):
                text = row[field]
                assert 'STS2_AYAKA' not in text, (row['model'], field, text)
                assert any('\uac00' <= char <= '\ud7a3' for char in text), (row['model'], field, text)
        expected_titles = {
            'AyakaStrike': '타격',
            'ParryDefense': '막아내는 수비',
            'WeakPointDefenseAuraPower': '약점 수비',
            'MaintenanceOil': '도검 관리 연고',
            'HeronHairpin': '백로 머리 장식',
            'WeatheredGoban': '오래된 쇼기판',
            'FontaineIncense': '폰타인에서 온 디퓨저',
        }
        for model, expected in expected_titles.items():
            assert {r['title'] for r in models[model]} == {expected}, (model, models[model])
    preview_links = 0
    for preview, sources in PREVIEWS.items():
        for source in sources:
            for row in models[source]:
                tips = [t for t in row['tips'] if t['kind'] == 'card' and t['model'] == preview]
                assert len(tips) == 1 and not tips[0]['upgraded'], (source, preview, row['upgraded'], tips)
                preview_links += 1

    gold_links = 0
    titles = {r['title'].casefold(): r['model'] for r in rows if r['kind'] == 'card' and not r['upgraded']}
    for row in rows:
        ids = [t['id'] for t in row['tips']]
        previews = {t['model'] for t in row['tips'] if t['kind'] == 'card'}
        for gold in GOLD.findall(row['description']):
            term = gold.casefold()
            named_card = titles.get(term) or (titles.get(term[:-1]) if term.endswith('s') else None)
            if named_card in previews:
                pass
            elif term in ['打击', 'strike', 'strikes', '防御', 'defend', 'defends', '타격', '수비']:
                family, basic = ('STRIKE', 'AyakaStrike') if term in ['打击', 'strike', 'strikes', '타격'] else ('DEFEND', 'AyakaDefend')
                assert any('KEYWORD_FAMILY_' + family + '.' in tip for tip in ids) or basic in previews, (row['model'], gold)
            elif term in CONCEPTS:
                assert any(CONCEPTS[term] in tip for tip in ids), (row['model'], row['upgraded'], gold, ids)
            else:
                # Generated card plurals use the singular card identity.
                card = titles.get(term) or (titles.get(term[:-1]) if term.endswith('s') else None)
                assert card is not None and card in previews, (row['model'], 'unexplained gold term', gold, ids)
            gold_links += 1

    # Both tiers use RetainHandPower; upgrades improve draw instead of adding the Retain keyword.
    for row in models['StillnessStance']:
        assert sum('card_keywords.RETAIN.' in t['id'] for t in row['tips']) == 1
        assert 'Retain' not in row['keywords']
    for row in models['NimbleEvade']:
        assert any('KEYWORD_HEAVY_HIT.' in t['id'] for t in row['tips'])
    if baseline is not None:
        before = {(r['model'], r['upgraded']): r for r in baseline}
        assert set(before) == {(r['model'], r['upgraded']) for r in rows}
        for row in rows:
            assert row['keywords'] == before[row['model'], row['upgraded']]['keywords'], (row['model'], 'gameplay keywords changed')
    return {'model_rows': len(rows), 'models': len(models), 'preview_links': preview_links,
            'gold_links': gold_links, 'native_inherited_duplicates_removed': inherited_duplicates}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--port', type=int, required=True)
    parser.add_argument('--lang', choices=['zhs', 'eng', 'kor'], required=True)
    parser.add_argument('--evidence', type=Path, required=True)
    parser.add_argument('--summary', type=Path, required=True)
    parser.add_argument('--baseline', type=Path)
    args = parser.parse_args()
    baseline = json.loads(args.baseline.read_text())['rows'] if args.baseline else None
    with args.evidence.open('w') as log:
        session = Session(args.port, log)
        try:
            session.rpc('set_lang', {'lang': args.lang})
            result = session.probe('hover_tips')
            summary = verify(result['rows'], baseline, args.lang)
            assert session.probe('hover_tips')['rows'] == result['rows'], 'Repeated read changed the tip set'
            args.summary.write_text(json.dumps({'checks': summary, 'rows': result['rows']}, ensure_ascii=False, indent=2))
            print(json.dumps(summary))
        finally:
            session.rpc('quit')
            session.conn.close()


if __name__ == '__main__':
    main()
