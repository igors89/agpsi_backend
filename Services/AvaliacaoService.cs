using minhaapi.DTOs;
using minhaapi.Models;
using minhaapi.Repositories;

namespace minhaapi.Services;

public class AvaliacaoService : IAvaliacaoService
{
    private readonly IAvaliacaoRepository _repository;

    public AvaliacaoService(IAvaliacaoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Avaliacao>> Listar() => await _repository.Listar();

    public async Task Criar(AvaliacaoDTO avaliacaoDTO)
    {
        var avaliacao = new Avaliacao
        {
            Nome = avaliacaoDTO.Nome,
            Nota = avaliacaoDTO.Nota,
            Review = avaliacaoDTO.Review
        };

        await _repository.Adicionar(avaliacao);
    }

    public async Task Atualizar(int id, AvaliacaoDTO avaliacaoDTO)
    {
        var avaliacao = await _repository.Buscar(id);
        if (avaliacao == null)
            throw new Exception("Avaliacao não existe!");
        
        avaliacao.Nome = avaliacaoDTO.Nome;
        avaliacao.Nota = avaliacaoDTO.Nota;
        avaliacao.Review = avaliacaoDTO.Review;

        await _repository.Update(avaliacao);
    }

    public async Task Deletar(int id)
    {
        var avaliacao = await _repository.Buscar(id);
        if (avaliacao == null)
            throw new Exception("Avaliacao não existe!");
        
        await _repository.Delete(avaliacao);
    }
}