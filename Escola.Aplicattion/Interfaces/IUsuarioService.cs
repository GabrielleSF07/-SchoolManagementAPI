using Escola.Domain.Entities;

namespace Escola.Aplicattion.Interfaces
{
    public interface IUsuarioService
    {
        Task<UsuarioGetDTO?> GetByIdAsync(int id);
        Task<List<UsuarioGetDTO>> GetAllAsync();
        Task<UsuarioGetDTO> CreateAsync(UsuarioPostDTO usuarioPostDTO);
        Task<UsuarioGetDTO?> UpdateAsync(UsuarioPutDTO usuarioPutDTO);
        Task<UsuarioGetDTO?> DeleteAsync(int id);
    }
}
