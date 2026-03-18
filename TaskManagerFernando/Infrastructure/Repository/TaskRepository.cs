using TaskManagerFernando.Interfaces;
using TaskManagerFernando.Models;

namespace TaskManagerFernando.Infrastructure.Repositories;

public  class TaskRepository : ITaskRepository
{
 private static List<TaskModel> _tasks = new List<TaskModel>
    {
        new TaskModel { Id = 1, Title = "Buy groceries", Description = "Milk, eggs, bread", IsCompleted = false },
        new TaskModel { Id = 2, Title = "Read a book", Description = "Finish Clean Code", IsCompleted = true }
    };

    private static int _nextId = 3;

    public List<TaskModel> GetAll() => _tasks;

    public TaskModel? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

    public void Add(TaskModel task)
    {
        task.Id = _nextId++;
        task.CreatedAt = DateTime.Now;
        _tasks.Add(task);
    }

    public void Update(TaskModel updated)
    {
        var existing = GetById(updated.Id);
        if (existing != null)
        {
            existing.Title = updated.Title;
            existing.Description = updated.Description;
            existing.IsCompleted = updated.IsCompleted;
        }
    }

    public void Delete(int id)
    {
        var task = GetById(id);
        if (task != null) _tasks.Remove(task);
    }   
}