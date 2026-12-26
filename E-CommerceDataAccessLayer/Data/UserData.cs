using E_CommerceBusinessLayer.DTOs;
using E_CommerceBusinessLayer.Interfaces;
using E_CommerceDataAccessLayer;
using E_CommerceDataAccessLayer.DTOs;
using Microsoft.Data.SqlClient;
using System.Data;

public class UserData : IUserData
{
    private readonly SqlConnectionFactory _connectionFactory;
    public UserData(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<int> RegisterUserAsync(UserDTO user, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        using SqlCommand command = new SqlCommand("SP_RegisterUser", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = user.FullName;

        command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = user.Email;

        command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 500).Value = user.PasswordHash;

        command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = (object?)user.Phone ?? DBNull.Value;

        await connection.OpenAsync(cancellationToken);

        var result = await command.ExecuteScalarAsync(cancellationToken);

        return Convert.ToInt32(result);
    }

    public async Task<UserDTO?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        using SqlCommand command = new SqlCommand("SP_GetUserByEmail", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email;

        await connection.OpenAsync(cancellationToken);

        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            return null;

        return new UserDTO
        {
            UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
            FullName = reader.GetString(reader.GetOrdinal("FullName")),
            Email = reader.GetString(reader.GetOrdinal("Email")),
            PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
            Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
            Role = reader.GetString(reader.GetOrdinal("Role")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }
}