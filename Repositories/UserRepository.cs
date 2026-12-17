using Microsoft.EntityFrameworkCore;
using minhaapi.Data;
using minhaapi.Models;

namespace minhaapi.Repositories;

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