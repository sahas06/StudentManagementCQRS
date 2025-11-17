using MediatR;
using StudentManagementCQRS.Data;

namespace StudentManagementCQRS.Application.Commands.DeleteStudent
{
    public class DeleteStudentHandler : IRequestHandler<DeleteStudentCommand, bool>
    {
        private readonly AppDbContext _db;
        public DeleteStudentHandler(AppDbContext db) => _db = db;

        public async Task<bool> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _db.Students.FindAsync(new object?[] { request.Id }, cancellationToken);
            if (student is null) return false;

            _db.Students.Remove(student);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
