using MediatR;
using StudentManagementCQRS.Models;

namespace StudentManagementCQRS.Application.Queries.GetStudentById
{
    public record GetStudentByIdQuery(int Id) : IRequest<Student?>;
}
