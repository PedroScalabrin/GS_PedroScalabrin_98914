using PromptAPI.Data;
using PromptAPI.Services;
using PromptAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Configuração de Controllers e API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Prompt API",
        Version = "v1",
        Description = "API para gerenciamento de prompts - Global Solution",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Pedro Scalabrin",
            Email = "rm98914@fiap.com.br"
        }
    });
});

// Injeção de Dependências
// Data Layer
builder.Services.AddSingleton<DatabaseConfig>();
builder.Services.AddScoped<PromptRepository>();

// Service Layer
builder.Services.AddScoped<IPromptService, PromptService>();

// Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Middleware de tratamento global de exceções
app.UseGlobalExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Prompt API v1");
        c.RoutePrefix = string.Empty; // Swagger na raiz
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

