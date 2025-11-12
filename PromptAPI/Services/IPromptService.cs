using PromptAPI.Models;

namespace PromptAPI.Services
{
    public interface IPromptService
    {
        Task<IEnumerable<Prompt>> ObterTodosPrompts();
        Task<Prompt> ObterPromptPorId(int id);
        Task<Prompt> CriarPrompt(Prompt prompt);
        Task<bool> AtualizarPrompt(int id, Prompt prompt);
        Task<bool> DeletarPrompt(int id);
        Task<IEnumerable<Prompt>> BuscarPorCategoria(string categoria);
        Task<bool> VerificarConexao();
    }
}
