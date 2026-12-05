using Escola.Domain.Entities;

namespace Escola.Aplicattion.Interfaces
{
    public interface ITurmaService
    {
        Task<TurmaGetDTO?> GetByIdAsync(int id);
        Task<List<TurmaGetDTO>> GetAllAsync();
        Task<TurmaGetDTO> CreateAsync(TurmaPostDTO turmaPostDTO);
        Task<TurmaGetDTO?> UpdateAsync(TurmaPutDTO turmaPutDTO);
        Task<TurmaGetDTO?> DeleteAsync(int id);
    }
}
