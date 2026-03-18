using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using TaskManagerFernando.Interfaces;

namespace TaskManagerFernando.Pages.Tasks;

public class ExportModel(ITaskRepository repository) : PageModel
{
    public IActionResult OnGet()
    {
        var tasks = repository.GetAll();
        var csv = new StringBuilder();

        csv.AppendLine("Id,Title,Description,IsCompleted,CreatedAt");

        foreach (var task in tasks)
        {
            csv.AppendLine($"{task.Id},{task.Title},{task.Description},{task.IsCompleted},{task.CreatedAt:yyyy-MM-dd}");
        }

        byte[] bytes = Encoding.UTF8.GetBytes(csv.ToString());
        return File(bytes, "text/csv", "tasks.csv");
    }
}