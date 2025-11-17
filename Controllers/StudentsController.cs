using MediatR;
using Microsoft.AspNetCore.Mvc;
using StudentManagementCQRS.Application.Commands.CreateStudent;
using StudentManagementCQRS.Application.Commands.DeleteStudent;
using StudentManagementCQRS.Application.Commands.UpdateStudent;
using StudentManagementCQRS.Application.Queries.GetAllStudents;
using StudentManagementCQRS.Application.Queries.GetStudentById;
using StudentManagementCQRS.Models;

namespace StudentManagementCQRS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public StudentsController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Create(CreateStudentCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, new { StudentId = id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateStudentCommand command)
        {
            if (id != command.Id) return BadRequest("Id mismatch");
            var ok = await _mediator.Send(command);
            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _mediator.Send(new DeleteStudentCommand(id));
            return ok ? NoContent() : NotFound();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _mediator.Send(new GetAllStudentsQuery());
            return Ok(students);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _mediator.Send(new GetStudentByIdQuery(id));
            return student is null ? NotFound() : Ok(student);
        }
    }
}
