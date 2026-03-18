using System;
using System.ComponentModel.DataAnnotations;

namespace TaskManagerFernando.Models;

public class TaskModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El campo para el titulo es requerido")]
    public required string Title { get; set; }

    [Required(ErrorMessage = "El campo para la descripcion es requerido")]
    public required string Description { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

}
