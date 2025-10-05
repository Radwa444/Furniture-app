using Furniture_app.Servies.interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Furniture_app.Servies.concrete
{
   public abstract class BaseApiService : IBaseApiService

    {
        protected readonly HttpClient _httpClient;
        protected readonly JsonSerializerOptions _jsonSerializerOptions;
        protected readonly ILogger<BaseApiService> _logger;
        public BaseApiService(
            HttpClient httpClient,
            ILogger<BaseApiService> logger

            )
        {
            _httpClient = httpClient;
            _logger = logger;
            _jsonSerializerOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };
        }
        public void AddAuthHeader(string token)
        {
            if(string.IsNullOrEmpty(token))return;
            
            _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        public StringContent CreateJsonContext<T>(T data)
        {
            try
            {
                var json = JsonSerializer.Serialize(data, _jsonSerializerOptions);
                _logger.LogDebug("Serialized JSON: {Json}", json);
                return new StringContent(json, Encoding.UTF8 , "application/json");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error serializing data: {Message}", ex.Message);
                throw new InvalidOperationException($"JSON Serialization Error: {ex.Message}");
            }
        }

        public async Task<T> HandleResponse<T>(HttpResponseMessage httpResponse)
        {
            
            if (!httpResponse.IsSuccessStatusCode)
            {
                var errorContext = await httpResponse.Content.ReadAsStringAsync();
                _logger.LogError("Request failed with status code: {StatusCode} and message: {Message}",
                    httpResponse.StatusCode, errorContext);
            }
            try
            {

                var result = await httpResponse.Content.ReadFromJsonAsync<T>(_jsonSerializerOptions);

                _logger.LogDebug("Success");
                return result ?? throw new InvalidOperationException("Deserialization returned null");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error deserializing response: {Message}", ex.Message);
                throw new HttpRequestException($"JSON Parse Error: {ex.Message}");


            }
        }
    }
}
