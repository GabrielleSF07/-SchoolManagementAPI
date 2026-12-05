using System.Security.Cryptography;
using Escola.Aplicattion.Interfaces;
using Escola.Domain.Entities;
using Escola.Domain.Interfaces;

namespace Escola.Aplicattion.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<UsuarioGetDTO> CreateAsync(UsuarioPostDTO usuarioPostDTO)
        {
            var usuario = new Usuario
            {
                Nome = usuarioPostDTO.Nome,
                Email = usuarioPostDTO.Email,
                Perfil = usuarioPostDTO.Perfil
            };
            DefinirSenha(usuario, usuarioPostDTO.Senha);

            var createdUsuario = await _usuarioRepository.AddAsync(usuario);
            return ToDTO(createdUsuario);
        }

        public async Task<UsuarioGetDTO?> DeleteAsync(int id)
        {
            var usuario = await _usuarioRepository.DeleteAsync(id);
            return usuario is null ? null : ToDTO(usuario);
        }

        public async Task<List<UsuarioGetDTO>> GetAllAsync()
        {
            var entidades = await _usuarioRepository.GetAllAsync();
            return entidades.Select(ToDTO).ToList();
        }

        public async Task<UsuarioGetDTO?> GetByIdAsync(int id)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id);
            return usuario is null ? null : ToDTO(usuario);
        }

        public async Task<UsuarioGetDTO?> UpdateAsync(UsuarioPutDTO usuarioPutDTO)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(usuarioPutDTO.Id);
            if (usuario is null)
            {
                return null;
            }

            usuario.Nome = usuarioPutDTO.Nome;
            usuario.Email = usuarioPutDTO.Email;
            usuario.Perfil = usuarioPutDTO.Perfil;
            if (usuarioPutDTO.Senha is not null)
            {
                DefinirSenha(usuario, usuarioPutDTO.Senha);
            }

            var updatedUsuario = await _usuarioRepository.UpdateAsync(usuario);
            return updatedUsuario is null ? null : ToDTO(updatedUsuario);
        }

        private static UsuarioGetDTO ToDTO(Usuario usuario)
        {
            return new UsuarioGetDTO
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Perfil = usuario.Perfil
            };
        }

        private static void DefinirSenha(Usuario usuario, string senha)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(senha);

            usuario.PasswordSalt = RandomNumberGenerator.GetBytes(16);
            usuario.PasswordHash = Rfc2898DeriveBytes.Pbkdf2(
                senha, usuario.PasswordSalt, 600_000, HashAlgorithmName.SHA256, 32);
        }
    }
}
