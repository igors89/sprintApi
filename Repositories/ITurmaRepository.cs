using sprintApi.Models;

namespace sprintApi.Repositories;

public interface ITurmaRepository
{
  Task<IEnumerable<Turma>> Listar();
  Task<Turma?> Buscar(int id);
}
