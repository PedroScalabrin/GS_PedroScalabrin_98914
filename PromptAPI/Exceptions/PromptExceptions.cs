namespace PromptAPI.Exceptions
{
    public class PromptNotFoundException : Exception
    {
        public PromptNotFoundException(int id) 
            : base($"Prompt com ID {id} não foi encontrado no sistema.")
        {
        }
    }

    public class PromptValidationException : Exception
    {
        public PromptValidationException(string message) 
            : base(message)
        {
        }
    }

    public class DatabaseConnectionException : Exception
    {
        public DatabaseConnectionException(string message, Exception innerException) 
            : base($"Erro ao conectar com o banco de dados: {message}", innerException)
        {
        }
    }

    public class PromptDuplicateException : Exception
    {
        public PromptDuplicateException(string titulo) 
            : base($"Já existe um prompt com o título '{titulo}'.")
        {
        }
    }
}
