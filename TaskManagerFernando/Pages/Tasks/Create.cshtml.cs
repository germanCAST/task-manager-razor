using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManagerFernando.Interfaces;
using TaskManagerFernando.Models;

namespace TaskManagerFernando.Pages.Tasks;

public class CreateModel(ITaskRepository repository) : PageModel
{
    [BindProperty]
    public TaskModel Task { get; set; } = new TaskModel { Title = string.Empty, Description = string.Empty };

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();

        repository.Add(Task);
        return RedirectToPage("Index");
    }
}