using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChatCommon
{
    /// <summary>
    /// ChatMessage nesnelerini tek satırlık JSON metnine çevirir ve geri okur.
    /// Her mesaj bir satır olduğu için StreamReader.ReadLineAsync ile kolayca ayrıştırılır.
    /// </summary>
    public static class MessageSerializer
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            Converters = { new JsonStringEnumConverter() }
        };

        public static string Serialize(ChatMessage message)
        {
            // JSON içindeki satır sonları kaçış karakteri (\n) olarak yazılır, yani çıktı tek satırdır.
            return JsonSerializer.Serialize(message, Options);
        }

        /// <summary>Geçersiz veri gelirse null döner (uygulama çökmesin diye).</summary>
        public static ChatMessage Deserialize(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return null;

            try
            {
                return JsonSerializer.Deserialize<ChatMessage>(line, Options);
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
