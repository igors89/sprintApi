using Microsoft.EntityFrameworkCore;
using sprintApi.Models;

namespace sprintApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts)
    {
        
    }

    public DbSet<Aluno> Alunos { get; set; }
    public DbSet<Professor> Professores { get; set; }
    public DbSet<Disciplina> Disciplinas { get; set; }
    public DbSet<Turma> Turmas { get; set; }
    public DbSet<Nota> Notas { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
}