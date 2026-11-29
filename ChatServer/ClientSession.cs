using System;
using System.Threading.Tasks;
using ChatCommon;

namespace ChatServer
{
    /// <summary>
    /// Sunucuya bağlı tek bir istemciyi temsil eder.
    /// </summary>
    public class ClientSession
    {
        public MessageConnection Connection { get; private set; }
        public string UserName { get; set; }
        public DateTime ConnectedAt { get; private set; }

        public ClientSession(MessageConnection connection)
        {
            Connection = connection;
            ConnectedAt = DateTime.Now;
        }

        public string EndPointText
        {
            get { return Connection.RemoteEndPoint != null ? Connection.RemoteEndPoint.ToString() : "?"; }
        }

        /// <summary>Mesaj gönderir; bağlantı kopmuşsa hatayı yutar ve false döner.</summary>
        public async Task<bool> TrySendAsync(ChatMessage message)
        {
            try
            {
                await Connection.SendAsync(message);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
