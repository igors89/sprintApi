using sprintApi.Models;

namespace sprintApi.Repositories;

public interface INotaRepository
{
    Task<IEnumerable<Nota>> ListarTodos();
    Task Adicionar(Nota nota);
    Task Atualizar(Nota nota);
}