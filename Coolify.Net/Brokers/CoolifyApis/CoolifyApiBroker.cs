// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Coolify.Net.Brokers.CoolifyApis
{
    public partial class CoolifyApiBroker : ICoolifyApiBroker
    {
        // Coolify answers 422 to a null in most fields, so a value that was not set is left out of the request.
        private static readonly JsonSerializerOptions serializerOptions =
            new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                Converters = { new FlexibleStringConverter() }
            };

        private readonly HttpClient httpClient;

        public CoolifyApiBroker(IHttpClientFactory httpClientFactory) =>
            this.httpClient = httpClientFactory.CreateClient(nameof(CoolifyApiBroker));

        private async ValueTask<T> GetAsync<T>(string relativeUrl, CancellationToken cancellationToken)
            where T : class
        {
            HttpResponseMessage response = await this.httpClient.GetAsync(relativeUrl, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);

            return await response.Content.ReadFromJsonAsync<T>(serializerOptions, cancellationToken);
        }

        private async ValueTask<string> GetTextAsync(string relativeUrl, CancellationToken cancellationToken)
        {
            HttpResponseMessage response = await this.httpClient.GetAsync(relativeUrl, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);

            return await response.Content.ReadAsStringAsync(cancellationToken);
        }

        private async ValueTask<T> PostAsync<T>(string relativeUrl, object content, CancellationToken cancellationToken)
            where T : class
        {
            HttpResponseMessage response =
                await this.httpClient.PostAsJsonAsync(relativeUrl, content, serializerOptions, cancellationToken);

            await EnsureSuccessAsync(response, cancellationToken);

            return await response.Content.ReadFromJsonAsync<T>(serializerOptions, cancellationToken);
        }

        private async ValueTask PostAsync(string relativeUrl, object content, CancellationToken cancellationToken)
        {
            HttpResponseMessage response =
                await this.httpClient.PostAsJsonAsync(relativeUrl, content, serializerOptions, cancellationToken);

            await EnsureSuccessAsync(response, cancellationToken);
        }

        private async ValueTask PostAsync(string relativeUrl, CancellationToken cancellationToken)
        {
            HttpResponseMessage response =
                await this.httpClient.PostAsync(relativeUrl, content: null, cancellationToken);

            await EnsureSuccessAsync(response, cancellationToken);
        }

        private async ValueTask<T> PostAsync<T>(string relativeUrl, CancellationToken cancellationToken)
            where T : class
        {
            HttpResponseMessage response =
                await this.httpClient.PostAsync(relativeUrl, content: null, cancellationToken);

            await EnsureSuccessAsync(response, cancellationToken);

            return await response.Content.ReadFromJsonAsync<T>(serializerOptions, cancellationToken);
        }

        private async ValueTask<T> PatchAsync<T>(string relativeUrl, object content, CancellationToken cancellationToken)
            where T : class
        {
            var request = new HttpRequestMessage(HttpMethod.Patch, relativeUrl)
            {
                Content = JsonContent.Create(content, options: serializerOptions)
            };

            HttpResponseMessage response = await this.httpClient.SendAsync(request, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);

            return await response.Content.ReadFromJsonAsync<T>(serializerOptions, cancellationToken);
        }

        private async ValueTask DeleteAsync(string relativeUrl, CancellationToken cancellationToken)
        {
            HttpResponseMessage response = await this.httpClient.DeleteAsync(relativeUrl, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);
        }

        private async ValueTask<bool> GetBooleanAsync(string relativeUrl, CancellationToken cancellationToken)
        {
            HttpResponseMessage response = await this.httpClient.GetAsync(relativeUrl, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);

            return true;
        }

        private async ValueTask<bool> PostBooleanAsync(string relativeUrl, CancellationToken cancellationToken)
        {
            HttpResponseMessage response =
                await this.httpClient.PostAsync(relativeUrl, content: null, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);

            return true;
        }

        /// <summary>
        /// Fails like <see cref="HttpResponseMessage.EnsureSuccessStatusCode"/>, but keeps Coolify's answer in the
        /// message, because it names the fields that it refused.
        /// </summary>
        private static async ValueTask EnsureSuccessAsync(
            HttpResponseMessage response, CancellationToken cancellationToken)
        {
            if (response.IsSuccessStatusCode is false)
            {
                string content = await response.Content.ReadAsStringAsync(cancellationToken);

                throw new HttpRequestException(
                    message: $"Coolify answered {(int)response.StatusCode} ({response.StatusCode}): {content}",
                    inner: null,
                    statusCode: response.StatusCode);
            }
        }
    }
}
