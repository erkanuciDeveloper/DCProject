using DCService.Application.Abstractions;
using DCService.Application.Features.Users.Commands.DeleteUser;
using DCService.Domain.Entities;
using DCService.Domain.Interfaces;
using Moq;
using Xunit;

namespace DCService.Test.Application.Handlers;

public sealed class DeleteUserCommandHandlerTests
{
    [Fact]
    public async Task Handle_UserExists_DeletesAndSaves()
    {
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, FirtName = "A", LastName = "B", Email = "a@b.c", PasswordHash = "x", CreatedAt = DateTime.UtcNow };

        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAysnc(userId, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        repo.Setup(r => r.DeleteAsync(user, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var uow = new Mock<IUnitOfWork>();
        uow.Setup(u => u.SaveEntitiesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var log = new Mock<ILoggingService>();
        var handler = new DeleteUserCommandHandler(repo.Object, uow.Object, log.Object);

        await handler.Handle(new DeleteUserCommand(userId), CancellationToken.None);

        repo.Verify(r => r.DeleteAsync(user, It.IsAny<CancellationToken>()), Times.Once);
        uow.Verify(u => u.SaveEntitiesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UserMissing_ThrowsKeyNotFoundException()
    {
        var userId = Guid.NewGuid();
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAysnc(userId, It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        var uow = new Mock<IUnitOfWork>();
        var log = new Mock<ILoggingService>();
        var handler = new DeleteUserCommandHandler(repo.Object, uow.Object, log.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            handler.Handle(new DeleteUserCommand(userId), CancellationToken.None));

        repo.Verify(r => r.DeleteAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
        uow.Verify(u => u.SaveEntitiesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
