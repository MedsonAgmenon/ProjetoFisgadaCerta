using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace FisgadaCerta.Api.Middlewares
{
    public class TratamentoErrosMiddleware
    {
        private readonly RequestDelegate _next;

        public TratamentoErrosMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (KeyNotFoundException ex)
            {
                await EscreverErro(context, StatusCodes.Status404NotFound, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                await EscreverErro(context, StatusCodes.Status400BadRequest, ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                await EscreverErro(context, StatusCodes.Status403Forbidden, ex.Message);
            }
            catch (Exception)
            {
                await EscreverErro(context, StatusCodes.Status500InternalServerError, "Erro interno do servidor.");
            }
        }

        private static async Task EscreverErro(HttpContext context, int statusCode, string mensagem)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { mensagem });
        }
    }
}
