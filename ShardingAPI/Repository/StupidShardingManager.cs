using Microsoft.Extensions.Options;
using ShardingAPI.Options;
using ShardingAPI.Repository.Interfaces;

namespace ShardingAPI.Repository;

public class StupidShardingManager : IShardingManager
{
    private readonly Dictionary<int, string> _shards;

    public StupidShardingManager(IOptions<ShardsOptions> options)
    {
        _shards = new Dictionary<int, string>();
        int i = 0;
        foreach (var shard in options.Value.Shards)
        {
            _shards.Add(i, shard);
            i++;
        }
    }

    public void AddShard(string shard)
    {
        throw new NotImplementedException();
    }

    public void RemoveShard(string shard)
    {
        throw new NotImplementedException();
    }

    public string GetShard(string shardKey)
    {
        int key = GetShardId(shardKey);
        return _shards[key];
    }

    public ICollection<string> GetAllShards()
    {
        return _shards.Values;
    }

    private int GetShardId(object shardKey)
    {
        return Math.Abs(shardKey.GetHashCode()) %  _shards.Count;
    }
}