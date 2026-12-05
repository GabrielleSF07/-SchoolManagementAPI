using Escola.Domain.Entities;

namespace Escola.Aplicattion.Interfaces
{
    public interface IMatriculaService
    {
        Task<MatriculaGetDTO?> GetByIdAsync(int id);
        Task<List<MatriculaGetDTO>> GetAllAsync();
        Task<MatriculaGetDTO> CreateAsync(MatriculaPostDTO matriculaPostDTO);
        Task<MatriculaGetDTO?> UpdateAsync(MatriculaPutDTO matriculaPutDTO);
        Task<MatriculaGetDTO?> DeleteAsync(int id);
    }
}
