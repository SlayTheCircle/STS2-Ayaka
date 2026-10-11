using Godot;

namespace AyakaMod.Content.Visuals;

/// <summary>Mirror 确认的浅紫粉主题；描边和地图墨色采用同色相的深色以保持可读性。</summary>
internal static class AyakaTheme
{
    public const string EnergyColorName = "ayaka";
    public const string BigEnergyIconPath = "res://STS2-Ayaka/images/energy/ayaka_energy_big.png";
    public const string TextEnergyIconPath = "res://STS2-Ayaka/images/energy/ayaka_energy_text.png";
    public const string FrameMaterialPath = "res://STS2-Ayaka/materials/cards/ayaka_frame.tres";

    public static Color Primary => new("F5D1FFFF");
    public static Color Outline => new("57345FFF");
    public static Color Ink => new("80558CFF");

    // 在资源包已加载后的实际消费点读取，避免模型发现时创建 Godot 材质。
    public static Material FrameMaterial => _frameMaterial ??= ResourceLoader.Load<ShaderMaterial>(FrameMaterialPath);

    private static Material? _frameMaterial;
}
