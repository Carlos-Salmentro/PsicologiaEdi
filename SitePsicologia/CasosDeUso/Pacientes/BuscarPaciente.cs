using Microsoft.AspNetCore.Http.HttpResults;
using SitePsicologia.Entidades;
using SitePsicologia.Repositorio.Interfaces;

namespace SitePsicologia.CasosDeUso.Pacientes
{
    public class BuscarPaciente
    {
        public class BuscarPacienteRequest
        {
            public int? Id { get; set; }
            public DateTime? Nascimento { get; set; }
            public string? Nome { get; set; }
            public string? Rg { get; set; }
            public string? Cpf { get; set; }
            public bool? Menor { get; set; }
            public bool? Ativo { get; set; }
        }

        public class BuscarPacienteHandler
        {
            private readonly IPacienteRepositorio _context;

            public BuscarPacienteHandler(IPacienteRepositorio context)
            {
                _context = context;
            }

            public async Task<BuscarPacienteResponse> BuscarPaciente(BuscarPacienteRequest request)
            {
                BuscarPacienteResponse response = new BuscarPacienteResponse();
                response.ListaPacientes.AddRange(await _context.BuscaGeral(request));

                return response;
            }
        }

        public class BuscarPacienteResponse
        {
            public List<Paciente> ListaPacientes { get; set; } = new List<Paciente>();

            public BuscarPacienteResponse() { }
        }
    }
}
