using System;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;
using ChatCommon;

namespace ChatClient
{
    /// <summary>
    /// TcpClient ile sunucuya bağlanan, mesaj gönderip alan istemci sınıfı.
    /// </summary>
    public class ChatClientCore
    {
        private const int ConnectTimeoutMs = 5000;

        private MessageConnection _connection;

        public string UserName { get; private set; }

        public bool IsConnected
        {
            get { return _connection != null && _connection.IsConnected; }
        }

        /// <summary>Sunucudan mesaj geldiğinde.</summary>
        public event EventHandler<ChatMessage> MessageReceived;

        /// <summary>Bağlantı koptuğunda (parametre: sebep).</summary>
        public event EventHandler<string> Disconnected;

        /// <summary>
        /// Sunucuya bağlanır ve kullanıcı adıyla giriş yapar.
        /// Başarısız olursa açıklayıcı mesajla ChatConnectionException fırlatır.
        /// </summary>
        public async Task<string> ConnectAsync(string host, int port, string userName)
        {
            if (IsConnected)
                throw new InvalidOperationException("Zaten bağlısınız.");
            if (string.IsNullOrWhiteSpace(host))
                throw new ChatConnectionException("Sunucu adresi boş olamaz.");
            if (string.IsNullOrWhiteSpace(userName))
                throw new ChatConnectionException("Kullanıcı adı boş olamaz.");

            var tcp = new TcpClient();
            try
            {
                Task connectTask = tcp.ConnectAsync(host.Trim(), port);
                Task finished = await Task.WhenAny(connectTask, Task.Delay(ConnectTimeoutMs));
                if (finished != connectTask)
                    throw new ChatConnectionException("Sunucuya bağlanma zaman aşımına uğradı.");
                await connectTask; // Hata varsa burada fırlatılır
            }
            catch (SocketException ex)
            {
                tcp.Close();
                throw new ChatConnectionException("Sunucuya bağlanılamadı (" + ex.SocketErrorCode + "). Sunucu çalışıyor mu?");
            }
            catch (ChatConnectionException)
            {
                tcp.Close();
                throw;
            }

            var connection = new MessageConnection(tcp);
            try
            {
                await connection.SendAsync(ChatMessage.Create(MessageType.Join, userName.Trim(), null));
                ChatMessage reply = await connection.ReceiveAsync();

                if (reply == null)
                    throw new ChatConnectionException("Sunucu bağlantıyı kapattı.");
                if (reply.Type == MessageType.JoinRejected)
                    throw new ChatConnectionException(reply.Text);
                if (reply.Type != MessageType.JoinAccepted)
                    throw new ChatConnectionException("Sunucudan beklenmeyen yanıt alındı.");

                _connection = connection;
                UserName = userName.Trim();
                var receiveTask = ReceiveLoopAsync(connection);
                return reply.Text;
            }
            catch (IOException ex)
            {
                connection.Dispose();
                throw new ChatConnectionException("Bağlantı hatası: " + ex.Message);
            }
            catch (ChatConnectionException)
            {
                connection.Dispose();
                throw;
            }
        }

        public Task SendChatAsync(string text)
        {
            return SendAsync(new ChatMessage { Type = MessageType.Chat, From = UserName, Text = text });
        }

        public Task SendPrivateAsync(string to, string text)
        {
            return SendAsync(new ChatMessage { Type = MessageType.Private, From = UserName, To = to, Text = text });
        }

        private async Task SendAsync(ChatMessage message)
        {
            if (!IsConnected)
                throw new ChatConnectionException("Sunucuya bağlı değilsiniz.");

            try
            {
                await _connection.SendAsync(message);
            }
            catch (Exception ex)
            {
                CloseConnection("Mesaj gönderilemedi, bağlantı koptu: " + ex.Message);
                throw new ChatConnectionException("Mesaj gönderilemedi. Bağlantı koptu.");
            }
        }

        /// <summary>Sunucuya ayrılma mesajı gönderip bağlantıyı kapatır.</summary>
        public async Task DisconnectAsync()
        {
            if (_connection == null) return;

            try
            {
                await _connection.SendAsync(ChatMessage.Create(MessageType.Leave, UserName, null));
            }
            catch (Exception)
            {
                // Zaten kopmuş olabilir, önemli değil
            }
            CloseConnection("Bağlantı kullanıcı tarafından kesildi.");
        }

        private async Task ReceiveLoopAsync(MessageConnection connection)
        {
            string reason = "Sunucu bağlantıyı kapattı.";
            try
            {
                while (true)
                {
                    ChatMessage msg = await connection.ReceiveAsync();
                    if (msg == null)
                        break;

                    if (MessageReceived != null)
                        MessageReceived(this, msg);
                }
            }
            catch (IOException)
            {
                reason = "Sunucu ile bağlantı koptu.";
            }
            catch (ObjectDisposedException)
            {
                return; // Bağlantıyı biz kapattık; Disconnected zaten bildirildi
            }

            if (_connection == connection)
                CloseConnection(reason);
        }

        private void CloseConnection(string reason)
        {
            MessageConnection conn = _connection;
            if (conn == null) return;

            _connection = null;
            conn.Dispose();

            if (Disconnected != null)
                Disconnected(this, reason);
        }
    }

    /// <summary>Kullanıcıya gösterilebilecek bağlantı hatası.</summary>
    public class ChatConnectionException : Exception
    {
        public ChatConnectionException(string message) : base(message) { }
    }
}
