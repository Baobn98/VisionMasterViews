using Newtonsoft.Json;

namespace VisionViewers.Services
{
    public static class JsonExtensions
    {
        public static string JsonSerialize<T>(this T value)
        {
            return value == null ? null : JsonConvert.SerializeObject(value);
        }

        public static T JsonDeserialize<T>(this string json)
        {
            return string.IsNullOrWhiteSpace(json) ? default(T) : JsonConvert.DeserializeObject<T>(json);
        }
    }
}