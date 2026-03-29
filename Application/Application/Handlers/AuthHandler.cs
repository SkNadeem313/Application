using Application.Application.DTOs.Auth;
using Application.Application.Interfaces;
using Application.Shared.Response;
using Application.Shared.Services;


namespace Application.Application.Handlers
{
    public class AuthHandler
    {
        private readonly IAuthRepository _repo;
        private readonly JwtService _jwt;

        public AuthHandler(IAuthRepository repo, JwtService jwt)
        {
            _repo = repo;
            _jwt = jwt;
        }

        public async Task<ApiResponse<string>> Login(LoginRequest request)
        {
            var user = await _repo.Login(request.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                return ApiResponse<string>.Fail("Invalid credentials");

            var token = _jwt.GenerateToken(user);

            return ApiResponse<string>.SuccessResponse(token);
        }

        public async Task<ApiResponse<int>> Register(RegisterRequest request)
        {
            try
            {
                // Call the repository (SP execution)
                var id = await _repo.Register(request);

                if (id>=1)
                {
                    // ✅ Success
                    return ApiResponse<int>.SuccessResponse(id);
                }
                else if (id==0)
                {
                    // ⚠ Duplicate username 
                    return ApiResponse<int>.Fail( "Username already exists");
                }
                else if (id == -1)
                {
                    // ⚠ Duplicate email
                    return ApiResponse<int>.Fail("Email already exists");
                }
                else
                {
                    // ❌ Any other error
                    return ApiResponse<int>.Fail("Something went wrong during registration");
                }
            }
            catch (Exception ex)
            {
                // 🔴 Exception handling
                return ApiResponse<int>.Fail( ex.Message);
            }

        }
    }
}
