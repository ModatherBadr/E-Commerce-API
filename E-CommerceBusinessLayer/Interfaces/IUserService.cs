using E_CommerceBusinessLayer.DTOs;

namespace E_CommerceBusinessLayer.Interfaces;

public interface IUserService
{
    Task<RegisterResponseDTO> RegisterUserAsync(RegisterRequestDTO request, CancellationToken cancellationToken = default);

    Task<LoginResponseDTO> LoginAsync(LoginRequestDTO request, CancellationToken cancellationToken = default);
}