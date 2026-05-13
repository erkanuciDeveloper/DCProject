using DCService.Application.Abstractions;
using DCService.Domain.Interfaces;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace DCService.Application.Features.Users.Commands.DeleteUser
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Unit>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _logging;

        public DeleteUserCommandHandler(
            IUserRepository userRepository,
            IUnitOfWork unitOfWork,
            ILoggingService logging)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _logging = logging;
        }

        public async Task<Unit> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            _logging.LogTrace("DeleteUser: entering handler for {UserId}", request.Id);
            _logging.LogDebug("DeleteUser started for user id {UserId}", request.Id);

            var user = await _userRepository.GetByIdAysnc(request.Id, cancellationToken);
            if (user is null)
            {
                _logging.LogWarning("DeleteUser: user {UserId} was not found", request.Id);
                throw new KeyNotFoundException($"User with id {request.Id} was not found.");
            }

            _logging.LogTrace("DeleteUser: user {UserId} resolved, removing from store", request.Id);

            try
            {
                await _userRepository.DeleteAsync(user, cancellationToken);
                _logging.LogTrace("DeleteUser: saving after delete for {UserId}", request.Id);
                await _unitOfWork.SaveEntitiesAsync(cancellationToken);
                _logging.LogInformation("User deleted successfully {UserId}", request.Id);
                return Unit.Value;
            }
            catch (Exception ex)
            {
                _logging.LogError(ex, "Unexpected failure while deleting user {UserId}", request.Id);
                throw;
            }
        }
    }
}
