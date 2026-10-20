using AyakaMod.Content.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Runs;

namespace AyakaRuntimeReview.Cooperative;

/// <summary>离线三玩家对象夹具，验证真实命令与钩子，不提供网络同步证据。</summary>
internal static class CooperativeFixtures
{
    internal static readonly PlayerChoiceContext Context = new BlockingPlayerChoiceContext();

    public static async Task<Dictionary<string, object?>> Run(CombatState combat)
    {
        var owner = combat.Players.First();
        var run = (RunState)combat.RunState;
        foreach (ulong id in new ulong[] { 9001, 9002 })
        {
            var ally = Player.CreateForNewRun<Ironclad>(owner.UnlockState, id);
            run.AddPlayerDebug(ally, -1);
            ally.ResetCombatState();
            combat.AddPlayer(ally);
            ally.PlayerCombatState!.Energy = 20;
        }
        var allies = combat.Players.Skip(1).ToArray();
        var results = new List<string>();
        await TargetedSupport.Verify(combat, owner, allies[0], results);
        await CooperativeDamage.Verify(combat, owner, allies, results);
        return new() { ["type"] = "ayaka_cooperative", ["passed"] = results,
            ["scope"] = "offline three-player objects, actual AutoPlay and command hooks; no Host/Client synchronization" };
    }

    internal static async Task<CardModel> Add<T>(CombatState combat, Player player, PileType pile = PileType.Hand, bool upgraded = false) where T : CardModel
    {
        var card = combat.CreateCard(ModelDb.Card<T>(), player);
        if (upgraded) { card.UpgradeInternal(); }
        await CardPileCmd.Add(card, pile);
        return card;
    }

    internal static async Task Play<T>(CombatState combat, Player player, Creature? target = null, bool upgraded = false) where T : CardModel
        => await CardCmd.AutoPlay(Context, await Add<T>(combat, player, upgraded: upgraded), target, skipCardPileVisuals: true);

    internal static void Require(bool condition, string behavior)
    {
        if (!condition) { throw new InvalidOperationException(behavior); }
    }
}
