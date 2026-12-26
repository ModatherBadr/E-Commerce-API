using E_CommerceBusinessLayer.DTOs;
using E_CommerceBusinessLayer.Exceptions;
using E_CommerceBusinessLayer.Interfaces;
using E_CommerceDataAccessLayer.DTOs;

public class UserService : IUserService
{
    private readonly IUserData _userData;
    private readonly PasswordHasherService _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    public UserService(IUserData userData, PasswordHasherService passwordHasher, IJwtTokenService jwtTokenService)
    {
        _userData = userData;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<RegisterResponseDTO> RegisterUserAsync(RegisterRequestDTO request, CancellationToken cancellationToken = default)
    {
        if (request == null)
            throw new BadRequestException("Invalid request.");

        if (string.IsNullOrWhiteSpace(request.FullName))
            throw new BadRequestException("Full name is required.");

        if (string.IsNullOrWhiteSpace(request.Email))
            throw new BadRequestException("Email is required.");

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new BadRequestException("Password is required.");

        if (request.Password.Length < 8)
            throw new BadRequestException(
                "Password must contain at least 8 characters.");

        var email = request.Email.Trim().ToLowerInvariant();

        var existingUser = await _userData.GetUserByEmailAsync(email, cancellationToken);

        if (existingUser != null)
            throw new ConflictException("Email already exists.");

        string passwordHash = _passwordHasher.HashPassword(request.Password);

        var user = new UserDTO
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = passwordHash,
            Phone = request.Phone?.Trim()
        };

        int userID = await _userData.RegisterUserAsync(user, cancellationToken);

        if (userID <= 0)
            throw new ConflictException("Email already exists.");

        return new RegisterResponseDTO
        {
            UserID = userID,
            Message = "User registered successfully."
        };
    }

    public async Task<LoginResponseDTO> LoginAsync(LoginRequestDTO request, CancellationToken cancellationToken = default)
    {
        if (request == null)
            throw new BadRequestException("Invalid request.");

        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new BadRequestException("Email and Password are required.");
        }

        string email = request.Email.Trim().ToLowerInvariant();

        var user = await _userData.GetUserByEmailAsync(email, cancellationToken);

        if (user == null)
            throw new UnauthorizedException("Invalid email or password.");

        if (!user.IsActive)
            throw new ForbiddenException("Your account is inactive.");

        bool isPasswordValid = _passwordHasher.VerifyPassword(user.PasswordHash, request.Password);

        if (!isPasswordValid)
            throw new UnauthorizedException("Invalid email or password.");

        string token = _jwtTokenService.GenerateToken(user);

        return new LoginResponseDTO
        {
            UserID = user.UserID,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            Token = token
        };
    }
}