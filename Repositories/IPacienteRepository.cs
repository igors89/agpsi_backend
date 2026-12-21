using agpsi_backend.Models;

namespace agpsi_backend.Repositories;

public interface IPacienteRepository
{
  Task<IEnumerable<Paciente>> Listar();
  Task Adicionar(Paciente paciente);
  Task<Paciente?> Buscar(int id);
  Task Update(Paciente paciente);
  Task<bool> TemAgendamentos(int id);
  Task Delete(Paciente paciente);
}
