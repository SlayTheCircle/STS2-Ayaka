using System.Text.Json;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace AyakaRuntimeReview;

internal static class RuntimeFixtures
{
    public static async Task<Dictionary<string, object?>> Handle(JsonElement args)
    {
        string op = args.GetProperty("op").GetString()!;
        if (op == "hover_tips") { return HoverTips.HoverTipFixtures.Capture(); }
        if (op is "forecast" or "prediction_snapshot" or "foreseer_options" or "prediction_capabilities")
        {
            return Prediction.PredictionFixtures.Handle(op, args);
        }
        if (op is "event_setup" or "event_snapshot") { return await EventFixtures.Handle(op, args); }
        var combat = CombatManager.Instance.DebugOnlyGetState() ?? throw new InvalidOperationException("No combat fixture");
        if (op == "balance_state") { return Balance.BalanceFixtures.Capture(combat); }
        if (op == "cooperative_suite") { return await Cooperative.CooperativeFixtures.Run(combat); }
        var player = combat.Players.First();
        if (op == "attack") { return await DamageFixtures.Attack(args, combat, player); }
        var context = new BlockingPlayerChoiceContext();
        switch (op)
        {
            case "reset":
                foreach (CardModel card in player.PlayerCombatState!.AllCards.ToArray())
                {
                    if (card.Pile is { IsCombatPile: true }) { await CardPileCmd.RemoveFromCombat(card); }
                }
                foreach (PowerModel power in player.Creature.Powers.ToArray()) { await PowerCmd.Remove(power); }
#if MOD_GAME_0107_1
                await CreatureCmd.LoseBlock(player.Creature, player.Creature.Block);
#else
                await CreatureCmd.LoseBlock(context, player.Creature, player.Creature.Block, null);
#endif
                player.Creature.SetCurrentHpInternal(player.Creature.MaxHp);
                player.PlayerCombatState.Energy = 20;
                foreach (var enemy in combat.HittableEnemies)
                {
                    enemy.SetMaxHpInternal(3000);
                    enemy.SetCurrentHpInternal(3000);
                }
                break;
            case "spawn":
                var canonical = ModelDb.AllCards.Single(c => c.Id.Entry == args.GetProperty("entry").GetString());
                int count = args.TryGetProperty("count", out var countArg) ? countArg.GetInt32() : 1;
                for (int i = 0; i < count; i++)
                {
                    var card = combat.CreateCard(canonical, player);
                    if (args.TryGetProperty("upgrade", out var upgraded) && upgraded.GetBoolean()) { card.UpgradeInternal(); }
                    await CardPileCmd.AddGeneratedCardToCombat(card,
                        Enum.Parse<PileType>(args.GetProperty("pile").GetString()!), player);
                }
                break;
            case "deck":
                var deckModel = ModelDb.AllCards.Single(c => c.Id.Entry == args.GetProperty("entry").GetString());
                var deckCard = player.RunState.CreateCard(deckModel, player);
                if (args.TryGetProperty("upgrade", out var deckUpgrade) && deckUpgrade.GetBoolean())
                {
                    CardCmd.Upgrade(deckCard);
                }
                await CardPileCmd.Add(deckCard, PileType.Deck);
                break;
            case "power":
                Type powerType = ModelDb.AllAbstractModelSubtypes.Single(t => t.Name == args.GetProperty("name").GetString());
                await PowerCmd.Apply(context, ModelDb.DebugPower(powerType).ToMutable(), player.Creature,
                    args.GetProperty("amount").GetInt32(), player.Creature, null);
                break;
            case "exhaust":
                await CardCmd.Exhaust(context, PileType.Hand.GetPile(player).Cards[args.GetProperty("index").GetInt32()]);
                break;
            case "energy":
                player.PlayerCombatState!.Energy = args.GetProperty("amount").GetInt32();
                break;
            case "snapshot": break;
            default: throw new ArgumentException("Unknown test operation " + op);
        }
        return RuntimeSnapshot.Capture();
    }
}
