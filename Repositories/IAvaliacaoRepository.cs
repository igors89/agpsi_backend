using minhaapi.Models;

namespace minhaapi.Repositories;

public interface IAvaliacaoRepository
{
    Task<IEnumerable<Avaliacao>> Listar();
    Task Adicionar (Avaliacao avaliacao); // Regra para criar novos registros de livros
    Task<Avaliacao?> Buscar(int id);
    Task Update(Avaliacao avaliacao);
    Task Delete(Avaliacao avaliacao);
}