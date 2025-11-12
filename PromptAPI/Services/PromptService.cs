using PromptAPI.Data;
using PromptAPI.Models;

namespace PromptAPI.Services
{
    public class PromptService : IPromptService
    {
        private readonly PromptRepository _repository;
        private readonly ILogger<PromptService> _logger;

        public PromptService(PromptRepository repository, ILogger<PromptService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<Prompt>> ObterTodosPrompts()
        {
            try
            {
                _logger.LogInformation("Buscando todos os prompts");
                return await _repository.GetAllPrompts();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar prompts");
                throw;
            }
        }

        public async Task<Prompt> ObterPromptPorId(int id)
        {
            try
            {
                _logger.LogInformation("Buscando prompt com ID: {Id}", id);
                var prompt = await _repository.GetPromptById(id);
                
                if (prompt == null)
                {
                    _logger.LogWarning("Prompt com ID {Id} não encontrado", id);
                }
                
                return prompt;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar prompt com ID: {Id}", id);
                throw;
            }
        }

        public async Task<Prompt> CriarPrompt(Prompt prompt)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(prompt.Titulo))
                {
                    throw new ArgumentException("Título é obrigatório");
                }

                prompt.DataCriacao = DateTime.Now;
                prompt.Ativo = true;

                _logger.LogInformation("Criando novo prompt: {Titulo}", prompt.Titulo);
                
                var resultado = await _repository.CreatePrompt(prompt);
                
                if (resultado > 0)
                {
                    return prompt;
                }
                
                throw new Exception("Falha ao criar prompt");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar prompt");
                throw;
            }
        }

        public async Task<bool> AtualizarPrompt(int id, Prompt prompt)
        {
            try
            {
                var promptExistente = await _repository.GetPromptById(id);
                
                if (promptExistente == null)
                {
                    _logger.LogWarning("Tentativa de atualizar prompt inexistente: {Id}", id);
                    return false;
                }

                prompt.Id = id;
                _logger.LogInformation("Atualizando prompt: {Id}", id);
                
                return await _repository.UpdatePrompt(prompt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar prompt: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeletarPrompt(int id)
        {
            try
            {
                var prompt = await _repository.GetPromptById(id);
                
                if (prompt == null)
                {
                    _logger.LogWarning("Tentativa de deletar prompt inexistente: {Id}", id);
                    return false;
                }

                _logger.LogInformation("Deletando prompt: {Id}", id);
                return await _repository.DeletePrompt(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao deletar prompt: {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<Prompt>> BuscarPorCategoria(string categoria)
        {
            try
            {
                _logger.LogInformation("Buscando prompts da categoria: {Categoria}", categoria);
                return await _repository.GetPromptsByCategoria(categoria);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar prompts por categoria: {Categoria}", categoria);
                throw;
            }
        }

        public async Task<bool> VerificarConexao()
        {
            try
            {
                return await _repository.TestConnection();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao verificar conexão com banco");
                return false;
            }
        }
    }
}
