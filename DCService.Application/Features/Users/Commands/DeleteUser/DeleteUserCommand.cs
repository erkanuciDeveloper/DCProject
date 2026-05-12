using MediatR;
using System;

namespace DCService.Application.Features.Users.Commands.DeleteUser
{
    public class DeleteUserCommand : IRequest<Unit>
    {
        public Guid Id { get; set; }

        public DeleteUserCommand(Guid id)
        {
            Id = id;
        }

        public DeleteUserCommand()
        {
        }
    }
}
