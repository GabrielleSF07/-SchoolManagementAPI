namespace Escola.Domain.Entities
{
    public class TurmaGetDTO
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public int CursoId { get; set; }
    }
}
