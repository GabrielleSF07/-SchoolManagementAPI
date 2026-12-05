using Escola.Domain.Entities;

namespace Escola.Aplicattion.Interfaces
{
    public interface ICursoService
    {
        Task<CursoGetDTO> GetByIdAsync(int id);
        Task<List<CursoGetDTO>> GetAllAsync();
        Task<CursoGetDTO> CreateAsync(CursoPostDTO cursoPostDTO);
        Task<CursoGetDTO> UpdateAsync(CursoPutDTO cursoPutDTO);
        Task<CursoGetDTO> DeleteAsync(int id);
    }
}