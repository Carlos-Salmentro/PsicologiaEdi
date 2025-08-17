using SitePsicologia.Entidades;
using SitePsicologia.Repositorio.Interfaces;

namespace SitePsicologia.CasosDeUso.Consultas
{
    public class ExcluirTodasConsultas
    {
        public class ExcluirConsultaRequest
        {
            public List<int> Id { get; set; } = new List<int>();
        }

        public class ExcluirConsultaHandler
        {
            private readonly IConsultaRepositorio _consultaReposiitorio;

            public ExcluirConsultaHandler(IConsultaRepositorio consultaReposiitorio)
            {
                _consultaReposiitorio = consultaReposiitorio;
            }

            public async Task<IResult> ExcluirTodasConsultas(ExcluirConsultaRequest request)
            {
                List<Consulta> consultas = new List<Consulta>();

                foreach (int x in request.Id)
                {
                    consultas.Add(await _consultaReposiitorio.BuscarPorIdAsync(x));
                }

                _consultaReposiitorio.ExcluirVarios(consultas);

                return Results.Ok();
            }
        }
    }
}
