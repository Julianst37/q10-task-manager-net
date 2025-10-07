using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.Models
{
    /// <summary>
    /// Modelo que representa una tarea en el sistema
    /// </summary>
    public class TaskModel
    {
        /// <summary>
        /// Identificador único de la tarea
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Título de la tarea
        /// </summary>
        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100, ErrorMessage = "El título no puede exceder los 100 caracteres")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Descripción detallada de la tarea
        /// </summary>
        [StringLength(500, ErrorMessage = "La descripción no puede exceder los 500 caracteres")]
        public string? Description { get; set; }

        /// <summary>
        /// Estado actual de la tarea (Pending, In Progress, Completed)
        /// </summary>
        [Required(ErrorMessage = "El estado es obligatorio")]
        public string Status { get; set; } = "Pending";

        /// <summary>
        /// Fecha de vencimiento de la tarea
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Fecha de creación de la tarea
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Modelo para crear una nueva tarea
    /// </summary>
    public class CreateTaskModel
    {
        /// <summary>
        /// Título de la tarea
        /// </summary>
        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100, ErrorMessage = "El título no puede exceder los 100 caracteres")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Descripción detallada de la tarea
        /// </summary>
        [StringLength(500, ErrorMessage = "La descripción no puede exceder los 500 caracteres")]
        public string? Description { get; set; }

        /// <summary>
        /// Fecha de vencimiento de la tarea
        /// </summary>
        public DateTime? DueDate { get; set; }
    }
}