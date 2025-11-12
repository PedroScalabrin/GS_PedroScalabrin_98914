using Microsoft.AspNetCore.Mvc;
using PromptAPI.Data;
using PromptAPI.Models;

namespace PromptAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PromptsController : ControllerBase
    {
        private readonly PromptRepository _repository;

        public PromptsController(PromptRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var prompts = await _repository.GetAllPrompts();
            return Ok(prompts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var prompt = await _repository.GetPromptById(id);
            if (prompt == null)
                return NotFound();
            
            return Ok(prompt);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Prompt prompt)
        {
            prompt.DataCriacao = DateTime.Now;
            var result = await _repository.CreatePrompt(prompt);
            
            if (result > 0)
                return CreatedAtAction(nameof(GetById), new { id = prompt.Id }, prompt);
            
            return BadRequest();
        }

        [HttpGet("test-connection")]
        public async Task<IActionResult> TestConnection()
        {
            var isConnected = await _repository.TestConnection();
            
            if (isConnected)
                return Ok(new { message = "Conexão com banco de dados estabelecida com sucesso!" });
            
            return StatusCode(500, new { message = "Falha ao conectar com o banco de dados" });
        }
    }
}
