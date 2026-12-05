using System.ComponentModel.DataAnnotations;

namespace Escola.Domain.Entities
{
    public class NotaPutDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "O campo Id deve ser maior que zero.")]
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "O campo MatriculaId deve ser maior que zero.")]
        public int MatriculaId { get; set; }

        public decimal ValorNota { get; set; }

        public bool Aprovado { get; set; }

        public DateTime DataNota { get; set; }
    }
}
