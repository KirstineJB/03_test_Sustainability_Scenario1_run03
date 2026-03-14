using _03_test_Sustainability_setup.Data;
using Microsoft.AspNetCore.Mvc;

namespace _03_test_Sustainability_setup.Controllers
{
    [ApiController]
    [Route("api/todos")]
    public class TodosController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var result = TodoMockData.Tasks
                .Join(TodoMockData.Details,
                    task => task.TodoDetailId,
                    detail => detail.Id,
                    (task, detail) => new
                    {
                        id = task.Id,
                        title = task.Title,
                        status = detail.Status
                    })
                .ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var task = TodoMockData.Tasks.FirstOrDefault(t => t.Id == id);
            if (task is null)
                return NotFound();

            var detail = TodoMockData.Details.FirstOrDefault(d => d.Id == task.TodoDetailId);
            if (detail is null)
                return NotFound();

            return Ok(new
            {
                id = task.Id,
                title = task.Title,
                status = detail.Status,
                description = detail.Description,
                deadline = detail.Deadline.ToString("yyyy-MM-dd"),
                priority = detail.Priority
            });
        }
    }
}
