using System.ComponentModel.DataAnnotations;

namespace sprintApi.Models;

public class Turma
{
    public int Id { get; set; }
    [Range(7,21)]
    public int Horario { get; set; }
    [Required]
    public int? ProfessorId { get; set; }
    [Required]
    public virtual Professor Professor { get; set; }
    [Required]
    public int? DisciplinaId { get; set; }
    [Required]
    public virtual Disciplina Disciplina { get; set; }
}