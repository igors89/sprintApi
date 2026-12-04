namespace sprintApi.Models;

public abstract class Pessoa
{
        public string Nome { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public string DataNascimento { get; set; } = string.Empty;
}