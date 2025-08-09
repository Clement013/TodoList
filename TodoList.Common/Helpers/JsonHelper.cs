using System.Text.Json;
using System.Text;
using TodoList.Common.API;

namespace TodoList.Common.Helpers
{
    public static class JsonHelper
    {
        private static readonly JsonSerializerOptions DefaultOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        // Normal Serialize
        public static string Serialize<T>(T obj, bool indented = false)
        {
            var options = indented ? new JsonSerializerOptions(DefaultOptions) { WriteIndented = true } : DefaultOptions;
            return JsonSerializer.Serialize(obj, options);
        }

        // Normal Deserialize
        public static T? Deserialize<T>(string json)
        {
            return JsonSerializer.Deserialize<T>(json, DefaultOptions);
        }

        // Deserialize with API response wrapper
        public static ApiResponseBase<T>? DeserializeApiResponse<T>(string json)
        {
            return JsonSerializer.Deserialize<ApiResponseBase<T>>(json, DefaultOptions);
        }
    }
}
