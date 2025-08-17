using SitePsicologia.Entidades;
using SitePsicologia.Repositorio.Interfaces;

namespace SitePsicologia.CasosDeUso.Pacientes
{
    public class AtualizarPaciente
    {
        public class AtualizarPacienteRequest
        {
            public int PacienteId { get; set; }
            public string Nome { get; set; }
            public string Rg {  get; set; }
            public string Cpf { get; set; }
            public DateTime Nascimento { get; set; }
            public bool Menor { get; set; }
            public string? NomePai { get; set; }
            public string? NomeMae { get; set; }
            public string Endereco { get; set; }
            public string? Email { get; set; }
            public string? Telefone { get; set; }
            public string? TelefoneContato { get; set; }
            public bool TerapiaAnterior { get; set; }
            public string? ObservacoesTerapiaAnterior { get; set; }
            public string MotivoProcura { get; set; }
            public bool Ativo { get; set; }
        }

        public class AtualizarPacienteHandler
        {
            private readonly IPacienteRepositorio _context;

            public AtualizarPacienteHandler(IPacienteRepositorio context)
            {
                _context = context;
            }

            public async Task<IResult> AtualizarPaciente(AtualizarPacienteRequest request)
            {
                Paciente paciente = await _context.BuscarPorIdAsync(request.PacienteId);

                paciente.Nome = request.Nome;
                paciente.Nascimento = request.Nascimento;
                paciente.Rg = request.Rg;
                paciente.Cpf = request.Cpf;
                paciente.Menor = request.Menor;
                paciente.NomePai = request.NomePai;
                paciente.NomeMae = request.NomeMae;
                paciente.Endereco = request.Endereco;
                paciente.Email = request.Email;
                paciente.Telefone = request.Telefone;
                paciente.TelefoneContato = request.TelefoneContato;
                paciente.TerapiaAnterior = request.TerapiaAnterior;
                paciente.ObservacoesTerapiaAnterior = request.ObservacoesTerapiaAnterior;
                paciente.MotivoProcura = request.MotivoProcura;
                paciente.Ativo = request.Ativo;

                _context.Atualizar(paciente);

                return Results.Ok();
            }
        }
    }
}
