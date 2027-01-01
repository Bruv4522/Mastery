using Mastery.Subject;

namespace Mastery.Topic;

public class TopicT
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SkillLevelOutOfHundred { get; set; }
    public List<string> ProficientIn { get; set; } = [];
    public List<string> StrugglesIn { get; set; } = [];
    public int SubjectId { get; set; }
    public SubjectT subject { get; set; }
}
