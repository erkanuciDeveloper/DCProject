using DCService.Application.Abstractions;
using DCService.Application.Features.Users.DTOs;
using DCService.Domain.Entities;
using DCService.Domain.Interfaces;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace DCService.Application.Features.Users.Queries
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
    {
        private readonly IUserRepository _userRepository;
        private readonly ILoggingService _logging;

        public GetUserByIdQueryHandler(IUserRepository userRepository, ILoggingService logging)
        {
            _userRepository = userRepository;
            _logging = logging;
        }

        public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            _logging.LogTrace("GetUserById: query for {UserId}", request.UserId);
            var user = await _userRepository.GetByIdAysnc(request.UserId, cancellationToken);
            if (user is null)
            {
                _logging.LogTrace("GetUserById: no row for {UserId}", request.UserId);
                return null;
            }

            _logging.LogTrace("GetUserById: mapping user {UserId} to DTO", user.Id);
            return MapToDto(user);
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
}
