#!/usr/bin/env python3
"""中英韩三语键、文本资源与完整素材检查；源码模式明确跳过多媒体存在性。"""
import argparse
import json
import re
from pathlib import Path

import modmeta
import asset_contract

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--source-only', action='store_true', help='不要求未公开的多媒体文件；保留中英韩三语键与文本资源检查')
args = parser.parse_args()
ROOT = Path(__file__).resolve().parent.parent
MOD_ID = modmeta.mod_id(ROOT)
SRC_DIR = modmeta.src_dir(ROOT)
errors = []
required_tables = {'cards', 'powers', 'relics', 'potions', 'characters', 'card_keywords',
                   'card_selection', 'events', 'enchantments', 'epochs', 'ancients'}
tables = required_tables | {p.stem for lang in ('zhs', 'eng', 'kor')
                           for p in (ROOT / 'localization' / lang).glob('*.json')}
for table in sorted(tables):
    keys = {}
    values_by_lang = {}
    for lang in ('zhs', 'eng', 'kor'):
        path = ROOT / 'localization' / lang / f'{table}.json'
        try:
            values = json.loads(path.read_text(encoding='utf-8'))
            if not isinstance(values, dict):
                raise ValueError('本地化表必须为 JSON 对象')
            values_by_lang[lang] = values
            keys[lang] = set(values)
        except (OSError, ValueError) as error:
            errors.append(f'{lang}/{table}.json: {error}')
    if len(keys) == 3:
        for a in keys:
            for b in keys:
                if a == b:
                    continue
                extra = keys[a] - keys[b]
                if extra:
                    errors.append(f'键不对齐: {a}/{table}.json 多出 {sorted(extra)[:5]}')
        for lang, values in values_by_lang.items():
            for key, text in values.items():
                if not isinstance(text, str):
                    errors.append(f'{lang}/{table}.json: {key} 的值必须是字符串')
                    continue
                if key not in values_by_lang['eng']:
                    continue
                expected = sorted(re.findall(r'\{[^{}]+\}', values_by_lang['eng'][key]))
                actual = sorted(re.findall(r'\{[^{}]+\}', text))
                if actual != expected:
                    errors.append(f'{lang}/{table}.json: {key} 占位符与 eng 不一致')
                open_tags = []
                for tag in re.findall(r'\[/?[a-zA-Z_0-9]+(?:=[^\]]*)?\]', text):
                    name = tag.strip('[]').lstrip('/').split('=')[0]
                    if tag.startswith('[/'):
                        if not open_tags or open_tags.pop() != name:
                            errors.append(f'{lang}/{table}.json: {key} 标签未配对: {tag}')
                    else:
                        open_tags.append(name)
                if open_tags:
                    errors.append(f'{lang}/{table}.json: {key} 标签未闭合: {open_tags}')


def need(path, what):
    if not path.is_file():
        errors.append(f'{what}: 缺 {path.relative_to(ROOT)}')


if not args.source_only:
    for texture in asset_contract.textures(ROOT):
        relative = texture['path'].removeprefix('res://')
        path = ROOT / 'assets' / relative if relative.startswith(MOD_ID + '/') else ROOT / 'assets/global' / relative
        need(path, 'PCK 纹理')

# 显式自有资源路径覆盖事件和角色；源码模式仍检查文本资源。
for source in SRC_DIR.rglob('*.cs'):
    for resource in re.findall(rf'"res://{MOD_ID}/([^"{{}}]+)"', source.read_text(encoding='utf-8')):
        path = ROOT / f'assets/{MOD_ID}' / resource
        if not args.source_only or path.suffix in ('.tscn', '.tres', '.gd'):
            need(path, f'代码资源 {source.relative_to(ROOT)}')

for scene in (ROOT / f'assets/{MOD_ID}/scenes').rglob('*.tscn'):
    for resource in re.findall(rf'path="res://{MOD_ID}/([^"{{}}]+)"', scene.read_text(encoding='utf-8')):
        path = ROOT / f'assets/{MOD_ID}' / resource
        if not args.source_only or path.suffix in ('.tscn', '.tres', '.gd'):
            need(path, f'场景资源 {scene.relative_to(ROOT)}')

for error in errors:
    print('错误:', error)
if errors:
    raise SystemExit(1)
print(f'中英韩三语键与资源检查通过（{len(tables)} 张本地化表）')
if args.source_only:
    print('未执行：多媒体存在性检查（--source-only）；完整素材验收需不带此参数运行。')
else:
    print('完整素材存在性检查通过。')
