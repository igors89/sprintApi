using sprintApi.DTOs;
using sprintApi.Models;
using sprintApi.Repositories;

namespace sprintApi.Services;

public class AlunoService : IAlunoService
{
    private readonly IAlunoRepository _repository;

    public AlunoService(IAlunoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Aluno>> ListarTodos() => await _repository.ListarTodos();

    public async Task Criar(AlunoDTO alunoDTO)
    {
        var aluno = new Aluno
        {
            Nome = alunoDTO.Nome,
            CPF = alunoDTO.CPF,
            Matricula = alunoDTO.Matricula,
            DataNascimento = alunoDTO.DataNascimento
        };

        await _repository.Adicionar(aluno);
    }

    public async Task Atualizar(int id, AlunoDTO alunoDTO)
    {
        var aluno = await _repository.Buscar(id);
        if(aluno == null)
            throw new Exception("Aluno não encontrado!");

        aluno.Nome = alunoDTO.Nome;
        aluno.CPF = alunoDTO.CPF;
        aluno.Matricula = alunoDTO.Matricula;
        aluno.DataNascimento = alunoDTO.DataNascimento;
        
        await _repository.Atualizar(aluno);
    }

    public async Task Deletar(int id)
    {
        var aluno = await _repository.Buscar(id);
        if(aluno == null)
            throw new Exception("Aluno não encontrado!");

        await _repository.Remover(aluno);
    }

}