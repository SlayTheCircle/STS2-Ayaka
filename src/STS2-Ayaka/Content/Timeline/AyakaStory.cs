using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Timeline.Scaffolding;

namespace AyakaMod.Content.Timeline;

/// <summary>
/// 神里绫华的世界线故事(设计:世界线剧情四章——高塔的传说/荒疫的传播/无尽的秘宝/尽头的疑问)。
/// 必须继承 ModStoryTemplate(直接继承 StoryModel 会导致时间线整列不渲染,Dehya 事故先例)。
/// Id=Slugify(StoryKey)="AYAKA",loc 键 epochs.STORY_AYAKA;章节顺序=注册顺序(1→4 稳定)。
/// </summary>
[RegisterStory]
public sealed class AyakaStory : ModStoryTemplate
{
    protected override string StoryKey => "Ayaka";
}
