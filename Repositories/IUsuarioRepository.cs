using sprintApi.Models;

namespace sprintApi.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> BuscarPorNome(string nomeUsuario);
    Task Adicionar(Usuario usuario);
}