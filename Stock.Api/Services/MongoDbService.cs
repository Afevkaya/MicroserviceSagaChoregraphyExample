using MongoDB.Driver;

namespace Stock.Api.Services;

public class MongoDbService
{
    private IMongoDatabase _database;
    public MongoDbService(IConfiguration configuration)
    {
        var client = new MongoClient(configuration.GetConnectionString("MongoDbConnection"));
        _database = client.GetDatabase("StockDbSagaChoregraphy");
    }
    
    public IMongoCollection<T> GetCollection<T>() => _database.GetCollection<T>(typeof(T).Name.ToLowerInvariant());
}