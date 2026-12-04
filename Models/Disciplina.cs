using System.ComponentModel.DataAnnotations;

namespace sprintApi.Models;

public class Disciplina
{
    public int Id { get; set; }
    [Required]
    public string Nome_materia { get; set; } = string.Empty;
    [Range(30,90)]
    public int Carga_horaria { get; set; }

}