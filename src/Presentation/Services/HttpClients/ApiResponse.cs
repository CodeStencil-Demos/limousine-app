namespace Presentation.Services.HttpClients
{
    public static class ApiResponse
    {
        /// <summary>
        /// Throws when the request failed, with the API's own explanation as the message.
        /// </summary>
        public static async Task EnsureSuccessAsync(this HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode) return;

            var message = response.StatusCode switch
            {
                System.Net.HttpStatusCode.Unauthorized => "Please log in again.",
                System.Net.HttpStatusCode.Forbidden => "You are not allowed to do this.",
                _ => await ReadProblemAsync(response) ?? $"The server answered {(int)response.StatusCode} ({response.ReasonPhrase})."
            };
            throw new HttpRequestException(message, null, response.StatusCode);
        }

        private static async Task<string?> ReadProblemAsync(HttpResponseMessage response)
        {
            try
            {
                using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

                if (problem.RootElement.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                {
                    var messages = errors.EnumerateObject()
                        .SelectMany(x => x.Value.EnumerateArray())
                        .Select(x => x.GetString())
                        .Distinct();
                    return string.Join(" ", messages);
                }

                return problem.RootElement.TryGetProperty("detail", out var detail) ? detail.GetString() : null;
            }
            catch (Exception ex) when (ex is JsonException or InvalidOperationException)
            {
                return null;
            }
        }
    }
}

