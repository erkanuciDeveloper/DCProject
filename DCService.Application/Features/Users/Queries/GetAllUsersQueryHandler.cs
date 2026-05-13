using DCService.Application.Abstractions;
using DCService.Application.Features.Users.DTOs;
using DCService.Domain.Entities;
using DCService.Domain.Interfaces;
using MediatR;

namespace DCService.Application.Features.Users.Queries;

public sealed class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, IReadOnlyList<UserDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly ILoggingService _logging;

    public GetAllUsersQueryHandler(IUserRepository userRepository, ILoggingService logging)
    {
        _userRepository = userRepository;
        _logging = logging;
    }

    public async Task<IReadOnlyList<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        _logging.LogTrace("GetAllUsers: loading full user list");
        var users = await _userRepository.GetAllAsycn(cancellationToken);
        _logging.LogTrace("GetAllUsers: loaded {Count} row(s), projecting to DTOs", users.Count);
        return users.Select(MapToDto).ToList();
    }

    private static UserDto MapToDto(User user) => new()
    {
        Id = user.Id,
        FirstName = user.FirtName,
        LastName = user.LastName,
        Email = user.Email,
        CreatedAt = user.CreatedAt,
        UpdatedAt = user.UpdatedAt
    };
}
