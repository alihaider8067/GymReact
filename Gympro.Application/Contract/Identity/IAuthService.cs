
using Gympro.Application.Models;

namespace Gympro.Application.Contract.Identity;

public interface IAuthService
{
    Task<LoginResponse> Login(LoginRequest request);
    Task<RegisterResponse> Register(RegisterRequest request);

}
