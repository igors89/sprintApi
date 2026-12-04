using sprintApi.Models;

namespace sprintApi.Repositories;

public interface ITurmaRepository
{
  Task<IEnumerable<Turma>> Listar();
  Task Adicionar(Turma turma);
  Task Atualizar(Turma turma);
  Task<Turma?> Buscar(int id);
}
