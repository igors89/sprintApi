using System.ComponentModel.DataAnnotations;

namespace sprintApi.Models;

public class Professor : Pessoa
{
    public int Id { get; set; }
    [Range(2000, 40000)]
    public decimal Salario { get; set; }
    [Required]
    public string Matricula { get; set; } = string.Empty;
    [Required]
    public string Especialidade { get; set; } = string.Empty;

}