using System.Net.Http.Headers;

namespace Presentation.Services.HttpClients
{
    /// <summary>
    /// Shared CRUD calls. Every request carries the token of the signed-in user.
    /// </summary>
    public abstract class BaseHttpClient(HttpClient httpClient, ILocalStorageService localStorage, string baseUrl)
    {
        protected async Task<IEnumerable<T>> GetAllAsync<T>()
        {
            using var response = await SendAsync(HttpMethod.Get, baseUrl);
            return await response.Content.ReadFromJsonAsync<IEnumerable<T>>() ?? [];
        }

        protected async Task<T?> GetByIdAsync<T>(int id) where T : class
        {
            try
            {
                using var response = await SendAsync(HttpMethod.Get, $"{baseUrl}/{id}");
                return await response.Content.ReadFromJsonAsync<T>();
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        protected async Task<T> CreateAsync<T>(T entity) where T : class
        {
            using var response = await SendAsync(HttpMethod.Post, baseUrl, JsonContent.Create(entity));
            return await response.Content.ReadFromJsonAsync<T>()
                ?? throw new InvalidOperationException($"The server returned no {typeof(T).Name}.");
        }

        protected async Task<T> UpdateAsync<T>(T entity, int id) where T : class
        {
            using var response = await SendAsync(HttpMethod.Put, $"{baseUrl}/{id}", JsonContent.Create(entity));
            return await response.Content.ReadFromJsonAsync<T>()
                ?? throw new InvalidOperationException($"The server returned no {typeof(T).Name}.");
        }

        protected async Task DeleteAsync(int id)
        {
            using var response = await SendAsync(HttpMethod.Delete, $"{baseUrl}/{id}");
        }

        protected async Task<PaginatedResult<T>> GetPagedAsync<T>(QueryParameters parameters)
        {
            using var response = await SendAsync(HttpMethod.Get, $"{baseUrl}/paged{TableHelpers.BuildQueryString(parameters)}");
            return await response.Content.ReadFromJsonAsync<PaginatedResult<T>>() ?? new PaginatedResult<T>
            {
                Items = [],
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize,
                TotalCount = 0
            };
        }

        protected async Task<IEnumerable<T>> SearchAsync<T>(string searchTerm)
        {
            using var response = await SendAsync(HttpMethod.Get, $"{baseUrl}/search?term={Uri.EscapeDataString(searchTerm)}");
            return await response.Content.ReadFromJsonAsync<IEnumerable<T>>() ?? [];
        }

        protected async Task<HttpResponseMessage> SendAsync(HttpMethod method, string url, HttpContent? content = null)
        {
            using var request = new HttpRequestMessage(method, url) { Content = content };
            var token = await localStorage.GetItemAsync<string>(AuthHttpClient.TokenKey);
            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await httpClient.SendAsync(request);
            await response.EnsureSuccessAsync();
            return response;
        }
    }
}

