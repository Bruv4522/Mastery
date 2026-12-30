using Microsoft.EntityFrameworkCore;
using Mastery.Topic;

namespace Mastery.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TopicT> Topics => Set<TopicT>();
}

