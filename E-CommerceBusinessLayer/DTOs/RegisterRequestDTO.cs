namespace E_CommerceBusinessLayer.DTOs;

public class RegisterRequestDTO
{
    public string FullName { get; set; }

    public string Email { get; set; }

    public string Password { get; set; }

    public string? Phone { get; set; }
}