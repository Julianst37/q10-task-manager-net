using Microsoft.AspNetCore.Mvc;
using Q10.TaskManager.Infrastructure.Interfaces;
using System.Text.Json;
using TaskManager.Api.Models;
using TaskManager.Api.Models;

namespace TaskManager.Api.Controllers
{
    /// <summary>
    /// Controlador para la gestión de tareas
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly ICacheRepository _cacheRepository;
        private const string TASKS_CACHE_KEY = "tasks_list";

        public TaskController(ICacheRepository cacheRepository)
        {
            _cacheRepository = cacheRepository;
        }
        /// <summary>
        /// Obtiene una lista de todas las tareas
        /// </summary>
        /// <param name="page">Número de página (opcional, valor predeterminado = 1)</param>
        /// <param name="pageSize">Tamaño de la página (opcional, valor predeterminado = 10)</param>
        /// <returns>Lista de tareas paginada</returns>
        /// <response code="200">Retorna la lista de tareas</response>
        /// <response code="400">Si los parámetros de paginación son inválidos</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetTasks([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (page < 1 || pageSize < 1)
            {
                return BadRequest("Los parámetros de paginación deben ser mayores a 0");
            }

            // Intentar obtener las tareas del caché
            var tasks = GetTasksFromCache();
            
            // Si no hay tareas en caché, crear datos de ejemplo
            if (tasks == null || !tasks.Any())
            {
                tasks = new TaskModel[]
                {
                    new TaskModel { Id = 1, Title = "Implementar Swagger", Status = "Completed", DueDate = DateTime.Now.AddDays(1) },
                    new TaskModel { Id = 2, Title = "Crear API de ejemplo", Status = "In Progress", DueDate = DateTime.Now.AddDays(2) },
                    new TaskModel { Id = 3, Title = "Escribir documentación", Status = "Pending", DueDate = DateTime.Now.AddDays(3) }
                };
                
                // Guardar en caché
                SaveTasksToCache(tasks);
            }

            return Ok(new
            {
                Page = page,
                PageSize = pageSize,
                TotalItems = tasks.Length,
                Data = tasks
            });
        }

        /// <summary>
        /// Obtiene una tarea por su ID
        /// </summary>
        /// <param name="id">ID de la tarea</param>
        /// <returns>Detalles de la tarea</returns>
        /// <response code="200">Retorna la tarea solicitada</response>
        /// <response code="404">Si la tarea no existe</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetTaskById(int id)
        {
            var tasks = GetTasksFromCache();
            var task = tasks?.FirstOrDefault(t => t.Id == id);

            if (task == null)
            {
                return NotFound($"No se encontró la tarea con ID {id}");
            }

            return Ok(task);
        }

        private TaskModel[] GetTasksFromCache()
        {
            var tasksJson = _cacheRepository.Get(TASKS_CACHE_KEY);
            if (string.IsNullOrEmpty(tasksJson))
                return null;

            return JsonSerializer.Deserialize<TaskModel[]>(tasksJson);
        }

        private void SaveTasksToCache(TaskModel[] tasks)
        {
            var tasksJson = JsonSerializer.Serialize(tasks);
            _cacheRepository.Set(TASKS_CACHE_KEY, tasksJson);
        }

        /// <summary>
        /// Crea una nueva tarea
        /// </summary>
        /// <param name="model">Datos de la nueva tarea</param>
        /// <returns>La tarea creada</returns>
        /// <response code="201">La tarea fue creada exitosamente</response>
        /// <response code="400">Si los datos de la tarea son inválidos</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult CreateTask([FromBody] CreateTaskModel model)
        {
            var tasks = GetTasksFromCache() ?? Array.Empty<TaskModel>();
            var tasksList = tasks.ToList();

            var newTask = new TaskModel
            {
                Id = tasksList.Any() ? tasksList.Max(t => t.Id) + 1 : 1,
                Title = model.Title,
                Description = model.Description,
                Status = "Pending",
                DueDate = model.DueDate,
                CreatedAt = DateTime.Now
            };

            tasksList.Add(newTask);
            SaveTasksToCache(tasksList.ToArray());

            return CreatedAtAction(nameof(GetTaskById), new { id = newTask.Id }, newTask);
        }
    }
}