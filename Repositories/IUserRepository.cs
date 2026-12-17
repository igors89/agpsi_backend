using minhaapi.Models;

namespace minhaapi.Repositories;

public interface IUserRepository
{
     Task<User?> BuscarPorNome(string nome);
     Task Adicionar(User user);
}