using System.ComponentModel.DataAnnotations;

namespace HelpDeskMvc.Models
{
    public class Chamado
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Digite o título do chamado.")]
        [StringLength(120, ErrorMessage = "O título deve ter no máximo 120 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descreva o problema.")]
        [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
        public string Descricao { get; set; } = string.Empty;

        [Range(100, 599, ErrorMessage = "Informe um código HTTP válido.")]
        public int StatusCode { get; set; } = 200;

        [Required(ErrorMessage = "Informe o status do chamado.")]
        public string Status { get; set; } = "Aberto";

        public DateTime DataAbertura { get; set; } = DateTime.Now;

        public DateTime? DataFechamento { get; set; }

        [StringLength(1000, ErrorMessage = "Os detalhes devem ter no máximo 1000 caracteres.")]
        public string? Detalhes { get; set; }
    }

    public class ChamadoViewModel
    {
        public string? Detalhes { get; set; }
    }
}