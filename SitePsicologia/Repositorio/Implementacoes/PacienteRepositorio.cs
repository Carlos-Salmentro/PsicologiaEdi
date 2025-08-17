using Microsoft.EntityFrameworkCore;
using SitePsicologia.CasosDeUso.Pacientes;
using SitePsicologia.Entidades;
using SitePsicologia.Repositorio.Interfaces;
using System.Security.Cryptography.X509Certificates;

namespace SitePsicologia.Repositorio.Implementacoes
{
    public class PacienteRepositorio : RepositorioBase<Paciente>, IPacienteRepositorio
    {
        private readonly Context _context;

        public PacienteRepositorio(Context context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Paciente>> BuscaGeral(BuscarPaciente.BuscarPacienteRequest request)
        {
            List<Paciente> response = new List<Paciente>();

            var query = _context.pacientes.AsQueryable();
            

            if (request.Id.HasValue)
            {
                response.Add(await _context.pacientes.FirstOrDefaultAsync(x => x.Id == request.Id));
                return response;

            }

            if (string.IsNullOrEmpty(request.Nome) == false)
            {
                query = query.Where(x => x.Nome.Contains(request.Nome));
            }

            if (request.Ativo.HasValue)
            {
                query = query.Where(x => x.Ativo == request.Ativo.Value);
            }

            if (request.Nascimento.HasValue)
            {
                query = query.Where(x => x.Nascimento == request.Nascimento.Value);
            }

            if (string.IsNullOrEmpty(request.Cpf) == false)
            {
                query = query.Where(x => x.Cpf == request.Cpf);
            }

            if (string.IsNullOrEmpty(request.Rg) == false)
            {
                query = query.Where(x => x.Rg == request.Rg);
            }

            if (request.Menor.HasValue)
            {
                query = query.Where(x => x.Menor == request.Menor);
            }
            

            response.AddRange(query.ToList());

            if (response.Count > 0)
            {
                return response;

            }

            if (request.Id.HasValue == false && string.IsNullOrEmpty(request.Nome) && request.Nascimento.HasValue == false
                && request.Ativo.HasValue == false && string.IsNullOrEmpty(request.Cpf) && string.IsNullOrEmpty(request.Rg))
            {

                response.AddRange(_context.pacientes.ToList().ToList());

                return response;
            }

            else { throw new Exception("Nenhum paciente encontrado com os parâmetros fornecidos"); }
        }


    }
}
