using Escola.Aplicattion.Interfaces;
using Escola.Domain.Entities;
using Escola.Domain.Interfaces;

namespace Escola.Aplicattion.Services
{
    public class CursoService : ICursoService
    {
        private readonly ICursoRepository _cursoRepository;

        public CursoService(ICursoRepository cursoRepository)
        {
            _cursoRepository = cursoRepository;
        }

        public async Task<CursoGetDTO> AddAsync(CursoPostDTO cursoPostDTO)
        {
            var curso = new Curso
            {
                Nome = cursoPostDTO.Nome,
                Descricao = cursoPostDTO.Descricao
            };
            var createdCurso = await _cursoRepository.AddAsync(curso);
            return new CursoGetDTO
            {
                Id = createdCurso.Id,
                Nome = createdCurso.Nome,
                Descricao = createdCurso.Descricao
            };
        }

        public Task<CursoGetDTO> CreateAsync(CursoPostDTO cursoPostDTO)
        {
            return AddAsync(cursoPostDTO);
        }

        public async Task<CursoGetDTO> DeleteAsync(int id)
        {
            var deletedCurso = await _cursoRepository.DeleteAsync(id);
            if (deletedCurso == null)
            {
                return null;
            }

            return new CursoGetDTO
            {
                Id = deletedCurso.Id,
                Nome = deletedCurso.Nome,
                Descricao = deletedCurso.Descricao
            };
        }

        public async Task<List<CursoGetDTO>> GetAllAsync()
        {
            var cursos = await _cursoRepository.GetAllAsync();
            var curtoGetDTOs = new List<CursoGetDTO>();
            foreach (var curso in cursos)
            {
                curtoGetDTOs.Add(new CursoGetDTO
                {
                    Id = curso.Id,
                    Nome = curso.Nome,
                    Descricao = curso.Descricao
                });
            }
            return curtoGetDTOs;
        }

        public async Task<CursoGetDTO> GetByIdAsync(int id)
        {
            var curso = await _cursoRepository.GetByIdAsync(id);
            if (curso == null)
            {
                return null;
            }

            return new CursoGetDTO
            {
                Id = curso.Id,
                Nome = curso.Nome,
                Descricao = curso.Descricao
            };
        }

        public async Task<CursoGetDTO> UpdateAsync(CursoPutDTO cursoPutDTO)
        {
            var curso = new Curso
            {
                Id = cursoPutDTO.Id,
                Nome = cursoPutDTO.Nome,
                Descricao = cursoPutDTO.Descricao
            };
            var updatedCurso = await _cursoRepository.UpdateAsync(curso);
            if (updatedCurso == null)
            {
                return null;
            }
            return new CursoGetDTO
            {
                Id = updatedCurso.Id,
                Nome = updatedCurso.Nome,
                Descricao = updatedCurso.Descricao
            };
        }
    }
}
