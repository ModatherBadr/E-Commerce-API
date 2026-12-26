using E_CommerceDataAccessLayer.DTOs;

public interface IUserData
{
    Task<int> RegisterUserAsync(UserDTO user, CancellationToken cancellationToken = default);
    Task<UserDTO?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default);
}