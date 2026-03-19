using MongoDB.Driver;
using MoviesManager.Models;

namespace MoviesManager.Services
{
    public class MongoDBService
    {
        private readonly IMongoDatabase _database;

        public MongoDBService(IConfiguration config)
        {
            var settings = config.GetSection("MongoDBSettings");
            var client = new MongoClient(settings["ConnectionString"]);
            _database = client.GetDatabase(settings["DatabaseName"]);
        }

        public IMongoCollection<Movie> Movies =>
            _database.GetCollection<Movie>("Movies");

        public IMongoCollection<User> Users =>
            _database.GetCollection<User>("Users");
    }
}