using Mastery.Topic;

namespace Mastery.Subject;

public class SubjectT
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<TopicT> topics = new List<TopicT>();
}