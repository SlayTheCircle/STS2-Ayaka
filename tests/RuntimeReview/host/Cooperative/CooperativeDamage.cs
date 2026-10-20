using AyakaMod.Content.Cards;
using AyakaMod.Content.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using static AyakaRuntimeReview.Cooperative.CooperativeFixtures;

namespace AyakaRuntimeReview.Cooperative;

internal static class CooperativeDamage
{
    public static async Task Verify(CombatState combat, Player owner, Player[] allies, List<string> results)
    {
        var enemy = combat.HittableEnemies.First();
        foreach (var power in enemy.Powers.ToArray()) { await PowerCmd.Remove(power); }
        foreach (var ally in allies)
        { foreach (var power in ally.Creature.Powers.ToArray()) { await PowerCmd.Remove(power); } }
        await Play<FrostbladeWelcome>(combat, owner, enemy);
        int selfBlock = owner.Creature.Block;
        await Play<StrikeIronclad>(combat, owner, enemy);
        Require(owner.Creature.Block == selfBlock, "welcome excludes its own applier");
        int[] before = allies.Select(p => p.Creature.Block).ToArray();
        await CreatureCmd.GainBlock(enemy, 100m, ValueProp.Unpowered, null);
        await Play<StrikeIronclad>(combat, allies[0], enemy);
        Require(allies[0].Creature.Block == before[0], "fully blocked hit must preserve individual welcome allowance");
#if MOD_GAME_0107_1
        await CreatureCmd.LoseBlock(enemy, enemy.Block);
#else
        await CreatureCmd.LoseBlock(Context, enemy, enemy.Block, null);
#endif
        await Play<StrikeIronclad>(combat, allies[0], enemy);
        await Play<StrikeIronclad>(combat, allies[0], enemy);
        await Play<StrikeIronclad>(combat, allies[1], enemy);
        Require(allies.Select((p, i) => p.Creature.Block - before[i]).SequenceEqual(new[] { 8, 8 }), "welcome grants each other player block only once");
        foreach (var power in enemy.Powers.ToArray()) { await PowerCmd.Remove(power); }
        for (int i = 0; i < 5; i++) { await Add<FrostveilGate>(combat, owner); }
        await Play<SharedFeast>(combat, owner, allies[0].Creature);
        Require(allies[0].Creature.GetPower<SharedFeastPower>()?.Amount == 10, "base feast must exceed former eight-damage cap");
        var attack = await Add<TwinSpiralStab>(combat, allies[0]);
        int hp = enemy.CurrentHp;
        decimal damage = attack.DynamicVars.Damage.BaseValue;
        await CardCmd.AutoPlay(Context, attack, enemy, skipCardPileVisuals: true);
        Require(hp - enemy.CurrentHp == 2 * (damage + 10), "feast bonus must apply to both segments of next attack");
        Require(allies[0].Creature.GetPower<SharedFeastPower>() is null, "feast must consume after whole attack card");
        hp = enemy.CurrentHp;
        await Play<StrikeIronclad>(combat, allies[0], enemy);
        Require(hp - enemy.CurrentHp == 6, "following attack must not reuse feast bonus");
        await VerifySeparateCommands(combat, owner, allies[0]);
        await VerifyPetAttack(combat, owner, allies[1]);
        results.Add("welcome blocked hit, repeated hit and independent players; base feast uncapped +10, repeated hits and separate attack commands, one consumption and next attack reset; Osty Attack ownership");
    }

    private static async Task VerifySeparateCommands(CombatState combat, Player owner, Player ally)
    {
        var enemy = combat.HittableEnemies.First();
        foreach (var power in enemy.Powers.ToArray()) { await PowerCmd.Remove(power); }
        await PowerCmd.Apply<VulnerablePower>(Context, enemy, 1, owner.Creature, null);
        await PowerCmd.Apply<StrengthPower>(Context, ally.Creature, 1, owner.Creature, null);
        await Play<SharedFeast>(combat, owner, ally.Creature);
        int hp = enemy.CurrentHp;
        await Play<BinghuaStrike>(combat, ally, enemy);
        // Two separate AttackCommands: (7 + 1 + 10) * 1.5 + (3 + 1 + 10) * 1.5.
        Require(hp - enemy.CurrentHp == 48 && ally.Creature.GetPower<SharedFeastPower>() is null,
            "Feast must boost both independent commands in one attack card and consume once afterward");
    }

    private static async Task VerifyPetAttack(CombatState combat, Player owner, Player ally)
    {
        var enemy = combat.HittableEnemies.First();
        foreach (var power in enemy.Powers.ToArray()) { await PowerCmd.Remove(power); }
        var pet = combat.CreateCreature((Osty)ModelDb.Monster<Osty>().ToMutable(), CombatSide.Player, null);
        ally.PlayerCombatState!.AddPetInternal(pet);
        combat.AddCreature(pet);
        pet.SetMaxHpInternal(30); pet.SetCurrentHpInternal(30);
        await Play<FrostbladeWelcome>(combat, owner, enemy);
        // 原版发簪已因前面的攻击给予敏捷；此项独立核对卡牌基础／升级值。
        foreach (var power in owner.Creature.Powers.OfType<DexterityPower>().ToArray()) { await PowerCmd.Remove(power); }
        int blockBeforeFeast = ally.Creature.Block;
        await Play<SharedFeast>(combat, owner, ally.Creature, upgraded: true);
        Require(ally.Creature.Block == blockBeforeFeast + 15 && ally.Creature.GetPower<SharedFeastPower>()?.Amount == 15,
             $"upgraded feast: block={ally.Creature.Block - blockBeforeFeast}, bonus={ally.Creature.GetPower<SharedFeastPower>()?.Amount}");
        int hp = enemy.CurrentHp, block = ally.Creature.Block;
        await Play<Fetch>(combat, ally, enemy);
        Require(hp - enemy.CurrentHp == 18 && ally.Creature.Block == block + 8,
            "Osty Attack card must receive Feast and use its player's Welcome allowance");
        Require(ally.Creature.GetPower<SharedFeastPower>() is null, "pet attack consumes its player's whole-card Feast bonus");
        await Play<StrikeIronclad>(combat, ally, enemy);
        Require(ally.Creature.Block == block + 8, "pet and player attacks share the same player's Welcome allowance");
    }
}
