using sprintApi.Models;

namespace sprintApi.Repositories;

public interface IProfessorRepository
{
    Task<IEnumerable<Professor>> ListarTodos();
    Task Adicionar(Professor professor);
    Task<Professor?> Buscar(int id);
    Task Atualizar(Professor professor);
    Task Remover(Professor professor);
}