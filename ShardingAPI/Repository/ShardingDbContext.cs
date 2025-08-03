using Microsoft.EntityFrameworkCore;
using ShardingAPI.Entities;

namespace ShardingAPI.Repository;

public class ShardingDbContext: DbContext
{
    private readonly string _connectionString;
    
    public DbSet<User> Users { get; set; }

    public ShardingDbContext(string connectionString)
    {
        _connectionString = connectionString;
        Database.EnsureCreated();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(_connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasKey(u => u.Uuid);
        modelBuilder.Entity<User>().Property(u => u.Uuid).ValueGeneratedOnAdd();
        
        base.OnModelCreating(modelBuilder);
    }
}