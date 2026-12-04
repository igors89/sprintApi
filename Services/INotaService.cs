using sprintApi.DTOs;
using sprintApi.Models;

namespace sprintApi.Services;

public interface INotaService
{
     Task<IEnumerable<Nota>> ListarTodos();
     Task Criar(NotaDTO notaDTO);
     Task Atualizar(int id, NotaDTO notaDTO);
     Task Deletar(int id);
}