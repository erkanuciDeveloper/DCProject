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

        public DeleteUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAysnc(request.Id, cancellationToken);
            if (user is null)
                throw new KeyNotFoundException($"User with id {request.Id} was not found.");

            await _userRepository.DeleteAsync(user, cancellationToken);
            await _unitOfWork.SaveEntitiesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
