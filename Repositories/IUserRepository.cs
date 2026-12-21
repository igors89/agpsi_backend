using agpsi_backend.Models;

namespace agpsi_backend.Repositories;

public interface IUserRepository
{
     Task<User?> BuscarPorNome(string nome);
     Task Adicionar(User user);
}