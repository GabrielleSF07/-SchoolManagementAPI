using Escola.Aplicattion.Interfaces;
using Escola.Domain.Entities;
using Escola.Domain.Interfaces;

namespace Escola.Aplicattion.Services
{
    public class NotaService : INotaService
    {
        private readonly INotaRepository _notaRepository;

        public NotaService(INotaRepository notaRepository)
        {
            _notaRepository = notaRepository;
        }

        public async Task<NotaGetDTO> CreateAsync(NotaPostDTO notaPostDTO)
        {
            var nota = new Nota
            {
                MatriculaId = notaPostDTO.MatriculaId,
                ValorNota = notaPostDTO.ValorNota,
                Aprovado = notaPostDTO.Aprovado,
                DataNota = notaPostDTO.DataNota
            };

            var createdNota = await _notaRepository.AddAsync(nota);
            return ToDTO(createdNota);
        }

        public async Task<NotaGetDTO?> DeleteAsync(int id)
        {
            var nota = await _notaRepository.DeleteAsync(id);
            return nota is null ? null : ToDTO(nota);
        }

        public async Task<List<NotaGetDTO>> GetAllAsync()
        {
            var entidades = await _notaRepository.GetAllAsync();
            return entidades.Select(ToDTO).ToList();
        }

        public async Task<NotaGetDTO?> GetByIdAsync(int id)
        {
            var nota = await _notaRepository.GetByIdAsync(id);
            return nota is null ? null : ToDTO(nota);
        }

        public async Task<NotaGetDTO?> UpdateAsync(NotaPutDTO notaPutDTO)
        {
            var nota = await _notaRepository.GetByIdAsync(notaPutDTO.Id);
            if (nota is null)
            {
                return null;
            }

            nota.MatriculaId = notaPutDTO.MatriculaId;
            nota.ValorNota = notaPutDTO.ValorNota;
            nota.Aprovado = notaPutDTO.Aprovado;
            nota.DataNota = notaPutDTO.DataNota;

            var updatedNota = await _notaRepository.UpdateAsync(nota);
            return updatedNota is null ? null : ToDTO(updatedNota);
        }

        private static NotaGetDTO ToDTO(Nota nota)
        {
            return new NotaGetDTO
            {
                Id = nota.Id,
                MatriculaId = nota.MatriculaId,
                ValorNota = nota.ValorNota,
                Aprovado = nota.Aprovado,
                DataNota = nota.DataNota
            };
        }
    }
}
