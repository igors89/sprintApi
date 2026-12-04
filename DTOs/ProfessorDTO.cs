using System.ComponentModel.DataAnnotations;

namespace sprintApi.DTOs
{
    public class ProfessorDTO
    {
        [Required]
        public string Nome { get; set; } = string.Empty;
        [Required]
        public string CPF { get; set; } = string.Empty;
        [Required]
        public string DataNascimento { get; set; } = string.Empty;
        [Required]
        public string Matricula { get; set; } = string.Empty;
        [Required]
        public decimal Salario { get; set; }
    }
}