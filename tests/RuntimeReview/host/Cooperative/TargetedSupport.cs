using AyakaMod.Content.Cards;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.TestSupport;
using static AyakaRuntimeReview.Cooperative.CooperativeFixtures;

namespace AyakaRuntimeReview.Cooperative;

internal static class TargetedSupport
{
    public static async Task Verify(CombatState combat, Player owner, Player ally, List<string> results)
    {
        var invitation = await Add<HeronInvitation>(combat, owner);
        Require(!invitation.IsValidTarget(owner.Creature) && invitation.IsValidTarget(ally.Creature)
            && !invitation.IsValidTarget(combat.Enemies[0]), "support targets must exclude self and enemy");
        for (int i = 0; i < 16; i++) { await Add<StrikeIronclad>(combat, ally, PileType.Draw); }
        if (AyakaParity.NextHitKind(owner) != AyakaParity.HitKind.Light) { await Play<Slimed>(combat, owner); }
        await CardCmd.AutoPlay(Context, invitation, ally.Creature, skipCardPileVisuals: true);
        Require(PileType.Hand.GetPile(ally).Cards.Count == 2 && ally.Creature.Block == 5, "light invitation draws two and grants ally block");
        await Play<HeronInvitation>(combat, owner, ally.Creature, upgraded: true);
        Require(ally.Creature.GetPower<VigorPower>()?.Amount == 4, "heavy upgraded invitation grants four Vigor to ally");
        await PowerCmd.Remove(ally.Creature.GetPower<VigorPower>()!);
        if (AyakaParity.NextHitKind(owner) != AyakaParity.HitKind.Heavy) { await Play<Slimed>(combat, owner); }
        await Play<CommissionCourtesy>(combat, owner, ally.Creature, upgraded: true);
        Require(ally.Creature.GetPower<DrawCardsNextTurnPower>()?.Amount == 2, "courtesy schedules two cards next turn");
        Require(!PileType.Exhaust.GetPile(owner).Cards.Any(c => c is CommissionCourtesy), "courtesy upgrade removes Exhaust");
        await CourtesyLight(combat, owner, ally);
        combat.RoundNumber++; // 逻辑回合夹具；不声称执行完整回合或网络推进。
        await Play<SpringBreeze>(combat, owner);
        if (AyakaParity.NextHitKind(owner) != AyakaParity.HitKind.Light) { await Play<Slimed>(combat, owner); }
        int[] blocks = combat.Players.Select(p => p.Creature.Block).ToArray();
        int hand = PileType.Hand.GetPile(ally).Cards.Count;
        await Play<HeronInvitation>(combat, owner, ally.Creature);
        Require(combat.Players.Select((p, i) => p.Creature.Block - blocks[i]).SequenceEqual(new[] { 4, 9, 4 }), "first light grants all players four block");
        await Play<HeronInvitation>(combat, owner, ally.Creature);
        Require(PileType.Hand.GetPile(ally).Cards.Count == hand + 5, "first heavy grants one extra draw to ally");
        await PowerCmd.Remove(owner.Creature.GetPower<SpringBreezePower>()!);
        results.Add("other-player targeting; invitation light/heavy/upgraded; courtesy successful/zero Status selection, delayed draw and upgraded Exhaust; breeze first light/heavy on all players");
    }

    private static async Task CourtesyLight(CombatState combat, Player owner, Player ally)
    {
        foreach (bool select in new[] { true, false })
        {
            if (AyakaParity.NextHitKind(owner) != AyakaParity.HitKind.Light) { await Play<Slimed>(combat, owner); }
            var status = await Add<Wound>(combat, owner);
            var courtesy = await Add<CommissionCourtesy>(combat, owner);
            int energy = ally.PlayerCombatState!.Energy;
            var selector = new TestCardSelector();
            selector.PrepareToSelect(select ? new[] { status } : Array.Empty<CardModel>());
#if MOD_GAME_0107_1
            using (CardSelectCmd.PushSelector(selector))
#else
            using (RunManager.Instance.CardSelectorStack.PushSelector(owner, selector))
#endif
            { await CardCmd.AutoPlay(Context, courtesy, ally.Creature, skipCardPileVisuals: true); }
            Require(ally.PlayerCombatState.Energy == energy + (select ? 1 : 0), "courtesy energy requires an actually exhausted Status");
            Require((status.Pile?.Type == PileType.Exhaust) == select && courtesy.Pile?.Type == PileType.Exhaust,
                "base courtesy exhausts itself; zero selection preserves the Status");
        }
    }
}
