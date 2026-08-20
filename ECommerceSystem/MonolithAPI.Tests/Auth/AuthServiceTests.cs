using FluentAssertions;
using Moq;
using MonolithAPI.Authentication;
using MonolithAPI.Models.DTOs.Authentication;
using MonolithAPI.Models.Entities.Authentication;
using MonolithAPI.Repositories.Interfaces;
using MonolithAPI.Services.Implementations;
using MonolithAPI.Services.Interfaces;
using NUnit.Framework;

namespace MonolithAPI.Tests.Auth;

/// <summary>
/// Tests for AuthService — registration and login business logic.
/// Mocks: IUserRepository, IJwtService
/// Real dependency: PasswordHasher (no external deps, safe to use directly)
/// </summary>
[TestFixture]
public class AuthServiceTests
{
    // ── Fields ────────────────────────────────────────────────────────────────
    // These are created fresh before each test by [SetUp].
    private Mock<IUserRepository> _mockUserRepo;
    private Mock<IJwtService> _mockJwtService;
    private PasswordHasher _passwordHasher;
    private AuthService _authService;

    // ── Setup ─────────────────────────────────────────────────────────────────
    // [SetUp] runs before EVERY test method.
    // This ensures each test gets a clean set of mocks — tests never share state.
    [SetUp]
    public void SetUp()
    {
        _mockUserRepo = new Mock<IUserRepository>();
        _mockJwtService = new Mock<IJwtService>();
        _passwordHasher = new PasswordHasher();

        _authService = new AuthService(
            _mockUserRepo.Object,
            _passwordHasher,
            _mockJwtService.Object);
    }

    // ── Register Tests ────────────────────────────────────────────────────────

    [Test]
    public async Task Register_WhenEmailAlreadyExists_ReturnsFailureResponse()
    {
        // Arrange
        // Tell the mock: when EmailExistsAsync is called with this email, return true
        _mockUserRepo
            .Setup(r => r.EmailExistsAsync("alice@test.com"))
            .ReturnsAsync(true);

        var dto = new RegisterRequestDto
        {
            FirstName = "Alice",
            LastName = "Test",
            Email = "alice@test.com",
            Password = "Pass@123",
            RoleId = 1
        };

        // Act
        var result = await _authService.RegisterAsync(dto);

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Be("Email already exists");
    }

    [Test]
    public async Task Register_WhenEmailIsNew_ReturnsSuccessResponse()
    {
        // Arrange
        // It.IsAny<string>() = match any string argument
        _mockUserRepo
            .Setup(r => r.EmailExistsAsync(It.IsAny<string>()))
            .ReturnsAsync(false);
        _mockUserRepo
            .Setup(r => r.AddAsync(It.IsAny<User>()))
            .Returns(Task.CompletedTask);
        _mockUserRepo
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var dto = new RegisterRequestDto
        {
            FirstName = "Bob",
            LastName = "Test",
            Email = "bob@test.com",
            Password = "Pass@123",
            RoleId = 2
        };

        // Act
        var result = await _authService.RegisterAsync(dto);

        // Assert
        result.Success.Should().BeTrue();
        result.Message.Should().Be("Registration Successful");

        // Verify that AddAsync was actually called once
        _mockUserRepo.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Once());
        _mockUserRepo.Verify(r => r.SaveChangesAsync(), Times.Once());
    }

    // ── Login Tests ───────────────────────────────────────────────────────────

    [Test]
    public async Task Login_WhenUserDoesNotExist_ReturnsFailure()
    {
        // Arrange
        // Returning null simulates "user not found in database"
        _mockUserRepo
            .Setup(r => r.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((User?)null);

        var dto = new LoginRequestDto
        {
            Email = "nobody@test.com",
            Password = "Pass@123"
        };

        // Act
        var result = await _authService.LoginAsync(dto);

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Be("Invalid email or password");
    }

    [Test]
    public async Task Login_WhenUserIsInactive_ReturnsInactiveMessage()
    {
        // Arrange
        var inactiveUser = new User
        {
            Email = "inactive@test.com",
            IsActive = false
        };

        _mockUserRepo
            .Setup(r => r.GetByEmailAsync("inactive@test.com"))
            .ReturnsAsync(inactiveUser);

        var dto = new LoginRequestDto
        {
            Email = "inactive@test.com",
            Password = "Pass@123"
        };

        // Act
        var result = await _authService.LoginAsync(dto);

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Be("User account is inactive");
    }

    [Test]
    public async Task Login_WhenPasswordIsWrong_ReturnsFailure()
    {
        // Arrange
        // Create a user with a real hashed password
        var user = new User { Email = "alice@test.com", IsActive = true };
        user.PasswordHash = _passwordHasher.HashPassword(user, "CorrectPassword");

        _mockUserRepo
            .Setup(r => r.GetByEmailAsync("alice@test.com"))
            .ReturnsAsync(user);

        var dto = new LoginRequestDto
        {
            Email = "alice@test.com",
            Password = "WrongPassword"   // ← wrong
        };

        // Act
        var result = await _authService.LoginAsync(dto);

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Be("Invalid email or password");
    }

    [Test]
    public async Task Login_WhenCredentialsAreValid_ReturnsJwtToken()
    {
        // Arrange
        var user = new User { Email = "alice@test.com", IsActive = true };
        user.PasswordHash = _passwordHasher.HashPassword(user, "Pass@123");

        _mockUserRepo
            .Setup(r => r.GetByEmailAsync("alice@test.com"))
            .ReturnsAsync(user);

        // Tell the JWT service mock what to return
        _mockJwtService
            .Setup(j => j.GenerateToken(user))
            .Returns(new LoginTokenResult
            {
                Token = "fake-jwt-token",
                Expiration = DateTime.UtcNow.AddHours(1)
            });

        var dto = new LoginRequestDto
        {
            Email = "alice@test.com",
            Password = "Pass@123"
        };

        // Act
        var result = await _authService.LoginAsync(dto);

        // Assert
        result.Success.Should().BeTrue();
        result.Message.Should().Be("Login Successful");
        result.Data!.Token.Should().Be("fake-jwt-token");
    }
}
