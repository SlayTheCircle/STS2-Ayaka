using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Mechanics;

/// <summary>
/// 轻重击内核(裁定 K1-K10,2026-10-07)。
/// 判定侧:本回合打出的第奇/偶数张牌为轻/重击——纯查询战斗史 CardPlaysStarted
/// (引擎在 OnPlay 前入史,卡牌自身计入,任何打出方式都计数;K1/K2)。
/// 调度侧(B2b):卡牌不再裸查 IsLightHit/IsHeavyHit 结算效果,改走 EffectFires/ApplyEffect/
/// RegisterEffect 三件——由本类统一处理:[白鹭之舞]整回合抑制(K8)、[相得益彰]双重结算(K7,
/// 首次查询即消耗待定标记,该卡后续两种查询都按双重返)、保养油膏三倍触发(R4:只放大首个
/// 实际结算段,双重结算时轻段先吃)、[刀光剑影]每回合首次重击额外一次(K9);并在每次实际触发后
/// 登记计数与通知 <see cref="IParityListener"/> 监听 Power(以轻驭重/连击之势/剑走偏锋等)。
/// 出其不意读 TriggersThisTurn(K6:随回合重置,含轻+重)。
/// 预览侧:NextHitKind/PreviewKind/PreviewFires 为无副作用纯查询,供卡牌数字预览
/// (ParityVars)、白鹭发簪/折扇角标与 Power 预览兜底(剑意凛然/弱点防御)共用。
/// 已知边界(与白鹭发簪闩锁同类,记 STATUS 证据边界):触发计数为静态字典,战斗中读档会清零
/// (本回合已触发计数丢失、每回合首次类门限可能重开);跨战斗残留已按 CombatState 实例变更清零
/// (见 StateFor,2026-10-07 审查);多人模式同一轮内两侧玩家共享轮号,
/// 后手玩家回合不重置计数(单人为主目标,记录待观察)。
/// </summary>
public static class AyakaParity
{
    public enum HitKind { Light, Heavy }

    /// <summary>轻重击效果实际触发时的监听接口,由需要感知触发的 Power 实现。</summary>
    public interface IParityListener
    {
        Task OnParityTriggered(PlayerChoiceContext choiceContext, HitKind kind, CardModel card);
    }

    /// <summary>保养油膏的触发倍数(裁定 R4)。</summary>
    public const int OilTriggerTimes = 3;

    // ---- 判定(纯查询,保留给只问奇偶不结算效果的调用方) ----

    public static HitKind KindOf(CardPlay cardPlay)
    {
        int playsThisTurn = OwnPlaysThisTurn(cardPlay.GetPlayer(), cardPlay.Card.CombatState);
        return (playsThisTurn & 1) == 1 ? HitKind.Light : HitKind.Heavy;
    }

    private static int OwnPlaysThisTurn(Player player, ICombatState? combatState)
        => CombatManager.Instance.History.CardPlaysStarted.Count((CardPlayStartedEntry e) =>
            e.CardPlay.GetPlayer() == player
            && e.HappenedThisTurn(combatState));

    public static bool IsLightHit(CardPlay cardPlay) => KindOf(cardPlay) == HitKind.Light;

    public static bool IsHeavyHit(CardPlay cardPlay) => KindOf(cardPlay) == HitKind.Heavy;

    // ---- 预览(无副作用,供卡牌数字预览/遗物角标/Power 预览兜底) ----

    /// <summary>
    /// 假想「该玩家现在打出下一张牌」的判定:本回合已开始结算的打出数 +1 的奇偶。
    /// 与 <see cref="KindOf(CardPlay)"/> 同源(引擎在结算前入史,实算时自身那张已在计数里,
    /// 预览时那张还没打,故 +1 对齐)。白鹭发簪/折扇的角标也读本查询。
    /// </summary>
    public static HitKind NextHitKind(Player player)
    {
        int ordinal = OwnPlaysThisTurn(player, player.Creature.CombatState) + 1;
        return (ordinal & 1) == 1 ? HitKind.Light : HitKind.Heavy;
    }

    /// <summary>假想「这张牌现在打出」的判定(NextHitKind 的按卡便捷入口)。</summary>
    public static HitKind PreviewKind(CardModel card) => NextHitKind(card.Owner);

