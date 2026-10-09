using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Hooks;

namespace AyakaMod.Content.Mechanics.Parity;

/// <summary>伤害钩子两版本都携带预览模式；旧版无CardPlay时据此区分预览与真实实算。</summary>
[HarmonyPatch(typeof(Hook), nameof(Hook.ModifyDamage))]
internal static class ParityDamageQueryPatch
{
    [ThreadStatic] private static CardPreviewMode? _mode;
    public static bool IsPreview => _mode != CardPreviewMode.None;

    private static void Prefix(CardPreviewMode previewMode, out CardPreviewMode? __state)
    {
        __state = _mode;
        _mode = previewMode;
    }

    private static void Finalizer(CardPreviewMode? __state) => _mode = __state;
}
