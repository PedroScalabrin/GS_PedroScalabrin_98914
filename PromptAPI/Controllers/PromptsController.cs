using Microsoft.AspNetCore.Mvc;
using PromptAPI.Models;
using PromptAPI.Services;

namespace PromptAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PromptsController : ControllerBase
    {
        private readonly IPromptService _service;

        public PromptsController(IPromptService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodos()
        {
            try
            {
                var prompts = await _service.ObterTodosPrompts();
                return Ok(new { sucesso = true, dados = prompts });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { sucesso = false, mensagem = "Erro ao buscar prompts", erro = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            try
            {
                var prompt = await _service.ObterPromptPorId(id);
                
                if (prompt == null)
                    return NotFound(new { sucesso = false, mensagem = "Prompt não encontrado" });
                
                return Ok(new { sucesso = true, dados = prompt });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { sucesso = false, mensagem = "Erro ao buscar prompt", erro = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] Prompt prompt)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { sucesso = false, mensagem = "Dados inválidos", erros = ModelState });

                var novoPrompt = await _service.CriarPrompt(prompt);
                return CreatedAtAction(nameof(ObterPorId), new { id = novoPrompt.Id }, 
                    new { sucesso = true, mensagem = "Prompt criado com sucesso", dados = novoPrompt });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { sucesso = false, mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { sucesso = false, mensagem = "Erro ao criar prompt", erro = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] Prompt prompt)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { sucesso = false, mensagem = "Dados inválidos", erros = ModelState });

                var resultado = await _service.AtualizarPrompt(id, prompt);
                
                if (!resultado)
                    return NotFound(new { sucesso = false, mensagem = "Prompt não encontrado" });
                
                return Ok(new { sucesso = true, mensagem = "Prompt atualizado com sucesso" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { sucesso = false, mensagem = "Erro ao atualizar prompt", erro = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(int id)
        {
            try
            {
                var resultado = await _service.DeletarPrompt(id);
                
                if (!resultado)
                    return NotFound(new { sucesso = false, mensagem = "Prompt não encontrado" });
                
                return Ok(new { sucesso = true, mensagem = "Prompt deletado com sucesso" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { sucesso = false, mensagem = "Erro ao deletar prompt", erro = ex.Message });
            }
        }

        [HttpGet("categoria/{categoria}")]
        public async Task<IActionResult> BuscarPorCategoria(string categoria)
        {
            try
            {
                var prompts = await _service.BuscarPorCategoria(categoria);
                return Ok(new { sucesso = true, dados = prompts });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { sucesso = false, mensagem = "Erro ao buscar prompts", erro = ex.Message });
            }
        }

        [HttpGet("health/database")]
        public async Task<IActionResult> VerificarConexao()
        {
            var conectado = await _service.VerificarConexao();
            
            if (conectado)
                return Ok(new { sucesso = true, mensagem = "Conexão com banco de dados OK", status = "online" });
            
            return StatusCode(503, new { sucesso = false, mensagem = "Falha na conexão com banco de dados", status = "offline" });
        }
    }
}
