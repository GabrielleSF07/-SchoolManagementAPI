using Escola.Domain.Entities;

namespace Escola.Aplicattion.Interfaces
{
    public interface INotaService
    {
        Task<NotaGetDTO?> GetByIdAsync(int id);
        Task<List<NotaGetDTO>> GetAllAsync();
        Task<NotaGetDTO> CreateAsync(NotaPostDTO notaPostDTO);
        Task<NotaGetDTO?> UpdateAsync(NotaPutDTO notaPutDTO);
        Task<NotaGetDTO?> DeleteAsync(int id);
    }
}
