using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentManagementCQRS.Data;
using StudentManagementCQRS.Models;

namespace StudentManagementCQRS.Application.Queries.GetAllStudents
{
    public class GetAllStudentsHandler : IRequestHandler<GetAllStudentsQuery, IEnumerable<Student>>
    {
        private readonly AppDbContext _db;
        public GetAllStudentsHandler(AppDbContext db) => _db = db;

        public async Task<IEnumerable<Student>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            return await _db.Students.AsNoTracking().ToListAsync(cancellationToken);
        }
    }
}
