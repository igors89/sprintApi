using System.ComponentModel.DataAnnotations;

namespace sprintApi.Models;

public class Aluno : Pessoa
{
    public int Id { get; set; }
    [Required(ErrorMessage = "É obrigatório informar uma matrícula!")]
    [StringLength(5,ErrorMessage = "O tamanho da matrícula deve ser de 5 caracteres!")]
    public string Matricula { get; set; } = string.Empty;

}