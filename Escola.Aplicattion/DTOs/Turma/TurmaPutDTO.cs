using System.ComponentModel.DataAnnotations;

namespace Escola.Domain.Entities
{
    public class TurmaPutDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "O campo Id deve ser maior que zero.")]
        public int Id { get; set; }

        [Required(ErrorMessage = "O campo Nome é obrigatório.")]
        [MaxLength(50, ErrorMessage = "O campo Nome deve ter no máximo 50 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O campo Descricao é obrigatório.")]
        [MaxLength(150, ErrorMessage = "O campo Descricao deve ter no máximo 150 caracteres.")]
        public string Descricao { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "O campo CursoId deve ser maior que zero.")]
        public int CursoId { get; set; }
    }
}
