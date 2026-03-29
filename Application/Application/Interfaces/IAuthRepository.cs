using Application.Application.DTOs.Auth;
using Application.Domain.Entities;

namespace Application.Application.Interfaces
{
    public interface IAuthRepository
    {
        Task<int> Register(RegisterRequest request);
        Task<User> Login(string username);
    }
}
