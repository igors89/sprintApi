using sprintApi.DTOs;

namespace sprintApi.Services;

public interface IAuthService
{
    Task Registrar(LoginDTO dto);
    Task<string> Login(LoginDTO dTO);
}