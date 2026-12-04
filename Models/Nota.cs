using System.ComponentModel.DataAnnotations;

namespace sprintApi.Models;

public class Nota
{
    public int Id { get; set; }
    [Range(0,10)]
    public float Nota_Unidade_1 { get; set; }
    [Range(0,10)]
    public float Nota_Unidade_2 { get; set; }
    [Range(0,10)]
    public float Nota_Unidade_3 { get; set; }
    public int? AlunoId { get; set; }
    public virtual Aluno Aluno { get; set; }
    public int? DisciplinaId { get; set; }
    public virtual Disciplina Disciplina { get; set; }

}
