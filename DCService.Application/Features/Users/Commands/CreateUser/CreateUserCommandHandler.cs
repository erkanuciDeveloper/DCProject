using DCService.Application.Abstractions;
using DCService.Domain.Entities;
using DCService.Domain.Interfaces;
using MediatR;
using System;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace DCService.Application.Features.Users.Commands.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _logging;

        public CreateUserCommandHandler(
            IUserRepository userRepository,
            IUnitOfWork unitOfWork,
            ILoggingService logging)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _logging = logging;
        }

        public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            _logging.LogTrace("CreateUser: entering handler for email {Email}", request.UserEmail);
            _logging.LogDebug("CreateUser started for email {Email}", request.UserEmail);

            try
            {
                string passwordHash;
                try
                {
                    _logging.LogTrace("CreateUser: computing password hash for email {Email}", request.UserEmail);
                    passwordHash = HashPassword(request.UserPassword);
                }
                catch (ArgumentException ex)
                {
                    _logging.LogWarning(ex, "Password hashing rejected input for email {Email}", request.UserEmail);
                    throw;
                }

                var user = new User
                {
                    Id = Guid.NewGuid(),
                    FirtName = request.UserName,
                    LastName = request.UserSurname,
                    Email = request.UserEmail,
                    PasswordHash = passwordHash,
                    CreatedAt = DateTime.UtcNow
                };

                _logging.LogTrace("CreateUser: adding entity to context, new id {UserId}", user.Id);
                await _userRepository.AddAsync(user, cancellationToken);
                _logging.LogTrace("CreateUser: saving changes for user id {UserId}", user.Id);
                await _unitOfWork.SaveEntitiesAsync(cancellationToken);

                _logging.LogInformation("User created with id {UserId}, email {Email}", user.Id, request.UserEmail);
                return user.Id;
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logging.LogError(ex, "Unexpected failure while creating user for email {Email}", request.UserEmail);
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
