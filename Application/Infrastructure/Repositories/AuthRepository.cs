using Application.Application.DTOs.Auth;
using Application.Application.Interfaces;
using Application.Domain.Entities;
using Application.Infrastructure.Data;
using Application.Shared.Response;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Application.Infrastructure.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly DbConnectionFactory _factory;

        public AuthRepository(DbConnectionFactory factory)
        {
            _factory = factory;
        }


        public async Task<int> Register(RegisterRequest request)
        {
            try
            {


                using var con = _factory.CreateConnection();
                using var cmd = new SqlCommand("USP_REGISTER_USER", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", request.Username);
                cmd.Parameters.AddWithValue("@Email", request.Email);
                cmd.Parameters.AddWithValue("@Password", BCrypt.Net.BCrypt.HashPassword(request.Password));
                cmd.Parameters.AddWithValue("@Role", "User");

                // 🔹 Output parameters
                var RetValParam = new SqlParameter("@RetVal", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Output };
                var messageParam = new SqlParameter("@Message", System.Data.SqlDbType.NVarChar, 500) { Direction = System.Data.ParameterDirection.Output };

                cmd.Parameters.Add(RetValParam);
                cmd.Parameters.Add(messageParam);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                // ✅ Get OUTPUT parameter
                int RetVal = (int)RetValParam.Value;
                string message = (string)messageParam.Value;

                // Optional: log message
                //_logger.LogInformation($"Register SP returned: {message}");

                return RetVal;
       
            }

            catch (Exception ex)
            {
                // Handle exception
                // _logger.LogError(ex, "Error registering user");
                return -1; // error
            }

        }
        public async Task<User> Login(string username)
        {
            using var con = _factory.CreateConnection();
            using var cmd = new SqlCommand("USP_LOGIN_USER", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Username", username);

            await con.OpenAsync();
            using var dr = await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                return new User
                {
                    UserKey = Convert.ToInt32(dr["USR_KEY"]),
                    Username = dr["USR_USERNAME"].ToString(),
                    Email = dr["USR_EMAIL"].ToString(),
                    Password = dr["USR_PASSWORD"].ToString(),
                    Role = dr["USR_ROLE"].ToString()
                };
            }

            return null;
        }
    }
}
