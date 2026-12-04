using sprintApi.Models;

namespace sprintApi.Repositories;

public interface IDisciplinaRepository
{
    Task<IEnumerable<Disciplina>> ListarTodos();
    Task Adicionar(Disciplina disciplina);
    Task<Disciplina?> Buscar(int id);
    Task Atualizar(Disciplina disciplina);
    Task Remover(Disciplina disciplina);
}
