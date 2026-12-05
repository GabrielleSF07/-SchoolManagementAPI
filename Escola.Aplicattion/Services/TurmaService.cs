using Escola.Aplicattion.Interfaces;
using Escola.Domain.Entities;
using Escola.Domain.Interfaces;

namespace Escola.Aplicattion.Services
{
    public class TurmaService : ITurmaService
    {
        private readonly ITurmaRepository _turmaRepository;

        public TurmaService(ITurmaRepository turmaRepository)
        {
            _turmaRepository = turmaRepository;
        }

        public async Task<TurmaGetDTO> CreateAsync(TurmaPostDTO turmaPostDTO)
        {
            var turma = new Turma
            {
                Nome = turmaPostDTO.Nome,
                Descricao = turmaPostDTO.Descricao,
                CursoId = turmaPostDTO.CursoId
            };

            var createdTurma = await _turmaRepository.AddAsync(turma);
            return ToDTO(createdTurma);
        }

        public async Task<TurmaGetDTO?> DeleteAsync(int id)
        {
            var turma = await _turmaRepository.DeleteAsync(id);
            return turma is null ? null : ToDTO(turma);
        }

        public async Task<List<TurmaGetDTO>> GetAllAsync()
        {
            var entidades = await _turmaRepository.GetAllAsync();
            return entidades.Select(ToDTO).ToList();
        }

        public async Task<TurmaGetDTO?> GetByIdAsync(int id)
        {
            var turma = await _turmaRepository.GetByIdAsync(id);
            return turma is null ? null : ToDTO(turma);
        }

        public async Task<TurmaGetDTO?> UpdateAsync(TurmaPutDTO turmaPutDTO)
        {
            var turma = await _turmaRepository.GetByIdAsync(turmaPutDTO.Id);
            if (turma is null)
            {
                return null;
            }

            turma.Nome = turmaPutDTO.Nome;
            turma.Descricao = turmaPutDTO.Descricao;
            turma.CursoId = turmaPutDTO.CursoId;

            var updatedTurma = await _turmaRepository.UpdateAsync(turma);
            return updatedTurma is null ? null : ToDTO(updatedTurma);
        }

        private static TurmaGetDTO ToDTO(Turma turma)
        {
            return new TurmaGetDTO
            {
                Id = turma.Id,
                Nome = turma.Nome,
                Descricao = turma.Descricao,
                CursoId = turma.CursoId
            };
        }
    }
}
