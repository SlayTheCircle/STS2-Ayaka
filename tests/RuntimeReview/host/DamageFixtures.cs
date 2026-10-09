using System.Text.Json;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace AyakaRuntimeReview;

// Executes the real attack pipeline with an existing card source. It does not play/pay/replay
// that card, and must not be reported as a natural multi-target Strike CardPlay scenario.
internal static class DamageFixtures
{
    public static async Task<Dictionary<string, object?>> Attack(JsonElement args, CombatState combat, Player player)
    {
        var card = PileType.Hand.GetPile(player).Cards.Single(c => c.Id.Entry == args.GetProperty("entry").GetString());
        var attack = DamageCmd.Attack(card.DynamicVars.Damage.BaseValue);
#if MOD_GAME_0107_1
        attack.FromCard(card);
#else
        attack.FromCard(card, null);
#endif
        attack.WithHitCount(args.GetProperty("hits").GetInt32()).WithNoAttackerAnim();
        switch (args.GetProperty("targets").GetString())
        {
            case "all": attack.TargetingAllOpponents(combat); break;
            case "random": attack.TargetingRandomOpponents(combat); break;
            default: throw new ArgumentException("Attack fixture requires all or random targets");
        }
        await attack.Execute(new BlockingPlayerChoiceContext());
        return new()
        {
            ["type"] = "ayaka_probe",
            ["source"] = attack.ModelSource!.Id.Entry,
            ["has_card_play"] = false,
            ["hits"] = attack.Results.Select(group => group.Select(result => new
            {
                target = combat.Enemies.ToList().IndexOf(result.Receiver),
                damage = result.UnblockedDamage,
            }).ToArray()).ToArray(),
        };
    }
}
