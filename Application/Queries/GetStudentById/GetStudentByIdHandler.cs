using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentManagementCQRS.Data;
using StudentManagementCQRS.Models;

namespace StudentManagementCQRS.Application.Queries.GetStudentById
{
    public class GetStudentByIdHandler : IRequestHandler<GetStudentByIdQuery, Student?>
    {
        private readonly AppDbContext _db;
        public GetStudentByIdHandler(AppDbContext db) => _db = db;

        public async Task<Student?> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);
        }
    }
}
