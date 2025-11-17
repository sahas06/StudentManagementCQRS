using MediatR;
using StudentManagementCQRS.Data;
using StudentManagementCQRS.Models;

namespace StudentManagementCQRS.Application.Commands.CreateStudent
{
    public class CreateStudentHandler : IRequestHandler<CreateStudentCommand, int>
    {
        private readonly AppDbContext _db;
        public CreateStudentHandler(AppDbContext db) => _db = db;

        public async Task<int> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = new Student
            {
                Name = request.Name,
                Age = request.Age,
                Department = request.Department,
                Email = request.Email
            };

            _db.Students.Add(student);
            await _db.SaveChangesAsync(cancellationToken);
            return student.Id;
        }
    }
}
