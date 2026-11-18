#!/usr/bin/env bash
# 双变体打包:对每个游戏目标完整构建一次。默认(内部候选)只产出自适应单一安装包
#   —— 工坊变体布局 ZIP(根引导壳按运行时游戏版本选 lib/game-<目标>/ 变体)。
#   平铺单变体包有版本错配风险(2026-10-06「0.107.1 DLL 落进 0.111.0 运行时」事故类型),
#   内部交付一律不用——Dehya/Charlotte/Navia 交付惯例。
#   MOD_PACKAGE_CHANNEL=release 时额外产出每目标平铺安装 ZIP(GitHub Release 附件用,
#   清单 min_game_version 按实际游戏引用生成)。命名从实际清单读取,不执行上传。
# 目标引用目录可用 MOD_GAME_REFS_1131 / MOD_GAME_REFS_1071 覆盖(默认本机 libs/,CI 指向 checkout)。
set -euo pipefail
source "$(dirname "$0")/dev-env.sh"
python3 "$MOD_ROOT/scripts/audit-roster.py" --release
# 缺许可材料时在构建前中止,避免生成没有声明的候选包。
for notice in LICENSE LICENSING.md THIRD_PARTY_NOTICES.md; do
    [[ -s "$MOD_ROOT/$notice" ]] || { echo "错误: 缺许可文件 $notice。" >&2; exit 1; }
done
REFS_1131="${MOD_GAME_REFS_1131:-$MOD_ROOT/libs/game-0.113.1}"
REFS_1071="${MOD_GAME_REFS_1071:-$MOD_ROOT/libs/game-0.107.1}"
for d in "$REFS_1131" "$REFS_1071"; do
    [[ -f "$d/sts2.dll" ]] || { echo "错误: 缺游戏引用目录 $d。" >&2; exit 1; }
done

STAGE="$MOD_ROOT/mods-dist/variants"
rm -rf "$STAGE"
mkdir -p "$STAGE/0.113.1" "$STAGE/0.107.1"

echo '== 目标 0.113.1 完整构建 =='
GAME_REFS_DIR="$REFS_1131" RITSULIB_TARGET=0.113.0 "$MOD_ROOT/scripts/build.sh"
cp "$MOD_ROOT"/mods-dist/$MOD_ID/{$MOD_ID.json,$MOD_ID.dll,$MOD_ID.pck} "$STAGE/0.113.1/"

echo '== 目标 0.107.1 完整构建 =='
GAME_REFS_DIR="$REFS_1071" RITSULIB_TARGET=0.107.1 "$MOD_ROOT/scripts/build.sh"
cp "$MOD_ROOT"/mods-dist/$MOD_ID/{$MOD_ID.json,$MOD_ID.dll,$MOD_ID.pck} "$STAGE/0.107.1/"

echo '== 引导壳构建 =='
MOD_LOADER_GAME_REFS="$REFS_1071" "$MOD_ROOT/scripts/build-loader.sh"

python3 - "$MOD_ROOT" "$STAGE" <<'PYCODE'
import hashlib
import json
import os
import re
import sys
import zipfile
from pathlib import Path
root, stage = Path(sys.argv[1]), Path(sys.argv[2])
mod_id = os.environ['MOD_ID']
targets = ['0.107.1', '0.113.1']
channel_release = os.environ.get('MOD_PACKAGE_CHANNEL') == 'release'

base = json.loads((stage / '0.113.1' / f'{mod_id}.json').read_text(encoding='utf-8'))
version = base['version']
if not re.fullmatch(r'[0-9]+\.[0-9]+\.[0-9]+(?:-[0-9A-Za-z.]+)?', version):
    raise SystemExit('清单 version 无法用于发行包命名')

def semver(key):
    return tuple(int(part) for part in key.split('.'))

