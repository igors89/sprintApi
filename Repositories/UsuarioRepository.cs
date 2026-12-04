using Microsoft.EntityFrameworkCore;
using sprintApi.Data;
using sprintApi.Models;

namespace sprintApi.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> BuscarPorNome(string nomeUsuario)
    {
        return await _context.Usuarios.FirstOrDefaultAsync(usu => usu.NomeUsuario == nomeUsuario);
    }

    public async Task Adicionar(Usuario usuario)
    {
        await _context.Usuarios.AddAsync(usuario);
        await _context.SaveChangesAsync();
    }

}