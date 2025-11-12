using PromptAPI.Exceptions;
using System.Net;
using System.Text.Json;

namespace PromptAPI.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocorreu uma exceção não tratada: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var response = context.Response;
            response.ContentType = "application/json";

            var errorResponse = new
            {
                sucesso = false,
                mensagem = string.Empty,
                detalhes = exception.Message,
                timestamp = DateTime.Now
            };

            switch (exception)
            {
                case PromptNotFoundException:
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    errorResponse = errorResponse with { mensagem = "Recurso não encontrado" };
                    break;

                case PromptValidationException:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    errorResponse = errorResponse with { mensagem = "Erro de validação" };
                    break;

                case PromptDuplicateException:
                    response.StatusCode = (int)HttpStatusCode.Conflict;
                    errorResponse = errorResponse with { mensagem = "Conflito de dados" };
                    break;

                case DatabaseConnectionException:
                    response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
                    errorResponse = errorResponse with { mensagem = "Serviço temporariamente indisponível" };
                    break;

                case ArgumentException:
                case ArgumentNullException:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    errorResponse = errorResponse with { mensagem = "Parâmetros inválidos" };
                    break;

                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    errorResponse = errorResponse with 
                    { 
                        mensagem = "Erro interno do servidor",
                        detalhes = "Entre em contato com o suporte se o problema persistir"
                    };
                    break;
            }

            var result = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            return response.WriteAsync(result);
        }
    }

    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<GlobalExceptionMiddleware>();
        }
    }
}
