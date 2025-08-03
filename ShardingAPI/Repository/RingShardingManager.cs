using System.Security.Cryptography;
using System.Text;
using System.Text.Unicode;
using Microsoft.Extensions.Options;
using ShardingAPI.Options;
using ShardingAPI.Repository.Interfaces;

namespace ShardingAPI.Repository;

public class RingShardingManager : IShardingManager
{
    private readonly SortedDictionary<uint, string> _ring = new();
    private readonly HashAlgorithm _hashAlgorithm = SHA1.Create();

    public RingShardingManager(IOptions<ShardsOptions> options)
    {
        foreach (var shard in options.Value.Shards)
        {
            AddShard(shard);
        }
    }

    public void AddShard(string shard)
    {
        uint shardHash = GetHash(shard);
        _ring.Add(shardHash, shard);
    }

    public void RemoveShard(string shard)
    {
        uint shardHash = GetHash(shard);
        _ring.Remove(shardHash);
    }

    public string GetShard(string shardKey)
    {
        if (_ring.Count == 0)
            throw new InvalidOperationException("No shards are available.");

        if (shardKey is null)
            throw new ArgumentNullException(nameof(shardKey));

        uint shardHash = GetHash(shardKey);

        foreach (uint ringNode in _ring.Keys)
        {
            if (ringNode > shardHash)
                return _ring[ringNode];
        }

        return _ring[_ring.Keys.Min()];
    }

    public ICollection<string> GetAllShards()
    {
        return _ring.Values.ToList(); 
    }

    private uint GetHash(string shardKey)
    {
        byte[] shardKeyBytes = Encoding.UTF8.GetBytes(shardKey);
        byte[] computedHash = _hashAlgorithm.ComputeHash(shardKeyBytes);
        return BitConverter.ToUInt32(computedHash, 0);
    }
}