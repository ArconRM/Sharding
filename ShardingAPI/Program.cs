using ShardingAPI.Options;
using ShardingAPI.Repository;
using ShardingAPI.Repository.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

builder.Services.AddSingleton<IShardingManager, RingShardingManager>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.Configure<ShardsOptions>(builder.Configuration.GetSection(nameof(ShardsOptions)));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();