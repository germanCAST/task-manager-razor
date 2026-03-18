using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManagerFernando.Interfaces;
using TaskManagerFernando.Models;

namespace TaskManagerFernando.Pages.Tasks;

public class DeleteModel(ITaskRepository repository) : PageModel
{
    [BindProperty]
    public TaskModel TaskItem { get; set; } = new TaskModel { Title = string.Empty, Description = string.Empty };

    public IActionResult OnGet(int id)
    {
        var task = repository.GetById(id);
        if (task == null) return NotFound();

        TaskItem = task;
        return Page();
    }

    public IActionResult OnPost()
    {
        repository.Delete(TaskItem.Id);
        return RedirectToPage("Index");
    }
}