    /// <summary>
    /// 伤害/格挡加成类 Power(剑意凛然/弱点防御)的重击判据:有 cardPlay(0.111 实算)按本次打出判定;
    /// 无 cardPlay 时两种情况——预览管线两版都传 null,按「假想下一张」(+1)判定;
    /// 0.107.1 实算垫片同样传 null,但此时该卡本回合已有入史打出(K1/K2:入史先于结算),
    /// 按「已打出」口径(不加 1)判定——顺带修复 0.107.1 实算不加成的已知降级。
    /// 已打出又回手的卡余响内预览会误按已打出口径,偏差可忽略(记边界)。
    /// </summary>
    public static bool IsHeavyFor(CardModel? card, CardPlay? cardPlay)
    {
        if (card is null || card.CombatState is null)
        {
            return false;
        }
        if (cardPlay is not null)
        {
            return KindOf(cardPlay) == HitKind.Heavy;
        }
        bool alreadyStarted = CombatManager.Instance.History.CardPlaysStarted.Any((CardPlayStartedEntry e) =>
            ReferenceEquals(e.CardPlay.Card, card)
            && e.HappenedThisTurn(card.CombatState));
        int ordinal = OwnPlaysThisTurn(card.Owner, card.CombatState) + (alreadyStarted ? 0 : 1);
        return (ordinal & 1) == 0;
    }

    /// <summary>
    /// <see cref="EffectFires"/> 的无副作用镜像,供伤害/格挡预览取数:白鹭之舞抑制→0;
    /// 相得益彰待定(_power 仍在)→双面都结算;保养油膏→首段侧 ×3(双面卡按轻段为首段,
    /// 与 R4 实算一致;「重侧独占卡 + 双重 + 油膏」的罕见组合预览按 ×1 近似,当前无此卡);
    /// 刀光剑影→本回合首次重击 +1(按已登记计数,同 K9)。不消耗待定标记、不移除油膏。
    /// </summary>
    public static int PreviewFires(CardModel card, HitKind kind)
    {
        Player player = card.Owner;
        if (IsSuppressed(player))
        {
            return 0;
        }
        bool isDual = player.Creature.GetPower<MutualBenefitPower>() is not null;
        if (!isDual && PreviewKind(card) != kind)
        {
            return 0;
        }
        int fires = 1;
        if ((!isDual || kind == HitKind.Light) && player.Creature.GetPower<MaintenanceOilPower>() is not null)
        {
            fires = OilTriggerTimes;
        }
        if (kind == HitKind.Heavy && StateFor(player).Heavy == 0
            && player.Creature.GetPower<BladeEchoPower>() is not null)
        {
            fires += 1;
        }
        return fires;
    }

    // ---- 效果结算调度 ----

    /// <summary>[白鹭之舞]抑制中:本回合轻/重效果一律不触发(K8)。</summary>
    public static bool IsSuppressed(Player player) =>
        player.Creature.GetPower<HeronDanceVeilPower>() is not null;

    /// <summary>
    /// 查询本卡此侧效果的结算次数:0=不触发(非该侧/被抑制),1=常规,3=保养油膏,
    /// 再+1=[刀光剑影]每回合首次重击。有副作用:消耗[相得益彰]待定标记与保养油膏。
    /// 修饰数值型卡(如打击的轻击减伤)用本查询+<see cref="RegisterEffect"/>;
    /// 独立后置效果用 <see cref="ApplyEffect"/> 一把梭。同卡同侧只查询一次。
    /// </summary>
    public static async Task<int> EffectFires(CardPlay cardPlay, HitKind kind)
    {
        Player player = cardPlay.GetPlayer();
        TurnState state = StateFor(player);
        if (IsSuppressed(player))
        {
            // K7×K8 裁定(Mirror 第二轮回执):相得益彰的待定标记被白鹭之舞直接吞掉,不顺延。
            if (player.Creature.GetPower<MutualBenefitPower>() is { } swallowed)
            {
                await PowerCmd.Remove(swallowed);
            }
            return 0;
        }
        DualState dual = DualStateFor(player);
        bool isDual = dual.Play is not null
            && dual.Round == CurrentRound(player)
            && ReferenceEquals(dual.Play, cardPlay);
        if (player.Creature.GetPower<MutualBenefitPower>() is { } pending)
        {
            // K7:首次查询进入双重结算,消耗待定标记;引用判等,新打出是新实例。
            await PowerCmd.Remove(pending);
            dual.Play = cardPlay;
            dual.Round = CurrentRound(player);
            dual.LightQueried = kind == HitKind.Light;
            isDual = true;
        }
        if (isDual && kind == HitKind.Light)
        {
            dual.LightQueried = true;
        }
        if (!isDual && KindOf(cardPlay) != kind)
        {
            return 0;
        }
        int fires = 1;
        // R4:油膏只放大首个实际结算段——双重结算时轻段先吃(无轻段则重段即首段)。
        bool firstSegment = !isDual || kind == HitKind.Light || !dual.LightQueried;
        if (firstSegment && player.Creature.GetPower<MaintenanceOilPower>() is { } oil)
        {
            fires = OilTriggerTimes;
            await PowerCmd.Remove(oil);
        }
        // K9:刀光剑影——每回合第一次触发的重击效果额外一次(判定按打出数计,本就独立于效果次数)。
        if (kind == HitKind.Heavy && state.Heavy == 0
            && player.Creature.GetPower<BladeEchoPower>() is not null)
        {
            fires += 1;
        }
        return fires;
    }

