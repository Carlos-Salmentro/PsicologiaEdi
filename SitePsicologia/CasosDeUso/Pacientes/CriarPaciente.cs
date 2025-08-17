using SitePsicologia.Repositorio.Implementacoes;
using SitePsicologia.Repositorio.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using SitePsicologia.Entidades;
using Microsoft.AspNetCore.Mvc;

namespace SitePsicologia.CasosDeUso.Pacientes
{
    public class CriarPaciente
    {

        public class CriarPacienteRequest
        {
            public string Nome { get; set; }
            public DateTime Nascimento { get; set; }
            public string Rg { get; set; }
            public string Cpf { get; set; }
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

        public class CriarPacienteHandler
        {
            private readonly IPacienteRepositorio pacienteRepositorio;

            public CriarPacienteHandler(IPacienteRepositorio pacienteRepositorio)
            {
                this.pacienteRepositorio = pacienteRepositorio;
            }

            public async Task<IResult> CriarPaciente(CriarPacienteRequest request)
            {
                Paciente paciente = new Paciente(request.Nome,
                    request.Nascimento,
                    request.Rg,
                    request.Cpf,
                    request.Menor,
                    request.NomePai,
                    request.NomeMae,
                    request.Endereco,
                    request.Email,
                    request.Telefone,
                    request.TelefoneContato,
                    request.TerapiaAnterior,
                    request.ObservacoesTerapiaAnterior,
                    request.MotivoProcura,
                    request.Ativo);


                await pacienteRepositorio.AdicionarAsync(paciente);

                return Results.Ok();
            }

        }
    }
}
