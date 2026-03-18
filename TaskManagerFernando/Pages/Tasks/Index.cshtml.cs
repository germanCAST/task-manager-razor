using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManagerFernando.Interfaces;
using TaskManagerFernando.Models;

namespace TaskManagerFernando.Pages.Tasks
{
    public class IndexModel(ITaskRepository _repository) : PageModel
    {
        public List<TaskModel> Tasks { get; set; } = [];

        public void OnGet()
        {
            Tasks = _repository.GetAll();
        }
    }
}
