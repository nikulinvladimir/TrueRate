using Moq;
using TrueRate.UserService.Application.Features.Auth.Commands;
using TrueRate.UserService.Application.Interfaces.Repositories;
using TrueRate.UserService.Application.Interfaces.Security;
using TrueRate.UserService.Domain.Entities;

public class LogoutHandlerTests
{
    private readonly Mock<IRefreshTokenRepository> _refresh = new();
    private readonly Mock<IJwtTokenService> _jwt = new();

    private LogoutHandler CreateSut()
        => new LogoutHandler(_refresh.Object, _jwt.Object);

    [Fact]
    public async Task Handle_TokenNotFound_DoesNothing()
    {
        // Arrange
        var ct = CancellationToken.None;
        var sut = CreateSut();

        var raw = "refresh.raw";
        var hash = "refresh.hash";

        _jwt.Setup(x => x.HashRefreshToken(raw)).Returns(hash);
        _refresh.Setup(x => x.GetValidByHashAsync(hash, ct))
                .ReturnsAsync((RefreshToken?)null);

        var cmd = new LogoutCommand(UserId: 1, RefreshToken: raw);

        // Act
        await sut.Handle(cmd, ct);

        // Assert
        _jwt.Verify(x => x.HashRefreshToken(raw), Times.Once);
        _refresh.Verify(x => x.GetValidByHashAsync(hash, ct), Times.Once);

        _refresh.Verify(x => x.RevokeAsync(It.IsAny<RefreshToken>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Never);
        _refresh.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_TokenBelongsToAnotherUser_DoesNothing()
    {
        // Arrange
        var ct = CancellationToken.None;
        var sut = CreateSut();

        var raw = "refresh.raw";
        var hash = "refresh.hash";

        _jwt.Setup(x => x.HashRefreshToken(raw)).Returns(hash);

        var token = new RefreshToken { UserId = 999, TokenHash = hash, ExpiresAtUtc = DateTime.UtcNow.AddDays(7) };

        _refresh.Setup(x => x.GetValidByHashAsync(hash, ct))
                .ReturnsAsync(token);

        var cmd = new LogoutCommand(UserId: 1, RefreshToken: raw);

        // Act
        await sut.Handle(cmd, ct);

        // Assert
        _refresh.Verify(x => x.RevokeAsync(It.IsAny<RefreshToken>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Never);
        _refresh.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Success_RevokesToken_AndSaves()
    {
        // Arrange
        var ct = CancellationToken.None;
        var sut = CreateSut();

        var raw = "refresh.raw";
        var hash = "refresh.hash";

        _jwt.Setup(x => x.HashRefreshToken(raw)).Returns(hash);

        var token = new RefreshToken { UserId = 7, TokenHash = hash, ExpiresAtUtc = DateTime.UtcNow.AddDays(7) };

        _refresh.Setup(x => x.GetValidByHashAsync(hash, ct))
                .ReturnsAsync(token);

        DateTime? revokedAt = null;

        _refresh.Setup(x => x.RevokeAsync(token, It.IsAny<DateTime>(), ct))
                .Callback<RefreshToken, DateTime, CancellationToken>((_, dt, __) => revokedAt = dt)
                .Returns(Task.CompletedTask);

        _refresh.Setup(x => x.SaveChangesAsync(ct))
                .Returns(Task.CompletedTask);

        var cmd = new LogoutCommand(UserId: 7, RefreshToken: raw);

        var before = DateTime.UtcNow;

        // Act
        await sut.Handle(cmd, ct);

        var after = DateTime.UtcNow;

        // Assert
        _jwt.Verify(x => x.HashRefreshToken(raw), Times.Once);
        _refresh.Verify(x => x.GetValidByHashAsync(hash, ct), Times.Once);

        _refresh.Verify(x => x.RevokeAsync(token, It.IsAny<DateTime>(), ct), Times.Once);
        _refresh.Verify(x => x.SaveChangesAsync(ct), Times.Once);

        Assert.NotNull(revokedAt);
        Assert.InRange(revokedAt!.Value, before.AddSeconds(-2), after.AddSeconds(2));
    }
}