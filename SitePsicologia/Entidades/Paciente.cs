using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SitePsicologia.Entidades
{
    [Table("pacientes")]
    public class Paciente
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("nome")]
        [Required]
        public string Nome { get; set; }

        [Column("nascimento")]
        [Required]
        public DateTime Nascimento { get; set; }

        [Column("rg")]
        public string? Rg {  get; set; }

        [Column("cpf")]
        public string? Cpf { get; set; }

        [Column("menor")]
        [Required]
        public bool Menor {  get; set; }

        [Column("nome_pai")]
        public string? NomePai { get; set; }

        [Column("nome_mae")]
        public string? NomeMae { get; set; }

        [Column("endereco")]
        [Required]
        public string Endereco { get; set; }

        [Column("email")]
        public string? Email { get; set; }

        [Column("telefone")]
        [Required]
        public string Telefone { get; set; }

        [Column("telefone_contato")]
        public string? TelefoneContato { get; set; }

        [Column("terapia_anterior")]
        [Required]
        public bool TerapiaAnterior { get; set; }

        [Column("observacoes_terapia_anterior")]
        public string? ObservacoesTerapiaAnterior { get; set;}

        [Column("motivo_procura")]
        [Required(AllowEmptyStrings = false)]
        public string MotivoProcura { get; set; }

        [Column("ativo")]
        [Required]
        public bool Ativo { get; set; }

        //relacionamentos
        public List<Consulta> Consultas { get; set; } = new List<Consulta>();


        public Paciente() { }

        public Paciente(string nome, DateTime nascimento, string? rg, string? cpf, bool menor, string? nomePai, string? nomeMae,
            string endereco, string? email, string telefone, string? telefoneContato, bool terapiaAnterior, 
            string? observacoesTerapiaAnterior, string motivoProcura, bool ativo)
        {
            
            Nome = nome;
            Nascimento = nascimento;
            Rg = rg;
            Cpf = cpf;
            Menor = menor;
            NomePai = nomePai;
            NomeMae = nomeMae;
            Endereco = endereco;
            Email = email;
            Telefone = telefone;
            TelefoneContato = telefoneContato;
            TerapiaAnterior = terapiaAnterior;
            ObservacoesTerapiaAnterior = observacoesTerapiaAnterior;
            MotivoProcura = motivoProcura;
            Ativo = ativo;
            
        }
    }
}
