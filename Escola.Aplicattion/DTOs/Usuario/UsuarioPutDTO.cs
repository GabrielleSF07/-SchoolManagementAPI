using System.ComponentModel.DataAnnotations;

namespace Escola.Domain.Entities
{
    public class UsuarioPutDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "O campo Id deve ser maior que zero.")]
        public int Id { get; set; }

        [Required(ErrorMessage = "O campo Nome é obrigatório.")]
        [MaxLength(100, ErrorMessage = "O campo Nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O campo Email é obrigatório.")]
        [MaxLength(100, ErrorMessage = "O campo Email deve ter no máximo 100 caracteres.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O campo Perfil é obrigatório.")]
        [MaxLength(50, ErrorMessage = "O campo Perfil deve ter no máximo 50 caracteres.")]
        public string Perfil { get; set; } = string.Empty;

        public string? Senha { get; set; }
    }
}
