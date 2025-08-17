using SitePsicologia.Entidades;
using SitePsicologia.Repositorio.Interfaces;

namespace SitePsicologia.CasosDeUso.Pacientes
{
    public class DesativarPaciente
    {
        public class DesativarPacienteRequest
        {
            public int Id { get; set; }
        }

        public class DesativarPacienteHandler
        {
            private readonly IPacienteRepositorio _context;

            public DesativarPacienteHandler(IPacienteRepositorio context)
            {
                _context = context;
            }

            public async Task<IResult> DesativarPaciente(DesativarPacienteRequest request)
            {
                Paciente paciente = await _context.BuscarPorIdAsync(request.Id);
                
                paciente.Ativo = false;

                await _context.AtualizarAsync(paciente);

                return Results.Ok();
            }
        }
    }
}
