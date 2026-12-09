using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Reunioes.Modelos
{
    public class Sala
    {
        [Key]
        public Guid Id { get; private set; } = Guid.NewGuid();

        [Required(ErrorMessage = "O nome da sala é obrigatório.")]
        [StringLength(120, ErrorMessage = "O nome deve ter no máximo 120 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O andar é obrigatório.")]
        [Range(0, int.MaxValue, ErrorMessage = "O andar não pode ser negativo.")]
        public int? Andar { get; set; }

        [Required(ErrorMessage = "A quantidade de assentos é obrigatória.")]
        [Range(1, int.MaxValue, ErrorMessage = "A sala precisa ter pelo menos um assento.")]
        public int? QuantidadeAssentos { get; set; }

        [NotMapped]
        public decimal HorasLivres { get; internal set; }

        [JsonIgnore]
        public List<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}


