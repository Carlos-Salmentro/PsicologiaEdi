using SitePsicologia.Repositorio.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;
using SitePsicologia.Entidades;

namespace SitePsicologia.CasosDeUso.Consultas
{
    public class CriarConsulta
    {
        public class CriarConsultaRequest()
        {
            public int PacienteId { get; set; }
            public DateTime DataConsulta { get; set; }
            public DateTime DataAnotacao { get; set; }
            public string Anotacoes { get; set; }
        }

        public class CriarConsultaHandler
        {
            private readonly IConsultaRepositorio _context;

            public CriarConsultaHandler(IConsultaRepositorio context)
            {
                _context = context;
            }

            public async Task<IResult> CriarCosulta(CriarConsultaRequest request)
            {
                try
                {
                    Consulta consulta = new Consulta(
                        request.PacienteId,
                        request.DataConsulta,
                        request.DataAnotacao,
                        request.Anotacoes);

                    await _context.AdicionarAsync(consulta);

                    return Results.Ok();
                }

                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }


            }



        }


    }
}
