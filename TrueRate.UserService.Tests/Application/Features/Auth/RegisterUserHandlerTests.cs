using Moq;
using TrueRate.Common.Exceptions;
using TrueRate.UserService.Application.DTOs.Authorization;
using TrueRate.UserService.Application.Features.Auth.Commands;
using TrueRate.UserService.Application.Interfaces.Repositories;
using TrueRate.UserService.Application.Interfaces.Security;
using TrueRate.UserService.Domain.Entities;

public class RegisterUserHandlerTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IJwtTokenService> _jwt = new();
    private readonly Mock<IRefreshTokenRepository> _refresh = new();

    private RegisterUserHandler CreateSut()
        => new RegisterUserHandler(_users.Object, _hasher.Object, _jwt.Object, _refresh.Object);

    [Fact]
    public async Task Handle_EmailAlreadyExists_ThrowsNotFoundException()
    {
        // Arrange
        var ct = CancellationToken.None;
        var sut = CreateSut();

        _users.Setup(x => x.EmailExistsAsync("test@example.com", ct))
              .ReturnsAsync(true);

        var cmd = new RegisterUserCommand("  TEST@Example.COM  ", "pass");

        // Act
        var ex = await Assert.ThrowsAsync<AlreadyExistException>(() => sut.Handle(cmd, ct));

        // Assert
        Assert.Contains("Email already exists", ex.Message);

        _users.Verify(x => x.EmailExistsAsync("test@example.com", ct), Times.Once);
        _hasher.Verify(x => x.Hash(It.IsAny<string>()), Times.Never);
        _users.Verify(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
        _users.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _refresh.Verify(x => x.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
        _refresh.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Success_CreatesUser_Saves_IssuesTokens_PersistsRefresh_AndReturnsAuthResponse()
    {
        // Arrange
        var ct = CancellationToken.None;
        var sut = CreateSut();

        _users.Setup(x => x.EmailExistsAsync("test@example.com", ct))
              .ReturnsAsync(false);

        var hash = new byte[] { 1, 2, 3 };
        var salt = new byte[] { 9, 8, 7 };

        _hasher.Setup(x => x.Hash("pass"))
               .Returns((hash, salt));

        User? createdUser = null;

        _users.Setup(x => x.AddAsync(It.IsAny<User>(), ct))
              .Callback<User, CancellationToken>((u, _) =>
              {
                  createdUser = u;
                  u.Id = 123;
              })
              .Returns(Task.CompletedTask);

        _users.Setup(x => x.SaveChangesAsync(ct))
              .Returns(Task.CompletedTask);

        var accessToken = "access.jwt";
        var accessExp = DateTime.UtcNow.AddMinutes(15);

        _jwt.Setup(x => x.CreateAccessToken(123, "test@example.com"))
            .Returns((accessToken, accessExp, "ignored"));

        var refreshRaw = "refresh.raw";
        var refreshHash = "refresh.hash";

        _jwt.Setup(x => x.CreateRefreshToken()).Returns(refreshRaw);
        _jwt.Setup(x => x.HashRefreshToken(refreshRaw)).Returns(refreshHash);

        RefreshToken? capturedRefresh = null;

        _refresh.Setup(x => x.AddAsync(It.IsAny<RefreshToken>(), ct))
                .Callback<RefreshToken, CancellationToken>((rt, _) => capturedRefresh = rt)
                .Returns(Task.CompletedTask);

        _refresh.Setup(x => x.SaveChangesAsync(ct))
                .Returns(Task.CompletedTask);

        var before = DateTime.UtcNow;
        var cmd = new RegisterUserCommand("  TEST@Example.COM  ", "pass");

        // Act
        var result = await sut.Handle(cmd, ct);
        var after = DateTime.UtcNow;

        // Assert
        Assert.NotNull(createdUser);
        Assert.Equal("test@example.com", createdUser!.Email);
        Assert.Same(hash, createdUser.PasswordHash);
        Assert.Same(salt, createdUser.PasswordSalt);
        Assert.Equal(123, createdUser.Id);

        _users.Verify(x => x.EmailExistsAsync("test@example.com", ct), Times.Once);
        _hasher.Verify(x => x.Hash("pass"), Times.Once);
        _users.Verify(x => x.AddAsync(It.IsAny<User>(), ct), Times.Once);
        _users.Verify(x => x.SaveChangesAsync(ct), Times.Once);


        _jwt.Verify(x => x.CreateAccessToken(123, "test@example.com"), Times.Once);
        _jwt.Verify(x => x.CreateRefreshToken(), Times.Once);
        _jwt.Verify(x => x.HashRefreshToken(refreshRaw), Times.Once);



        _refresh.Verify(x => x.AddAsync(It.IsAny<RefreshToken>(), ct), Times.Once);
        _refresh.Verify(x => x.SaveChangesAsync(ct), Times.Once);

        Assert.NotNull(capturedRefresh);
        Assert.Equal(123, capturedRefresh!.UserId);
        Assert.Equal(refreshHash, capturedRefresh.TokenHash);


        var min = before.AddDays(14).AddSeconds(-2);
        var max = after.AddDays(14).AddSeconds(2);
        Assert.InRange(capturedRefresh.ExpiresAtUtc, min, max);


        Assert.NotNull(result);
        Assert.True(result.Success); 
        Assert.NotNull(result.Data);

        AuthResponseDto dto = result.Data!;
        Assert.Equal(accessToken, dto.AccessToken);
        Assert.Equal(accessExp, dto.AccessExpiresAtUtc);
        Assert.Equal(refreshRaw, dto.RefreshToken);
        Assert.InRange(dto.RefreshExpiresAtUtc, min, max);
    }
}