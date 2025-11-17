using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentManagementCQRS.Data;

namespace StudentManagementCQRS.Application.Commands.UpdateStudent
{
	public class UpdateStudentHandler : IRequestHandler<UpdateStudentCommand, bool>
	{
		private readonly AppDbContext _db;
		public UpdateStudentHandler(AppDbContext db) => _db = db;

		public async Task<bool> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
		{
			var student = await _db.Students.FindAsync(new object?[] { request.Id }, cancellationToken);
			if (student is null) return false;

			student.Name = request.Name;
			student.Age = request.Age;
			student.Department = request.Department;
			student.Email = request.Email;

			_db.Students.Update(student);
			await _db.SaveChangesAsync(cancellationToken);
			return true;
		}
	}
}
