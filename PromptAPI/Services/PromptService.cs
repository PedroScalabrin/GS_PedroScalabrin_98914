using PromptAPI.Data;
using PromptAPI.Models;
using PromptAPI.Exceptions;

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
        }        public async Task<Prompt> ObterPromptPorId(int id)
        {
            try
            {
                if (id <= 0)
                {
                    throw new PromptValidationException("ID inválido. Deve ser maior que zero.");
                }

                _logger.LogInformation("Buscando prompt com ID: {Id}", id);
                var prompt = await _repository.GetPromptById(id);
                
                if (prompt == null)
                {
                    _logger.LogWarning("Prompt com ID {Id} não encontrado", id);
                    throw new PromptNotFoundException(id);
                }
                
                return prompt;
            }
            catch (PromptNotFoundException)
            {
                throw;
            }
            catch (PromptValidationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar prompt com ID: {Id}", id);
                throw new DatabaseConnectionException("Erro ao acessar dados", ex);
            }
        }        public async Task<Prompt> CriarPrompt(Prompt prompt)
        {
            try
            {
                // Validações de negócio
                if (prompt == null)
                {
                    throw new PromptValidationException("Prompt não pode ser nulo");
                }

                if (string.IsNullOrWhiteSpace(prompt.Titulo))
                {
                    throw new PromptValidationException("Título é obrigatório");
                }

                if (string.IsNullOrWhiteSpace(prompt.Conteudo))
                {
                    throw new PromptValidationException("Conteúdo é obrigatório");
                }

                if (string.IsNullOrWhiteSpace(prompt.Categoria))
                {
                    throw new PromptValidationException("Categoria é obrigatória");
                }

                if (prompt.Titulo.Length > 200)
                {
                    throw new PromptValidationException("Título não pode exceder 200 caracteres");
                }

                prompt.DataCriacao = DateTime.Now;
                prompt.Ativo = true;

                _logger.LogInformation("Criando novo prompt: {Titulo}", prompt.Titulo);
                
                var resultado = await _repository.CreatePrompt(prompt);
                
                if (resultado > 0)
                {
                    _logger.LogInformation("Prompt criado com sucesso: {Titulo}", prompt.Titulo);
                    return prompt;
                }
                
                throw new DatabaseConnectionException("Falha ao persistir dados no banco", new Exception());
            }
            catch (PromptValidationException)
            {
                throw;
            }
            catch (DatabaseConnectionException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao criar prompt");
                throw new DatabaseConnectionException("Erro ao criar prompt", ex);
            }
        }        public async Task<bool> AtualizarPrompt(int id, Prompt prompt)
        {
            try
            {
                if (id <= 0)
                {
                    throw new PromptValidationException("ID inválido");
                }

                if (prompt == null)
                {
                    throw new PromptValidationException("Dados do prompt não podem ser nulos");
                }

                var promptExistente = await _repository.GetPromptById(id);
                
                if (promptExistente == null)
                {
                    _logger.LogWarning("Tentativa de atualizar prompt inexistente: {Id}", id);
                    throw new PromptNotFoundException(id);
                }

                // Validações
                if (string.IsNullOrWhiteSpace(prompt.Titulo))
                {
                    throw new PromptValidationException("Título é obrigatório");
                }

                prompt.Id = id;
                _logger.LogInformation("Atualizando prompt: {Id}", id);
                
                var resultado = await _repository.UpdatePrompt(prompt);
                
                if (resultado)
                {
                    _logger.LogInformation("Prompt atualizado com sucesso: {Id}", id);
                }
                
                return resultado;
            }
            catch (PromptNotFoundException)
            {
                throw;
            }
            catch (PromptValidationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar prompt: {Id}", id);
                throw new DatabaseConnectionException("Erro ao atualizar dados", ex);
            }
        }        public async Task<bool> DeletarPrompt(int id)
        {
            try
            {
                if (id <= 0)
                {
                    throw new PromptValidationException("ID inválido");
                }

                var prompt = await _repository.GetPromptById(id);
                
                if (prompt == null)
                {
                    _logger.LogWarning("Tentativa de deletar prompt inexistente: {Id}", id);
                    throw new PromptNotFoundException(id);
                }

                _logger.LogInformation("Deletando prompt: {Id}", id);
                var resultado = await _repository.DeletePrompt(id);
                
                if (resultado)
                {
                    _logger.LogInformation("Prompt deletado com sucesso: {Id}", id);
                }
                
                return resultado;
            }
            catch (PromptNotFoundException)
            {
                throw;
            }
            catch (PromptValidationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao deletar prompt: {Id}", id);
                throw new DatabaseConnectionException("Erro ao deletar dados", ex);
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