def sha256(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def write_zip(archive, folder_pairs, extra_texts):
    with zipfile.ZipFile(archive, 'w', zipfile.ZIP_DEFLATED) as package:
        for src, arc in folder_pairs:
            package.write(src, arc)
        for arc, text in extra_texts.items():
            package.writestr(arc, text)

install_notice = (
    f'Close the game before installing. Place {mod_id}/ under the game mods/ folder. '
    'Install the matching RitsuLib dependency. Original software is MIT-licensed; '
    f'see {mod_id}/LICENSE, LICENSING.md and THIRD_PARTY_NOTICES.md for scope and third-party rights. '
    'Artwork is not released under the software license.'
)
if not channel_release:
    install_notice += ' This is an internal candidate; see release notes for acceptance and compatibility.'

# 内部交付说明:放自适应包 ZIP 根(模组文件夹外),依赖下限从清单派生避免硬编码腐化。
dep = next((d for d in base.get('dependencies', []) if 'RitsuLib' in d['id']), None)
dep_line = (f"依赖 {dep['id']} {dep['min_version']}+(创意工坊订阅并保持自动更新)。"
            if dep else '安装 RitsuLib 依赖。')
internal_handoff_notice = (
    f'内部候选包(自适应游戏版本):把 {mod_id}/ 文件夹放进游戏 mods/ 目录即可;'
    '0.107.1 与 0.113.1 运行时由根引导壳自动选择 lib/game-<目标>/ 变体,无需区分游戏版本。'
    f'{dep_line}'
    '先关闭游戏再安装。软件部分 MIT 授权,见包内 LICENSE / LICENSING.md / THIRD_PARTY_NOTICES.md;美术素材不在软件授权范围内。'
)

licenses = {name: root / name for name in ('LICENSE', 'LICENSING.md', 'THIRD_PARTY_NOTICES.md')}
dist = root / 'mods-dist'
artifacts = []

# ① 每目标安装 ZIP(平铺,清单按实际游戏引用生成 min_game_version)——仅公开渠道产出;
#    内部候选不出平铺包(单变体包装错游戏版本即崩,交付一律用 ② 的自适应单一包)。
if channel_release:
    for target in targets:
        src = stage / target
        manifest = json.loads((src / f'{mod_id}.json').read_text(encoding='utf-8'))
        if manifest.get('min_game_version') != target:
            raise SystemExit(f'{target} 构建清单与实际游戏引用不一致')
        archive = dist / f'{mod_id}-{version}-game-{target}.zip'
        pairs = [(src / f'{mod_id}.dll', f'{mod_id}/{mod_id}.dll'),
                 (src / f'{mod_id}.pck', f'{mod_id}/{mod_id}.pck')]
        pairs += [(path, f'{mod_id}/{name}') for name, path in licenses.items()]
        write_zip(archive, pairs,
                  {f'{mod_id}/{mod_id}.json': json.dumps(manifest, ensure_ascii=False, indent=2) + '\n',
                   f'{mod_id}/INSTALL.txt': install_notice + '\n'})
        artifacts.append(archive)

# ② 工坊变体布局:根 = 引导壳 dll + 与目标无关的共享 pck(has_pck=true 走游戏原生挂载);
#    lib/game-<目标>/ 只放变体 dll。内容程序集须由 Loader 登记到游戏模型扫描通道。
#    根清单取最低游戏版本与既有依赖下限。
workshop = dist / 'workshop' / mod_id
if workshop.exists():
    import shutil
    shutil.rmtree(workshop)
(workshop / 'lib').mkdir(parents=True)
root_manifest = dict(base)
root_manifest['min_game_version'] = min(targets, key=semver)
(workshop / f'{mod_id}.json').write_text(json.dumps(root_manifest, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
(workshop / f'{mod_id}.dll').write_bytes((root / 'mods-dist' / 'loader' / f'{mod_id}.dll').read_bytes())
(workshop / f'{mod_id}.pck').write_bytes((stage / '0.113.1' / f'{mod_id}.pck').read_bytes())
for name, path in licenses.items():
    (workshop / name).write_bytes(path.read_bytes())
variants_doc = {'schema': 1, 'variants': [
    {'modVersion': version, 'minGameVersion': target, 'directory': f'lib/game-{target}',
     'dependencies': base['dependencies']}
    for target in targets
]}
(workshop / 'mod-variants.manifest').write_text(json.dumps(variants_doc, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
for target in targets:
    variant_dir = workshop / 'lib' / f'game-{target}'
    variant_dir.mkdir(parents=True)
    (variant_dir / f'{mod_id}.dll').write_bytes((stage / target / f'{mod_id}.dll').read_bytes())

workshop_zip = dist / f'{mod_id}-{version}-workshop.zip'
with zipfile.ZipFile(workshop_zip, 'w', zipfile.ZIP_DEFLATED) as package:
    for path in sorted(workshop.rglob('*')):
        if path.is_file():
            package.write(path, path.relative_to(workshop.parent))
    if not channel_release:
        # 仅写入 ZIP,不落工坊布局目录——该目录由 publish.sh 消费,保持与线上一致。
        package.writestr('INSTALL.txt', internal_handoff_notice + '\n')
artifacts.append(workshop_zip)

for archive in artifacts:
    checksum = sha256(archive)
    (archive.with_suffix(archive.suffix + '.sha256')).write_text(f'{checksum}  {archive.name}\n', encoding='utf-8')
    print(f'{"公开渠道候选包" if channel_release else "内部候选包(自适应单一包,交付用此包)"}: {archive.name}  SHA-256 {checksum[:16]}…')
print(f'包内清单版本: {version}; 变体目标: {", ".join(targets)}')
print(f'工坊布局目录: mods-dist/workshop/{mod_id}(根引导壳 + lib/game-<目标>/)')
if channel_release:
    print('本脚本不上传,发布由 Release 工作流与维护者验收完成。')
else:
    print('内部候选只产自适应单一包;平铺单变体包仅公开渠道(Release 工作流)产出。未上传。')
PYCODE

# 中间态清理:两次目标构建共用 build.sh 的平铺输出目录 mods-dist/$MOD_ID/,
# 流程结束时其尾态恒为最后一个目标的产物——中性目录名装着特定目标的 DLL,
# 是「拿错产物」陷阱(2026-10-06 实证:压测环境从该目录装配,0.107.1 DLL 落进
# 0.111.0 运行时,攻击管线 MissingMethodException)。打包流程的产物以
# variants/<目标>/ 与对应通道的 ZIP 为准;单目标场景的平铺输出由 build.sh 自行生成,不受影响。
rm -rf "$MOD_ROOT/mods-dist/$MOD_ID"
