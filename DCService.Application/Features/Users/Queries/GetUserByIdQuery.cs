using DCService.Application.Features.Users.DTOs;
using MediatR;
using System;

namespace DCService.Application.Features.Users.Queries
{
    public class GetUserByIdQuery : IRequest<UserDto?>
    {
        public Guid UserId { get; set; }

        public GetUserByIdQuery(Guid userId)
        {
            UserId = userId;
        }

        public GetUserByIdQuery()
        {
        }
    }
}
