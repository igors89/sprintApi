using System.ComponentModel.DataAnnotations;
using sprintApi.Models;

namespace sprintApi.DTOs;

public class TurmaDTO
{
    [Range(7,21)]
    public int Horario { get; set; }
    [Required]
    public int? ProfessorId { get; set; }
    [Required]
    public int? DisciplinaId { get; set; }
}