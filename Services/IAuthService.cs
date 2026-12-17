using minhaapi.DTOs;

namespace minhaapi.Services;

public interface IAuthService
{
    Task Registrar(LoginDTO dto);
    Task<string> Login(LoginDTO dto);
}