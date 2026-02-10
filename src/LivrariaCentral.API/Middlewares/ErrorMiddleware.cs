using System.Net;
using System.Text.Json;
using LivrariaCentral.Domain.Exceptions;

namespace LivrariaCentral.API.Middlewares;

public class ErrorMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorMiddleware> _logger;

    public ErrorMiddleware(RequestDelegate next, ILogger<ErrorMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Tenta executar a requisição normalmente
            await _next(context);
        }
        catch (Exception ex)
        {
            // Se der erro, captura e trata aqui
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        // Padrão: Erro 500 (Interno)
        var code = HttpStatusCode.InternalServerError;
        var message = "Ocorreu um erro interno no servidor.";

        // Se for nossa exceção de negócio, muda para 400 (Bad Request) e mostra a mensagem real
        if (exception is RegraNegocioException)
        {
            code = HttpStatusCode.BadRequest;
            message = exception.Message;
        }
        else
        {
            // Se for erro grave, loga para o desenvolvedor ver
            _logger.LogError(exception, "Erro inesperado");
        }

        context.Response.StatusCode = (int)code;

        var result = JsonSerializer.Serialize(new { mensagem = message });
        return context.Response.WriteAsync(result);
    }
}