using System;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using AyakaMod.Content.Mechanics.Parity;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Mechanics;

/// <summary>兼容内容入口；历史、纯查询、单次打出与触发计数分别由Parity子模块拥有。</summary>
public static class AyakaParity
{
    public enum HitKind { Light, Heavy }

    public interface IParityListener
    {
        Task OnParityTriggered(PlayerChoiceContext choiceContext, HitKind kind, CardModel card);
    }

    public const int OilTriggerTimes = 3;
    public static Player PlayerOf(CardPlay play) => ParityPlayDispatch.PlayerOf(play);
    public static HitKind KindOf(CardPlay play) => ParityHistory.Of(play);
    public static bool IsLightHit(CardPlay play) => KindOf(play) == HitKind.Light;
    public static bool IsHeavyHit(CardPlay play) => KindOf(play) == HitKind.Heavy;
    public static HitKind NextHitKind(Player player) => ParityHistory.Next(player);
    public static HitKind PreviewKind(CardModel card) => NextHitKind(card.Owner);
    public static bool IsSuppressed(Player player) => player.Creature.GetPower<HeronDanceVeilPower>() is not null;
    public static int PreviewFires(CardModel card, HitKind kind) => ParityPreview.For(card).Fires(kind);
    public static Task<int> EffectFires(CardPlay play, HitKind kind) => ParityPlayDispatch.Fires(play, kind);
    public static Task RegisterEffect(CardPlay play, PlayerChoiceContext context, HitKind kind, int fires)
        => ParityCounters.Register(play, context, kind, fires);

    public static async Task ApplyEffect(CardPlay play, PlayerChoiceContext context, HitKind kind, Func<Task> effect)
    {
        int fires = await EffectFires(play, kind);
        for (int i = 0; i < fires; i++)
        {
            await effect();
            await RegisterEffect(play, context, kind, 1);
        }
    }

    public static int LightTriggersThisTurn(Player player) => ParityCounters.Read(player, HitKind.Light);
    public static int HeavyTriggersThisTurn(Player player) => ParityCounters.Read(player, HitKind.Heavy);
    public static int TriggersThisTurn(Player player) => LightTriggersThisTurn(player) + HeavyTriggersThisTurn(player);
}
