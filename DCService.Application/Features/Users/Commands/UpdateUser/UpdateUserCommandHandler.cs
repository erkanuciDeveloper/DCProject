using DCService.Application.Abstractions;
using DCService.Domain.Interfaces;
using MediatR;
using System;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace DCService.Application.Features.Users.Commands.UpdateUser
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Unit>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _logging;

        public UpdateUserCommandHandler(
            IUserRepository userRepository,
            IUnitOfWork unitOfWork,
            ILoggingService logging)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _logging = logging;
        }

        public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            _logging.LogTrace("UpdateUser: entering handler for {UserId}", request.Id);
            _logging.LogDebug("UpdateUser started for user id {UserId}", request.Id);

            var user = await _userRepository.GetByIdAysnc(request.Id, cancellationToken);
            if (user is null)
            {
                _logging.LogWarning("UpdateUser: user {UserId} was not found", request.Id);
                throw new KeyNotFoundException($"User with id {request.Id} was not found.");
            }

            _logging.LogTrace("UpdateUser: loaded user {UserId}, applying field updates", request.Id);

            try
            {
                user.FirtName = request.UserName;
                user.LastName = request.UserSurname;
                user.Email = request.UserEmail;
                user.UpdatedAt = DateTime.UtcNow;

                if (!string.IsNullOrWhiteSpace(request.UserPassword))
                {
                    _logging.LogTrace("UpdateUser: password change requested for {UserId} (hash only, no plaintext logged)", request.Id);
                    try
                    {
                        user.PasswordHash = HashPassword(request.UserPassword);
                    }
                    catch (ArgumentException ex)
                    {
                        _logging.LogWarning(ex, "UpdateUser: invalid password for user {UserId}", request.Id);
                        throw;
                    }
                }

                _logging.LogTrace("UpdateUser: persisting update for {UserId}", request.Id);
                await _userRepository.UpdateAsync(user, cancellationToken);
                _logging.LogTrace("UpdateUser: saving unit of work for {UserId}", request.Id);
                await _unitOfWork.SaveEntitiesAsync(cancellationToken);

                _logging.LogInformation("User updated successfully {UserId}", request.Id);
                return Unit.Value;
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logging.LogError(ex, "Unexpected failure while updating user {UserId}", request.Id);
                throw;
            }
        }

        private static string HashPassword(string password, int iterations = 100_000)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password must not be empty.", nameof(password));

            using var rng = RandomNumberGenerator.Create();
            var salt = new byte[16];
            rng.GetBytes(salt);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
            var hash = pbkdf2.GetBytes(32);

            return $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }
    }
}
