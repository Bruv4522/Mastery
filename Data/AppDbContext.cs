using Microsoft.EntityFrameworkCore;
using Mastery.Topic;
using Mastery.Subject;

namespace Mastery.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TopicT> Topics => Set<TopicT>();
    public DbSet<SubjectT> Subjects => Set<SubjectT>();
}
