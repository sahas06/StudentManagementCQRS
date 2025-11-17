using MediatR;

namespace StudentManagementCQRS.Application.Commands.DeleteStudent
{
    public record DeleteStudentCommand(int Id) : IRequest<bool>;
}
