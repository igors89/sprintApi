using System.ComponentModel.DataAnnotations;
using sprintApi.Models;

namespace sprintApi.DTOs;

public class NotaDTO
{
    [Range(0,10)]
    public float Nota_Unidade_1 { get; set; }
    [Range(0,10)]
    public float Nota_Unidade_2 { get; set; }
    [Range(0,10)]
    public float Nota_Unidade_3 { get; set; }
    public int? AlunoId { get; set; }
    public int? DisciplinaId { get; set; }
}