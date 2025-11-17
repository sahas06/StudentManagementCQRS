using MediatR;

namespace StudentManagementCQRS.Application.Commands.CreateStudent
{
    public record CreateStudentCommand(string Name, int Age, string Department, string Email) : IRequest<int>;
}
