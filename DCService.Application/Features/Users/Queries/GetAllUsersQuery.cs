using DCService.Application.Features.Users.DTOs;
using MediatR;

namespace DCService.Application.Features.Users.Queries;

public sealed class GetAllUsersQuery : IRequest<IReadOnlyList<UserDto>>
{
}
