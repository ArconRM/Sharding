namespace ShardingAPI.Entities;

public class User : IEntity
{
    public Guid Uuid { get; set; }

    public string FullName { get; set; }

    public string Email { get; set; }
}