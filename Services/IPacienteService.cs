using agpsi_backend.DTOs;
using agpsi_backend.Models;

namespace agpsi_backend.Services;

public interface IPacienteService
{
    Task<IEnumerable<Paciente>> Listar();
    Task Criar(PacienteDTO pacienteDTO);
    Task Atualizar(int id, PacienteDTO pacienteDTO);
    Task Deletar(int id);
}
