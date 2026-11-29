using System;

namespace ChatCommon
{
    /// <summary>Sunucu ile istemci arasında taşınan mesajın türü.</summary>
    public enum MessageType
    {
        Join,          // İstemci -> Sunucu : kullanıcı adı ile katılma isteği
        JoinAccepted,  // Sunucu -> İstemci : katılma kabul edildi
        JoinRejected,  // Sunucu -> İstemci : katılma reddedildi (ör. ad kullanımda)
        Chat,          // Herkese açık mesaj
        Private,       // Özel mesaj (To alanındaki kullanıcıya)
        System,        // Sunucu bilgilendirmesi (katıldı / ayrıldı / hata)
        UserList,      // Çevrimiçi kullanıcı listesi
        Leave          // İstemci ayrılıyor
    }

    /// <summary>
    /// Ağ üzerinden JSON olarak gönderilen mesaj nesnesi.
    /// </summary>
    public class ChatMessage
    {
        public MessageType Type { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string Text { get; set; }
        public DateTime Timestamp { get; set; }
        public string[] Users { get; set; }

        public ChatMessage()
        {
            Timestamp = DateTime.Now;
        }

        public static ChatMessage Create(MessageType type, string from, string text)
        {
            return new ChatMessage { Type = type, From = from, Text = text, Timestamp = DateTime.Now };
        }

        /// <summary>Arayüzde gösterilecek tek satırlık metin.</summary>
        public string ToDisplayString()
        {
            string time = Timestamp.ToString("HH:mm:ss");
            switch (Type)
            {
                case MessageType.Chat:
                    return string.Format("[{0}] {1}: {2}", time, From, Text);
                case MessageType.Private:
                    return string.Format("[{0}] (Özel) {1} -> {2}: {3}", time, From, To, Text);
                case MessageType.System:
                case MessageType.JoinAccepted:
                case MessageType.JoinRejected:
                    return string.Format("[{0}] *** {1}", time, Text);
                default:
                    return string.Format("[{0}] {1}", time, Text);
            }
        }
    }
}
