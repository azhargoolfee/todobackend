using Backend.Models;
using MongoDB.Driver;
using MongoDB.Bson;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Services
{
    public class TodoService
    {
        private readonly IMongoCollection<Todo> _todos;

        public TodoService(IConfiguration config)
        {
            var connectionString = config["MongoDb:ConnectionString"];
            var dbName = config["MongoDb:Database"];
            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(dbName);
            _todos = database.GetCollection<Todo>("Todos");
        }

        public async Task<List<Todo>> GetAsync() => await _todos.Find(_ => true).ToListAsync();
        public async Task<Todo> GetAsync(string id) => await _todos.Find(t => t.Id == id).FirstOrDefaultAsync();
        public async Task CreateAsync(Todo todo)
        {
            todo.Id = null; // Let MongoDB auto-generate the _id field
            await _todos.InsertOneAsync(todo);
        }
        public async Task UpdateAsync(string id, Todo todo) => await _todos.ReplaceOneAsync(t => t.Id == id, todo);
        public async Task DeleteAsync(string id) => await _todos.DeleteOneAsync(t => t.Id == id);
    }
}
