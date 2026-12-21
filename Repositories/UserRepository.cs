using Microsoft.EntityFrameworkCore;
using agpsi_backend.Data;
using agpsi_backend.Models;

namespace agpsi_backend.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> BuscarPorNome(string nome) => await _context.Users.FirstOrDefaultAsync(u => u.Nome == nome);

    public async Task Adicionar(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }
}