    /// <summary>独立后置型轻/重效果:按结算次数重复执行 effect,并在每次执行后登记触发。</summary>
    public static async Task ApplyEffect(CardPlay cardPlay, PlayerChoiceContext choiceContext, HitKind kind, Func<Task> effect)
    {
        int fires = await EffectFires(cardPlay, kind);
        for (int i = 0; i < fires; i++)
        {
            await effect();
            await RegisterEffect(cardPlay, choiceContext, kind, 1);
        }
    }

    /// <summary>登记 fires 次实际触发:累加本回合计数并逐次通知监听 Power(监听方读计数为登记后值)。</summary>
    public static async Task RegisterEffect(CardPlay cardPlay, PlayerChoiceContext choiceContext, HitKind kind, int fires)
    {
        Player player = cardPlay.GetPlayer();
        TurnState state = StateFor(player);
        for (int i = 0; i < fires; i++)
        {
            if (kind == HitKind.Light)
            {
                state.Light += 1;
            }
            else
            {
                state.Heavy += 1;
            }
            IParityListener[] listeners = player.Creature.Powers.OfType<IParityListener>().ToArray();
            foreach (IParityListener listener in listeners)
            {
                await listener.OnParityTriggered(choiceContext, kind, cardPlay.Card);
            }
        }
    }

    /// <summary>本回合已触发的轻+重效果总次数(出其不意口径,K6:随回合重置)。</summary>
    public static int TriggersThisTurn(Player player)
    {
        TurnState state = StateFor(player);
        return state.Light + state.Heavy;
    }

    public static int LightTriggersThisTurn(Player player) => StateFor(player).Light;

    public static int HeavyTriggersThisTurn(Player player) => StateFor(player).Heavy;

    // ---- 内部状态(静态字典;边界见类注释) ----

    private const int NoRound = -1;

    private static readonly Dictionary<Player, TurnState> TurnStates = new();

    private static readonly Dictionary<Player, DualState> DualStates = new();

    private sealed class TurnState
    {
        public ICombatState? Combat;
        public int Round = NoRound;
        public int Light;
        public int Heavy;
    }

    private sealed class DualState
    {
        public CardPlay? Play;
        public int Round = NoRound;
        public bool LightQueried;
    }

    private static int CurrentRound(Player player) => player.Creature.CombatState?.RoundNumber ?? 0;

    private static TurnState StateFor(Player player)
    {
        if (!TurnStates.TryGetValue(player, out TurnState? state))
        {
            state = new TurnState();
            TurnStates[player] = state;
        }
        ICombatState? combat = player.Creature.CombatState;
        int round = CurrentRound(player);
        // 跨战斗清零(2026-10-07 审查):以 CombatState 实例变更判定新战斗——上一场若在第 1 轮
        // 结束且已有触发计数,下一场第 1 轮轮号不变,仅按轮号判定会把陈旧计数漏进新战斗,
        // 污染 K6 出其不意 TriggersThisTurn 与 K9 首次重击门限;战斗结束(CombatState 归空)
        // 同样触发清零,顺带释放对旧战斗对象的引用。
        if (!ReferenceEquals(state.Combat, combat) || state.Round != round)
        {
            state.Combat = combat;
            state.Round = round;
            state.Light = 0;
            state.Heavy = 0;
            if (DualStates.TryGetValue(player, out DualState? dual))
            {
                dual.Play = null;
                dual.LightQueried = false;
            }
        }
        return state;
    }

    private static DualState DualStateFor(Player player)
    {
        if (!DualStates.TryGetValue(player, out DualState? dual))
        {
            dual = new DualState();
            DualStates[player] = dual;
        }
        return dual;
    }
}
