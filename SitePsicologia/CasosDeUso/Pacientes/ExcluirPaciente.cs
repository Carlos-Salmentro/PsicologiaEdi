using SitePsicologia.Entidades;
using SitePsicologia.Repositorio.Interfaces;

namespace SitePsicologia.CasosDeUso.Pacientes
{
    public class ExcluirPaciente
    {
        public class ExcluirPacienteRequest
        {
            public int PacienteId { get; set; }
        }

        public class ExcluirPacienteHandler
        {
            private readonly IPacienteRepositorio _pacienteContext;
            
            public ExcluirPacienteHandler(IPacienteRepositorio pacienteContext, IConsultaRepositorio consultaRepositorio)
            {
                _pacienteContext = pacienteContext;
                
            }

            public async Task<IResult> ExcluirPaciente(ExcluirPacienteRequest request)
            {
                if (request.PacienteId == null || request.PacienteId < 1)
                {
                    throw new ArgumentNullException("Informe o paciente para ser excluido");
                }

                Task<Paciente> tarefa = _pacienteContext.BuscarPorIdAsync(request.PacienteId);
                Paciente paciente = await tarefa;

                _pacienteContext.Excluir(paciente);

                return Results.Ok();
            }

        }
    }
}
