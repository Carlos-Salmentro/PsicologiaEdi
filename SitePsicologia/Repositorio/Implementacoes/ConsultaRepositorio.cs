using SitePsicologia.Entidades;
using SitePsicologia.Repositorio.Interfaces;

namespace SitePsicologia.Repositorio.Implementacoes
{
    public class ConsultaRepositorio : RepositorioBase<Consulta>, IConsultaRepositorio
    {
        public ConsultaRepositorio(Context context) : base(context) { }
    }
}
