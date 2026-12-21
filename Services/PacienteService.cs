using System.Data;
using agpsi_backend.DTOs;
using agpsi_backend.Models;
using agpsi_backend.Repositories;

namespace agpsi_backend.Services;

public class PacienteService : IPacienteService
{
    private readonly IPacienteRepository _repository;

    public PacienteService(IPacienteRepository repository)
    {
      _repository = repository;
    }
    
    public async Task<IEnumerable<Paciente>> Listar() => await _repository.Listar();

    public async Task Criar(PacienteDTO pacienteDTO)
    {
        var paciente = new Paciente
        {
            Nome = pacienteDTO.Nome,
            Contato = pacienteDTO.Contato,
            DataInicio = pacienteDTO.DataInicio
        };

        await _repository.Adicionar(paciente);
    }

    public async Task Atualizar(int id, PacienteDTO pacienteDTO)
    {
        var paciente = await _repository.Buscar(id);
        if (paciente == null)
            throw new Exception("Paciente não existe!");
        
        paciente.Nome = pacienteDTO.Nome;
        paciente.Contato = pacienteDTO.Contato;
        paciente.DataInicio = pacienteDTO.DataInicio;

        await _repository.Update(paciente);
    }

    public async Task Deletar(int id)
    {
        var paciente = await _repository.Buscar(id)
            ?? throw new KeyNotFoundException("Paciente não encontrado.");

        if (await _repository.TemAgendamentos(id))
            throw new ConstraintException("Não é possível excluir um paciente que possui agendamentos.");
        
        await _repository.Delete(paciente);
    }
}
