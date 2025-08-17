using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SitePsicologia.Entidades
{
    [Table("consultas")]
    public class Consulta
    {
        //propriedades
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Required]
        public int Id { get; set; }

        [Column("paciente_id")]
        [Required]
        public int PacienteId { get; set; }

        [Column("data_consulta")]
        [Required]
        public DateTime DataConsulta { get; set; }

        [Column("data_anotacao")]
        [Required]
        public DateTime DataAnotacao { get; set; }

        [Column("anotacao")]
        [Required]
        public string Anotacoes { get; set; }



        //relacionamentos de navegação
        [Required]
        [ForeignKey("PacienteId")]
        public Paciente Paciente { get; set; }

        public Consulta() { }

        public Consulta(int pacienteId, DateTime dataConsulta, DateTime dataAnotacao, string anotacoes)
        {
            PacienteId = pacienteId;
            DataConsulta = dataConsulta;
            DataAnotacao = dataAnotacao;
            Anotacoes = anotacoes;
        }
    }
}
