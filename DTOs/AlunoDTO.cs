using System.ComponentModel.DataAnnotations;

namespace sprintApi.DTOs;

public class AlunoDTO
{
    [Required]
    public string Nome { get; set; } = string.Empty;
    [Required]
    public string Matricula { get; set; } = string.Empty;
    [Required]
    public string CPF { get; set; } = string.Empty;
    [Required]
    public string DataNascimento { get; set; } = string.Empty;
}