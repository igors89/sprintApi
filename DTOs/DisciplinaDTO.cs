using System.ComponentModel.DataAnnotations;

namespace sprintApi.DTOs;

public class DisciplinaDTO
{
    [Required]
    public string Nome_materia { get; set; } = string.Empty;
    [Range(30,90)]
    public int Carga_horaria { get; set; }

}