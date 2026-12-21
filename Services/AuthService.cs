using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using agpsi_backend.DTOs;
using agpsi_backend.Models;
using agpsi_backend.Repositories;

namespace agpsi_backend.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _repository;
    private readonly IConfiguration _configuration;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public AuthService(IUserRepository repository, IConfiguration configuration)
    {
        _repository = repository;
        _configuration = configuration;
    }

    public async Task Registrar (LoginDTO dto)
    {
        var existente = await _repository.BuscarPorNome(dto.Nome);

        if(existente != null)
        {
            throw new Exception("Esse nome de usuario já existe");
        }

        var novoUsuario = new User
        {
            Nome = dto.Nome,
            Email = dto.Email
        };

        novoUsuario.Senha = _passwordHasher.HashPassword(novoUsuario, dto.Senha);

        await _repository.Adicionar(novoUsuario);

    }

    public async Task<string> Login(LoginDTO dto)
    {
        var usuario = await _repository.BuscarPorNome(dto.Nome);
        if (usuario == null)
        throw new UnauthorizedAccessException("Usuário ou senha não existe ou inválidos");

        var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.Senha, dto.Senha);
        
        if (resultado == PasswordVerificationResult.Failed)
        throw new UnauthorizedAccessException("Senha inválida");

        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Email, usuario.Email),
            }),

            Expires = DateTime.UtcNow.AddHours(2),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),
            SecurityAlgorithms.HmacSha256Signature),
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"]
        };
        
        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(token);
    }
}