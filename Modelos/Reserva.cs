using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Reunioes.Modelos
{
    public class Reserva
    {
        [Key]
        public Guid Id { get; private set; } = Guid.NewGuid();

        [Required(ErrorMessage = "A sala é obrigatória.")]
        public Guid? SalaId { get; set; }

        [Required(ErrorMessage = "O início da reserva é obrigatório.")]
        public DateTime? HorarioInicio { get; set; }

        [Required(ErrorMessage = "O fim da reserva é obrigatório.")]
        public DateTime? HorarioFim { get; set; }

        public DateTime CriadaEm { get; private set; } = DateTime.Now;

        public bool Cancelada { get; private set; }

        public void MarcarComoCancelada()
        {
            Cancelada = true;
        }

        [JsonIgnore]
        public Sala? Sala { get; set; }
    }
}



