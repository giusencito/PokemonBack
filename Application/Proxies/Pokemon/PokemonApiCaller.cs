using Refit;
using System.Net;

namespace Application.Proxies.Pokemon
{
    public class PokemonApiException : Exception
    {
        public PokemonApiException(string message, Exception? inner = null) : base(message, inner)
        {
        }
    }

    /// <summary>
    /// Llama a PokeAPI con reintentos y comprueba que la respuesta sea la esperada.
    /// PokeAPI puede responder 200 con un cuerpo que no es el recurso
    /// ({"status":200,"message":"OK"}), que se deserializa sin error pero con todo en null.
    /// </summary>
    internal static class PokemonApiCaller
    {
        private const int MaxAttempts = 4;

        /// <param name="call">Recibe true cuando debe usar la ruta con barra final.</param>
        public static async Task<T> CallAsync<T>(string description, Func<bool, Task<T>> call, Func<T, bool> isValid)
        {
            Exception? lastError = null;
            for (int attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                try
                {
                    var response = await call(attempt % 2 == 0);
                    if (response is not null && isValid(response))
                        return response;
                    lastError = null;
                }
                catch (Exception ex) when (IsTransient(ex))
                {
                    lastError = ex;
                }

                if (attempt < MaxAttempts)
                    await Task.Delay(TimeSpan.FromMilliseconds(300 * attempt));
            }

            var reason = lastError?.Message ?? "la respuesta no contiene el recurso pedido";
            throw new PokemonApiException($"PokeAPI falló en {description} tras {MaxAttempts} intentos: {reason}", lastError);
        }

        private static bool IsTransient(Exception ex) => ex switch
        {
            // Los 4xx (por ejemplo, 404) no se arreglan reintentando.
            ApiException api => (int)api.StatusCode is < 400 or >= 500
                || api.StatusCode is HttpStatusCode.TooManyRequests or HttpStatusCode.RequestTimeout,
            HttpRequestException or TaskCanceledException => true,
            _ => false
        };
    }
}
