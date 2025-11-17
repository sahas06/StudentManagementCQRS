using MediatR;

namespace StudentManagementCQRS.Application.Commands.UpdateStudent
{
    public record UpdateStudentCommand(int Id, string Name, int Age, string Department, string Email) : IRequest<bool>;
}
