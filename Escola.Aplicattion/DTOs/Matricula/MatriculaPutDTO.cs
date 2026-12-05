using System.ComponentModel.DataAnnotations;

namespace Escola.Domain.Entities
{
    public class MatriculaPutDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "O campo Id deve ser maior que zero.")]
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "O campo UsuarioId deve ser maior que zero.")]
        public int UsuarioId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "O campo TurmaId deve ser maior que zero.")]
        public int TurmaId { get; set; }

        public DateTime DataMatricula { get; set; }

        public DateTime DataExpiracao { get; set; }

        public bool Ativa { get; set; }
    }
}
