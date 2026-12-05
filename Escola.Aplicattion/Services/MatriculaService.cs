using Escola.Aplicattion.Interfaces;
using Escola.Domain.Entities;
using Escola.Domain.Interfaces;

namespace Escola.Aplicattion.Services
{
    public class MatriculaService : IMatriculaService
    {
        private readonly IMatriculaRepository _matriculaRepository;

        public MatriculaService(IMatriculaRepository matriculaRepository)
        {
            _matriculaRepository = matriculaRepository;
        }

        public async Task<MatriculaGetDTO> CreateAsync(MatriculaPostDTO matriculaPostDTO)
        {
            var matricula = new Matricula
            {
                UsuarioId = matriculaPostDTO.UsuarioId,
                TurmaId = matriculaPostDTO.TurmaId,
                DataMatricula = matriculaPostDTO.DataMatricula,
                DataExpiracao = matriculaPostDTO.DataExpiracao,
                Ativa = matriculaPostDTO.Ativa
            };

            var createdMatricula = await _matriculaRepository.AddAsync(matricula);
            return ToDTO(createdMatricula);
        }

        public async Task<MatriculaGetDTO?> DeleteAsync(int id)
        {
            var matricula = await _matriculaRepository.DeleteAsync(id);
            return matricula is null ? null : ToDTO(matricula);
        }

        public async Task<List<MatriculaGetDTO>> GetAllAsync()
        {
            var entidades = await _matriculaRepository.GetAllAsync();
            return entidades.Select(ToDTO).ToList();
        }

        public async Task<MatriculaGetDTO?> GetByIdAsync(int id)
        {
            var matricula = await _matriculaRepository.GetByIdAsync(id);
            return matricula is null ? null : ToDTO(matricula);
        }

        public async Task<MatriculaGetDTO?> UpdateAsync(MatriculaPutDTO matriculaPutDTO)
        {
            var matricula = await _matriculaRepository.GetByIdAsync(matriculaPutDTO.Id);
            if (matricula is null)
            {
                return null;
            }

            matricula.UsuarioId = matriculaPutDTO.UsuarioId;
            matricula.TurmaId = matriculaPutDTO.TurmaId;
            matricula.DataMatricula = matriculaPutDTO.DataMatricula;
            matricula.DataExpiracao = matriculaPutDTO.DataExpiracao;
            matricula.Ativa = matriculaPutDTO.Ativa;

            var updatedMatricula = await _matriculaRepository.UpdateAsync(matricula);
            return updatedMatricula is null ? null : ToDTO(updatedMatricula);
        }

        private static MatriculaGetDTO ToDTO(Matricula matricula)
        {
            return new MatriculaGetDTO
            {
                Id = matricula.Id,
                UsuarioId = matricula.UsuarioId,
                TurmaId = matricula.TurmaId,
                DataMatricula = matricula.DataMatricula,
                DataExpiracao = matricula.DataExpiracao,
                Ativa = matricula.Ativa
            };
        }
    }
}
