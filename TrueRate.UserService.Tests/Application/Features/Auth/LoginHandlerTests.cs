using Moq;
using TrueRate.Common.Exceptions;
using TrueRate.UserService.Application.Features.Auth.Commands;
using TrueRate.UserService.Application.Interfaces.Repositories;
using TrueRate.UserService.Application.Interfaces.Security;
using TrueRate.UserService.Domain.Entities;

public class LoginHandlerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IJwtTokenService> _jwt = new();
    private readonly Mock<IRefreshTokenRepository> _refresh = new();

    private LoginHandler CreateSut()
        => new LoginHandler(_users.Object, _hasher.Object, _jwt.Object, _refresh.Object);

    [Fact]
    public async Task Handle_UserNotFound_ThrowsUnauthorized()
    {
        // Arrange
        var ct = CancellationToken.None;
        var sut = CreateSut();

        _users.Setup(x => x.GetByEmailAsync("test@example.com", ct))
              .ReturnsAsync((User?)null);

        var cmd = new LoginCommand("  TEST@Example.COM  ", "pass");

        // Act
        var ex = await Assert.ThrowsAsync<UnauthorizedException>(() => sut.Handle(cmd, ct));

        // Assert
        Assert.Contains("Invalid credentials", ex.Message);

        _users.Verify(x => x.GetByEmailAsync("test@example.com", ct), Times.Once);
        _hasher.Verify(x => x.Verify(It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<byte[]>()), Times.Never);
        _jwt.Verify(x => x.CreateAccessToken(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        _refresh.Verify(x => x.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
        _refresh.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WrongPassword_ThrowsUnauthorized()
    {
        // Arrange
        var ct = CancellationToken.None;
        var sut = CreateSut();

        var hash = new byte[] { 1, 2, 3 };
        var salt = new byte[] { 9, 8, 7 };

        var user = new User
        {
            Id = 10,
            Email = "test@example.com",
            PasswordHash = hash,
            PasswordSalt = salt
        };

        _users.Setup(x => x.GetByEmailAsync("test@example.com", ct))
              .ReturnsAsync(user);

        _hasher.Setup(x => x.Verify("wrong", hash, salt))
               .Returns(false);

        var cmd = new LoginCommand("Test@Example.com", "wrong");

        // Act
        var ex = await Assert.ThrowsAsync<UnauthorizedException>(() => sut.Handle(cmd, ct));

        // Assert
        Assert.Contains("Invalid credentials", ex.Message);

        _hasher.Verify(x => x.Verify("wrong", hash, salt), Times.Once);
        _jwt.Verify(x => x.CreateAccessToken(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        _refresh.Verify(x => x.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
        _refresh.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Success_IssuesTokens_PersistsRefresh_AndReturnsAuthResponse()
    {
        // Arrange
        var ct = CancellationToken.None;
        var sut = CreateSut();

        var hash = new byte[] { 1, 2, 3 };
        var salt = new byte[] { 9, 8, 7 };

        var user = new User
        {
            Id = 7,
            Email = "test@example.com",
            PasswordHash = hash,
            PasswordSalt = salt
        };

        _users.Setup(x => x.GetByEmailAsync("test@example.com", ct))
              .ReturnsAsync(user);

        _hasher.Setup(x => x.Verify("pass", hash, salt))
               .Returns(true);

        var accessToken = "access.jwt";
        var accessExp = DateTime.UtcNow.AddMinutes(15);

        _jwt.Setup(x => x.CreateAccessToken(user.Id, user.Email))
            .Returns((accessToken, accessExp, "ignored"));

        var refreshRaw = "refresh.raw.token";
        var refreshHash = "refresh.hash";

        _jwt.Setup(x => x.CreateRefreshToken()).Returns(refreshRaw);
        _jwt.Setup(x => x.HashRefreshToken(refreshRaw)).Returns(refreshHash);

        RefreshToken? captured = null;
        _refresh.Setup(x => x.AddAsync(It.IsAny<RefreshToken>(), ct))
                .Callback<RefreshToken, CancellationToken>((rt, _) => captured = rt)
                .Returns(Task.CompletedTask);

        _refresh.Setup(x => x.SaveChangesAsync(ct)).Returns(Task.CompletedTask);

        var before = DateTime.UtcNow;
        var cmd = new LoginCommand("  TEST@Example.COM  ", "pass");

        // Act
        var result = await sut.Handle(cmd, ct);
        var after = DateTime.UtcNow;

        // Assert
        _users.Verify(x => x.GetByEmailAsync("test@example.com", ct), Times.Once);
        _hasher.Verify(x => x.Verify("pass", hash, salt), Times.Once);

        _jwt.Verify(x => x.CreateAccessToken(7, "test@example.com"), Times.Once);
        _jwt.Verify(x => x.CreateRefreshToken(), Times.Once);
        _jwt.Verify(x => x.HashRefreshToken(refreshRaw), Times.Once);

        _refresh.Verify(x => x.AddAsync(It.IsAny<RefreshToken>(), ct), Times.Once);
        _refresh.Verify(x => x.SaveChangesAsync(ct), Times.Once);

        Assert.NotNull(captured);
        Assert.Equal(7, captured!.UserId);
        Assert.Equal(refreshHash, captured.TokenHash);

        var min = before.AddDays(14).AddSeconds(-2);
        var max = after.AddDays(14).AddSeconds(2);
        Assert.InRange(captured.ExpiresAtUtc, min, max);


        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);

        var dto = result.Data!;
        Assert.Equal(accessToken, dto.AccessToken);
        Assert.Equal(accessExp, dto.AccessExpiresAtUtc);
        Assert.Equal(refreshRaw, dto.RefreshToken);
        Assert.InRange(dto.RefreshExpiresAtUtc, min, max);
    }
}