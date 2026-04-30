using Formulario_Cidadao.DTOs;
using Formulario_Cidadao.Services;
using Microsoft.AspNetCore.Mvc;


namespace Formulario_Cidadao.Controllers
{

    [ApiController] //Api de validação automática
    [Route("api/[controller]")] // rota para api/cidadaos
           

        public class CidadaosController : ControllerBase
        {
            private readonly ICidadaoService _cidadaoService;

            //Injeção do Service automaticamente pelo .Net
            public CidadaosController(ICidadaoService cidadaoService)
            {
                _cidadaoService = cidadaoService;

            }

            [HttpPost("analisar")] // Rota Final: POST /api/cidadaos/analisar
            public async Task<IActionResult> Analisar([FromBody] CidadaoRequest request)
            {
                try
                {
                    //
                    var response = await _cidadaoService.ProcessarCadastroAsync(request);
                    return Ok(response); //Retorna 200 com JSON
                }
                //Erro 400 (Bad Request - Data Errada ou Dados em Branco)
                catch (ArgumentException ex)  //Inseriu Dados Inválidos
                {
                    return BadRequest(new {Erro = ex.Message});                
                }
                //Erro 422 (Unprocessable Entity - Cidadao fora das condições da Regra de Negócio)
                catch (InvalidOperationException ex)
                {
                    return UnprocessableEntity(new { Erro = ex.Message });
                }
                //Erro 500 (Internal Server Erro - Erro na comunicação com o Servidor)
                catch (Exception)
                {
                    return StatusCode(500, new { Erro = "Erro interno no Servidor do SEASIC ao processar a solicitação" });

                }            

            }

        }

    
}
