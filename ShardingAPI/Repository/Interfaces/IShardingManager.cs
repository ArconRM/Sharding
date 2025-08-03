namespace ShardingAPI.Repository.Interfaces;

public interface IShardingManager
{
    void AddShard(string shard);
    
    void RemoveShard(string shard);
    
    string GetShard(string shardKey);
    
    ICollection<string> GetAllShards();
}