using BankingSystemCore.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BankingSystemCore.API.Middleware
{
    public class IdempotencyMiddleware
    {
        private readonly RequestDelegate _next;

        public IdempotencyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var idempotencyService = context.RequestServices.GetRequiredService<IIdempotencyService>();

            // Only POST requests need idempotency
            if (context.Request.Method != HttpMethods.Post)
            {
                await _next(context);
                return;
            }

            // Check Idempotency-Key header
            if (!context.Request.Headers.TryGetValue("Idempotency-Key", out var key) || string.IsNullOrWhiteSpace(key))
            {
                await _next(context);
                return;
            }

            var idempotencyKey = key.ToString();

            // Read request body
            context.Request.EnableBuffering();
            string body = "";
            using (var reader = new StreamReader(context.Request.Body, leaveOpen: true))
            {
                body = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;
            }

            // Compute hash key: can be just Idempotency-Key or combined with body
            var combinedKey = ComputeHash(idempotencyKey + ":" + body);

            // Check if request was already processed
            var cachedEntry = await idempotencyService.GetResponseAsync(combinedKey);
            var cachedStatusCode = await idempotencyService.GetStatusCodeAsync(combinedKey); // <-- need to add this in IIdempotencyService

            if (!string.IsNullOrEmpty(cachedEntry))
            {
                context.Response.ContentType = "application/json";
                context.Response.Headers["X-Idempotent-Replay"] = "true";

                // Preserve the original status code
                if (cachedStatusCode.HasValue)
                    context.Response.StatusCode = cachedStatusCode.Value;
                else
                    context.Response.StatusCode = StatusCodes.Status200OK;

                await context.Response.WriteAsync(cachedEntry);
                return;
            }

            // Capture response
            var originalBodyStream = context.Response.Body;
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            responseBody.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(responseBody).ReadToEndAsync();

            try
            {
                // Save response + status code
                await idempotencyService.SaveResponseAsync(combinedKey, responseText, context.Response.StatusCode);
            }
            catch (DbUpdateException)
            {
                // Race condition: another request saved it
                var savedResponse = await idempotencyService.GetResponseAsync(combinedKey);
                var savedStatusCode = await idempotencyService.GetStatusCodeAsync(combinedKey);

                context.Response.Body = originalBodyStream;
                context.Response.ContentType = "application/json";
                context.Response.Headers["X-Idempotent-Replay"] = "true";

                if (savedStatusCode.HasValue)
                    context.Response.StatusCode = savedStatusCode.Value;
                else
                    context.Response.StatusCode = StatusCodes.Status200OK;

                await context.Response.WriteAsync(savedResponse ?? "{}");
                return;
            }

            // Return original response
            responseBody.Seek(0, SeekOrigin.Begin);
            context.Response.Body = originalBodyStream;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(responseText);
        }

        private static string ComputeHash(string input)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}