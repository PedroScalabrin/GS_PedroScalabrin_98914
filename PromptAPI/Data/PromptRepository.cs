using Dapper;
using PromptAPI.Models;
using System.Data;

namespace PromptAPI.Data
{
    public class PromptRepository
    {
        private readonly DatabaseConfig _dbConfig;

        public PromptRepository(DatabaseConfig dbConfig)
        {
            _dbConfig = dbConfig;
        }

        public async Task<IEnumerable<Prompt>> GetAllPrompts()
        {
            using (IDbConnection db = _dbConfig.GetConnection())
            {
                string query = "SELECT * FROM Prompts ORDER BY DataCriacao DESC";
                return await db.QueryAsync<Prompt>(query);
            }
        }

        public async Task<Prompt> GetPromptById(int id)
        {
            using (IDbConnection db = _dbConfig.GetConnection())
            {
                string query = "SELECT * FROM Prompts WHERE Id = :Id";
                return await db.QueryFirstOrDefaultAsync<Prompt>(query, new { Id = id });
            }
        }

        public async Task<int> CreatePrompt(Prompt prompt)
        {
            using (IDbConnection db = _dbConfig.GetConnection())
            {
                string query = @"INSERT INTO Prompts (Titulo, Descricao, Conteudo, DataCriacao, Categoria, Ativo) 
                                VALUES (:Titulo, :Descricao, :Conteudo, :DataCriacao, :Categoria, :Ativo)";
                return await db.ExecuteAsync(query, prompt);
            }
        }

        public async Task<bool> UpdatePrompt(Prompt prompt)
        {
            using (IDbConnection db = _dbConfig.GetConnection())
            {
                string query = @"UPDATE Prompts 
                                SET Titulo = :Titulo, 
                                    Descricao = :Descricao, 
                                    Conteudo = :Conteudo, 
                                    Categoria = :Categoria, 
                                    Ativo = :Ativo 
                                WHERE Id = :Id";
                var result = await db.ExecuteAsync(query, prompt);
                return result > 0;
            }
        }

        public async Task<bool> DeletePrompt(int id)
        {
            using (IDbConnection db = _dbConfig.GetConnection())
            {
                string query = "DELETE FROM Prompts WHERE Id = :Id";
                var result = await db.ExecuteAsync(query, new { Id = id });
                return result > 0;
            }
        }

        public async Task<IEnumerable<Prompt>> GetPromptsByCategoria(string categoria)
        {
            using (IDbConnection db = _dbConfig.GetConnection())
            {
                string query = "SELECT * FROM Prompts WHERE Categoria = :Categoria ORDER BY DataCriacao DESC";
                return await db.QueryAsync<Prompt>(query, new { Categoria = categoria });
            }
        }

        public async Task<bool> TestConnection()
        {
            try
            {
                using (IDbConnection db = _dbConfig.GetConnection())
                {
                    db.Open();
                    var result = await db.ExecuteScalarAsync<int>("SELECT 1 FROM DUAL");
                    return result == 1;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
