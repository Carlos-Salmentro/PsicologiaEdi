using SitePsicologia.CasosDeUso.Pacientes;
using SitePsicologia.Entidades;

namespace SitePsicologia.Repositorio.Interfaces
{
    public interface IPacienteRepositorio : IRepositorioBase<Paciente>
    {
        public Task<List<Paciente>> BuscaGeral(BuscarPaciente.BuscarPacienteRequest request);

    }
}
