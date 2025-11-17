using MediatR;
using StudentManagementCQRS.Models;

namespace StudentManagementCQRS.Application.Queries.GetAllStudents
{
    public record GetAllStudentsQuery() : IRequest<IEnumerable<Student>>;
}
