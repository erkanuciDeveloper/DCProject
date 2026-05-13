using DCService.Application.Abstractions;
using DCService.Application.Features.Users.Queries;
using DCService.Domain.Entities;
using DCService.Domain.Interfaces;
using Moq;
using Xunit;

namespace DCService.Test.Application.Handlers;

public sealed class GetUserByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_UserExists_ReturnsDto()
    {
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            FirtName = "Jane",
            LastName = "Doe",
            Email = "jane@example.com",
            PasswordHash = "hash",
            CreatedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc),
            UpdatedAt = null
        };

        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAysnc(userId, It.IsAny<CancellationToken>())).ReturnsAsync(user);

        var log = new Mock<ILoggingService>();
        var handler = new GetUserByIdQueryHandler(repo.Object, log.Object);
        var result = await handler.Handle(new GetUserByIdQuery(userId), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(userId, result.Id);
        Assert.Equal("Jane", result.FirstName);
        Assert.Equal("Doe", result.LastName);
        Assert.Equal("jane@example.com", result.Email);
    }

    [Fact]
    public async Task Handle_UserMissing_ReturnsNull()
    {
        var userId = Guid.NewGuid();
        var repo = new Mock<IUserRepository>();
        repo.Setup(r => r.GetByIdAysnc(userId, It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        var log = new Mock<ILoggingService>();
        var handler = new GetUserByIdQueryHandler(repo.Object, log.Object);
        var result = await handler.Handle(new GetUserByIdQuery(userId), CancellationToken.None);

        Assert.Null(result);
    }
}
