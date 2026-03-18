using System;
using TaskManagerFernando.Models;

namespace TaskManagerFernando.Interfaces;

public interface ITaskRepository
{
    List<TaskModel> GetAll();
    TaskModel? GetById(int id);
    void Add(TaskModel task);
    void Update(TaskModel updated);
    void Delete(int id);

}
