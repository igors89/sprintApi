using sprintApi.DTOs;
using sprintApi.Models;
using sprintApi.Repositories;

namespace sprintApi.Services;

public class ProfessorService : IProfessorService
{
    private readonly IProfessorRepository _repository;

    public ProfessorService(IProfessorRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Professor>> ListarTodos() => await _repository.ListarTodos();

    public async Task Criar(ProfessorDTO professorDTO)
    {
        var professor = new Professor
        {
            Nome = professorDTO.Nome,
            CPF = professorDTO.CPF,
            DataNascimento = professorDTO.DataNascimento,
            Matricula = professorDTO.Matricula,
            Salario = professorDTO.Salario
        };

        await _repository.Adicionar(professor);
    }
    public async Task Atualizar(int id, ProfessorDTO professorDTO)
    {
        var professor = await _repository.Buscar(id);
        if(professor == null)
            throw new Exception("Aluno não encontrado!");

        professor.Nome = professorDTO.Nome;
        professor.CPF = professorDTO.CPF;
        professor.Matricula = professorDTO.Matricula;
        professor.DataNascimento = professorDTO.DataNascimento;
        professor.Salario = professorDTO.Salario;
        
        await _repository.Atualizar(professor);
    }


    public async Task Deletar(int id)
    {
        var professor = await _repository.Buscar(id);
        if(professor == null)
            throw new Exception("Aluno não encontrado!");

        await _repository.Remover(professor);
    }
}