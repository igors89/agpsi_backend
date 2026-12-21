using agpsi_backend.DTOs;

namespace agpsi_backend.Services;

public interface IAuthService
{
    Task Registrar(LoginDTO dto);
    Task<string> Login(LoginDTO dto);
}