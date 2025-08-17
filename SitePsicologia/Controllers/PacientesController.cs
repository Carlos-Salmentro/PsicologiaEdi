using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SitePsicologia.CasosDeUso.Pacientes;
using SitePsicologia.Entidades;
using SitePsicologia.Repositorio.Interfaces;
using static SitePsicologia.CasosDeUso.Pacientes.AtualizarPaciente;
using static SitePsicologia.CasosDeUso.Pacientes.BuscarPaciente;
using static SitePsicologia.CasosDeUso.Pacientes.CriarPaciente;
using static SitePsicologia.CasosDeUso.Pacientes.ExcluirPaciente;

namespace SitePsicologia.Controllers
{
    [ApiController]
    [Route("api/pacientes")]
    public class PacientesController : ControllerBase
    {
        private readonly BuscarPacienteHandler buscarPacienteHandler;
        private readonly CriarPacienteHandler criarPacienteHandler;
        private readonly AtualizarPacienteHandler atualizarPacienteHandler;
        private readonly ExcluirPacienteHandler excluirPacienteHandler;

        public PacientesController(BuscarPacienteHandler buscarPacienteHandler, CriarPacienteHandler criarPacienteHandler, 
            AtualizarPacienteHandler atualizarPacienteHandler, ExcluirPacienteHandler excluirPacienteHandler)
        {
            this.buscarPacienteHandler = buscarPacienteHandler;
            this.criarPacienteHandler = criarPacienteHandler;
            this.atualizarPacienteHandler = atualizarPacienteHandler;
            this.excluirPacienteHandler = excluirPacienteHandler;
        }

        
        [HttpGet]
        //[Route("/?id={id}&nascimento={nascimento}&nome={nome}&rg={rg}&cpf={cpf}&ativo={ativo}")]
        public async Task<ActionResult<BuscarPacienteResponse>> GetPacientes([FromQuery] BuscarPacienteRequest request
            //[FromQuery] int? id, [FromQuery] DateTime? nascimento,
            //[FromQuery] string? nome, [FromQuery] string? rg, [FromQuery] string? cpf, [FromQuery] bool? ativo
            )
        {
            //BuscarPacienteRequest request = new BuscarPacienteRequest()
            //{
            //    Id = id,
            //    Nome = nome,
            //    Rg = rg,
            //    Cpf = cpf,
            //    Nascimento = nascimento,
            //    Ativo = ativo
            //};

            BuscarPacienteResponse response = await buscarPacienteHandler.BuscarPaciente(request);
            
            return Ok(response);
        }

        [HttpPost("criar_paciente")]
        public async Task<IResult> CriarPaciente([FromBody] CriarPacienteRequest request)
        {
            return await criarPacienteHandler.CriarPaciente(request);
            
        }


        [HttpPut]
        [Route("/{Id}")]
        public async Task<ActionResult<IResult>> AtualizarPaciente([FromBody] AtualizarPacienteRequest request)
        {
            return Ok(await atualizarPacienteHandler.AtualizarPaciente(request));
        }

        [HttpDelete]
        public async Task<IResult> ExcluirPaciente([FromBody]ExcluirPacienteRequest request)
        {
            return await excluirPacienteHandler.ExcluirPaciente(request);
        }




    }


}
