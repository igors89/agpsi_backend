using minhaapi.Models;

namespace minhaapi.Repositories;

public interface IPacienteRepository
{
  Task<IEnumerable<Paciente>> Listar();
  Task Adicionar(Paciente paciente);
  Task<Paciente?> Buscar(int id);
  Task Update(Paciente paciente);
  Task Delete(Paciente paciente);
}
