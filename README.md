# STS2-Ayaka · 神里绫华

[English](README.en.md)

《杀戮尖塔 2》的神里绫华角色模组。当前版本0.4.0。当前实现与限制见 [STATUS.md](STATUS.md)。

游戏支持仅跟随官方稳定版与 Beta 分支各自的最新版，不为旧版本提供 LTS 或持续兼容维护。支持政策见[版本与兼容约定](docs/dev/versioning.md)。

围绕轻击／重击、打击／防御强化与霜见雪关扉展开战斗，包含91张卡牌（其中五张为联机专属）与1张生成状态牌、5件遗物、3种药水、专属事件、世界线四章及先古对话，支持简体中文、英文与韩文。

## 获取与安装

发行版通过GitHub及Steam工坊提供。当前仓库提供源码、中英韩三语本地化、文本资源配置及整理后的公开设计资料。推荐经[Steam工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3817727143)订阅安装,并一并订阅 [RitsuLib](https://steamcommunity.com/sharedfiles/filedetails/?id=3747602295)——工坊物品按当前游戏版本自动选择内容,切换分支无需换装;也可从 [GitHub Releases](https://github.com/SlayTheCircle/STS2-Ayaka/releases) 下载对应游戏目标的安装包,将其中 `STS2-Ayaka/` 目录放入游戏 `mods/`。安装或覆盖前关闭游戏(游戏会递归扫描 `mods/` 下一切含清单的目录,备份移出 `mods/`);保存原版本包便于回退。依赖最低版本以[模组清单](STS2-Ayaka.json)为准。源码检出中不包含多媒体,单独编译 DLL 不构成可安装的完整包。

目标平台为Windows／Steam，0.2.0新增联机卡；实际主机／客户端同步仍待实机复验。Random Foreseer为可选插件；适配版本、中途读档及其他限制见[STATUS](STATUS.md)。报告问题见[获取帮助](SUPPORT.md)。

## 开发

前置:Bash、Python 3.11+、由 `global.json` 选择的 .NET SDK。完整素材构建还需要 Godot 4.5.1 标准版及本地美术。游戏引用来自贡献者自己安装的对应游戏分支;RitsuLib 需要完整的 `compat/`、`shared/` 和 `RitsuLib.References.props`。

```bash
cp .local-dev.env.example .local-dev.env   # 在本机配置中填写依赖和工具位置
./scripts/check.sh                 # 源码检查,不要求游戏 DLL 或美术
./scripts/restore-refs.sh          # 从 GAME_DIR 复制对应分支编译引用
./scripts/build.sh --dll-only      # 只编译 DLL
./scripts/check.sh --full          # 完整素材、编译、PCK 检查
```

详细配置、平台范围和构建步骤见[贡献指南](CONTRIBUTING.md)及[构建管线](docs/dev/pipeline.md)。本地开发工作区存在时,先阅读私有入口 `local_dev/README.md`。

## 文档

- [文档导航](docs/README.md) · [开发规范](docs/dev/README.md) · [设计资料](docs/design/README.md) · [技术历史](docs/history/README.md) · [变更记录](CHANGELOG.md) · [路线图](docs/roadmap.md)
- 社区文件:[行为准则](CODE_OF_CONDUCT.md)、[安全策略](SECURITY.md)、[获取帮助](SUPPORT.md)、[贡献署名](CREDITS.md)。

## 许可与素材

原创软件采用 [MIT](LICENSE),具体范围见[许可说明](LICENSING.md)和[第三方说明](THIRD_PARTY_NOTICES.md)。美术母版存放于私有仓，不随源码公开，也不使用Git LFS。维护者可通过Steam工坊及GitHub Releases分发完整安装包；素材不开放单独再分发，不适用软件MIT许可。美术包含AI生成素材，贡献见[署名](CREDITS.md)。

本仓库由 [STS2-Template](https://github.com/SlayTheCircle/STS2-Template) 派生。
