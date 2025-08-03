using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using ShardingAPI.Entities;
using ShardingAPI.Repository.Interfaces;

namespace ShardingAPI.Repository;

public class UserRepository : IUserRepository
{
    private readonly IShardingManager _shardingManager;

    public UserRepository(IShardingManager shardingManager)
    {
        _shardingManager = shardingManager;
    }

    public async Task<User?> GetAsync(Guid id, CancellationToken token)
    {
        string shard = _shardingManager.GetShard(id.ToString());
        await using ShardingDbContext context = new ShardingDbContext(shard);
        return await context.Users.FirstOrDefaultAsync(u => u.Uuid == id);
    }

    public async Task<IEnumerable<User>> GetAsync(IEnumerable<Guid> ids, CancellationToken token)
    {
        Dictionary<string, List<Guid>> shards = new();
        foreach (var id in ids)
        {
            string shard = _shardingManager.GetShard(id.ToString());
            if (shards.TryGetValue(shard, out var userIds))
            {
                userIds.Add(id);
            }
            else
            {
                shards.Add(shard, new List<Guid> { id });
            }
        }

        IEnumerable<User> result = [];
        foreach (var shard in shards.Keys)
        {
            await using ShardingDbContext context = new ShardingDbContext(shard);
            List<User> users = await context.Users.AsNoTracking().Where(e => ids.Contains(e.Uuid)).ToListAsync(token);
            result = result.Concat(users);
        }
        return result;
    }

    public async Task<IEnumerable<User>> GetAllAsync(CancellationToken token)
    {
        ICollection<string> shards = _shardingManager.GetAllShards();
        IEnumerable<User> result = [];
        foreach (var shard in shards)
        {
            await using ShardingDbContext context = new ShardingDbContext(shard);
            List<User> users = await context.Users.AsNoTracking().ToListAsync(token);
            Console.WriteLine(users.Count);
            result = result.Concat(users);
        }
        return result;
    }

    public async Task DeleteAsync(Guid id, CancellationToken token)
    {
        string shard = _shardingManager.GetShard(id.ToString());
        await using ShardingDbContext context = new ShardingDbContext(shard);
        User user = new()
        {
            Uuid = id
        };
        context.Users.Remove(user);
        await context.SaveChangesAsync(token);
    }

    public async Task<User> CreateAsync(User entity, CancellationToken token)
    {
        var newUuid = Guid.NewGuid();
        entity.Uuid = newUuid;
        
        string shard = _shardingManager.GetShard(entity.Uuid.ToString());
        await using ShardingDbContext context = new ShardingDbContext(shard);
        EntityEntry<User> addedUser = await context.Users.AddAsync(entity, token);
        await context.SaveChangesAsync(token);
        return addedUser.Entity;
    }

    public async Task<User> UpdateAsync(User entity, CancellationToken token)
    {
        string shard = _shardingManager.GetShard(entity.Uuid.ToString());
        await using ShardingDbContext context = new ShardingDbContext(shard);
        EntityEntry<User> updatedUser = context.Update(entity);
        await context.SaveChangesAsync(token);
        return updatedUser.Entity;
    }
}