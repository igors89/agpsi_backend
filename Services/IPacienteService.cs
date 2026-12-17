using minhaapi.DTOs;
using minhaapi.Models;

namespace minhaapi.Services;

public interface IPacienteService
{
    Task<IEnumerable<Paciente>> Listar();
    Task Criar(PacienteDTO pacienteDTO);
    Task Atualizar(int id, PacienteDTO pacienteDTO);
    Task Deletar(int id);
}
