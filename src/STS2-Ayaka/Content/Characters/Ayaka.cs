using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Animation;
using STS2RitsuLib.Interop.AutoRegistration;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Cards;
using AyakaMod.Content.PotionPools;
using AyakaMod.Content.RelicPools;
using AyakaMod.Content.Relics;
using AyakaMod.Content.Timeline;
using AyakaMod.Content.Visuals;

namespace AyakaMod.Content.Characters;

/// <summary>
/// 神里绫华:初始卡组 打击×4/防御×4/冰华烂漫/霜风呼啸,生命 80(原案)。
/// 资产档案由 AyakaCharacterAssets 显式借用铁甲,见 ModEntry 的接线(美术批次落地后逐槽替换)。
/// 世界线四章见 Content/Timeline(揭示条件挂本类特性)。
/// </summary>
[RegisterCharacter]
[UnlockEpochAfterRunAs(typeof(Ayaka1Epoch))]        // 第一章·高塔的传说:完成一局绫华
[UnlockEpochAfterWinAs(typeof(Ayaka2Epoch))]        // 第二章·荒疫的传播:首次通关
[UnlockEpochAfterBossVictories(typeof(Ayaka3Epoch), 3)] // 第三章·无尽的秘宝:累计击败 3 首领
[UnlockEpochAfterAscensionOneWin(typeof(Ayaka4Epoch))]  // 第四章·尽头的疑问:进阶 1 通关
public sealed class Ayaka : CharacterModel
{
    public override Color NameColor => AyakaTheme.Primary;

    public override CharacterGender Gender => CharacterGender.Feminine;

    // 角色不锁定——UnlocksAfterRunAs 维持 null。
    protected override CharacterModel? UnlocksAfterRunAs => null;

    public override int StartingHp => 80;

    public override int StartingGold => 99;

    public override CardPoolModel CardPool => ModelDb.CardPool<AyakaCardPool>();

    public override RelicPoolModel RelicPool => ModelDb.RelicPool<AyakaRelicPool>();

    public override PotionPoolModel PotionPool => ModelDb.PotionPool<AyakaPotionPool>();

    public override IEnumerable<CardModel> StartingDeck => new CardModel[]
    {
        ModelDb.Card<AyakaStrike>(),
        ModelDb.Card<AyakaStrike>(),
        ModelDb.Card<AyakaStrike>(),
        ModelDb.Card<AyakaStrike>(),
        ModelDb.Card<AyakaDefend>(),
        ModelDb.Card<AyakaDefend>(),
        ModelDb.Card<AyakaDefend>(),
        ModelDb.Card<AyakaDefend>(),
        ModelDb.Card<BinghuaBloom>(),
        ModelDb.Card<FrostwindHowl>(),
    };

    public override IReadOnlyList<RelicModel> StartingRelics => new RelicModel[] { ModelDb.Relic<Relics.HeronHairpin>() };

    public override float AttackAnimDelay => 0.15f;

    public override float CastAnimDelay => 0.4f;

    public override Color EnergyLabelOutlineColor => AyakaTheme.Outline;

    public override Color DialogueColor => AyakaTheme.Ink;

    public override Color MapDrawingColor => AyakaTheme.Ink;

    public override Color RemoteTargetingLineColor => AyakaTheme.Primary;

    public override Color RemoteTargetingLineOutline => AyakaTheme.Outline;

    // 占位:复用铁甲的切场音效,待配音接入后替换。
    public override string CharacterTransitionSfx => "event:/sfx/ui/wipe_ironclad";

#if !MOD_GAME_0107_1
    // 0.107.1 无此虚属性,其 GenerateAnimator 硬编码的默认映射与本覆写逐项相同,省略即等价。
    protected override List<(AnimState, string)> AnimationStates => new List<(AnimState, string)>
    {
        (new AnimState("attack"), "Attack"),
        (new AnimState("hurt"), "Hit"),
        (new AnimState("cast"), "Cast"),
    };
#endif

    public override List<string> GetArchitectAttackVfx()
    {
        return new List<string> { "vfx/vfx_attack_slash", "vfx/vfx_heavy_blunt", "vfx/vfx_bloody_impact" };
    }
}
