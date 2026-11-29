using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using ChatCommon;

namespace ChatServer
{
    /// <summary>
    /// TcpListener ile istemcileri kabul eden, mesajları dağıtan sunucu sınıfı.
    /// Arayüzden bağımsızdır; form yalnızca olaylara abone olur.
    /// </summary>
    public class ChatServerCore
    {
        private TcpListener _listener;
        private readonly List<ClientSession> _sessions = new List<ClientSession>();
        private readonly object _sessionLock = new object();
        private ChatHistoryLogger _history;

        public bool IsRunning { get; private set; }
        public int Port { get; private set; }

        /// <summary>Sunucu günlüğüne yazılacak satır.</summary>
        public event EventHandler<string> LogMessage;

        /// <summary>Bağlı istemci listesi değiştiğinde.</summary>
        public event EventHandler ClientsChanged;

        /// <summary>Anlık bağlı (giriş yapmış) istemcilerin kopyası.</summary>
        public List<ClientSession> GetClients()
        {
            lock (_sessionLock)
            {
                return _sessions.Where(s => s.UserName != null).ToList();
            }
        }

        public void Start(int port)
        {
            if (IsRunning)
                throw new InvalidOperationException("Sunucu zaten çalışıyor.");

            // IPAddress.Any: aynı bilgisayardan ve yerel ağdan bağlantı kabul eder
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start(); // Port kullanımdaysa SocketException fırlatır
            Port = port;
            IsRunning = true;

            string historyFile = Path.Combine(AppContext.BaseDirectory, "history",
                "chat_" + DateTime.Now.ToString("yyyyMMdd") + ".txt");
            _history = new ChatHistoryLogger(historyFile);

            Log("Sunucu " + port + " portunda başlatıldı. Geçmiş dosyası: " + historyFile);
            var acceptTask = AcceptLoopAsync();
        }

        public void Stop()
        {
            if (!IsRunning) return;
            IsRunning = false;

            try { _listener.Stop(); } catch (Exception) { }

            List<ClientSession> copy;
            lock (_sessionLock)
            {
                copy = _sessions.ToList();
                _sessions.Clear();
            }
            foreach (ClientSession s in copy)
                s.Connection.Dispose();

            Log("Sunucu durduruldu.");
            OnClientsChanged();
        }

        private async Task AcceptLoopAsync()
        {
            while (IsRunning)
            {
                TcpClient tcp;
                try
                {
                    tcp = await _listener.AcceptTcpClientAsync();
                }
                catch (Exception)
                {
                    // Stop() çağrıldığında listener kapanır ve buraya düşülür
                    break;
                }

                var session = new ClientSession(new MessageConnection(tcp));
                lock (_sessionLock) { _sessions.Add(session); }
                Log("Yeni bağlantı: " + session.EndPointText);

                var clientTask = HandleClientAsync(session);
            }
        }

        private async Task HandleClientAsync(ClientSession session)
        {
            try
            {
                // 1) İlk mesaj Join olmalı
                ChatMessage first = await session.Connection.ReceiveAsync();
                if (first == null || first.Type != MessageType.Join)
                {
                    Log(session.EndPointText + " geçersiz ilk mesaj gönderdi, bağlantı kapatıldı.");
                    return;
                }

                string error = ValidateUserName(first.From);
                if (error != null)
                {
                    await session.TrySendAsync(ChatMessage.Create(MessageType.JoinRejected, "Sunucu", error));
                    Log(session.EndPointText + " reddedildi: " + error);
                    return;
                }

                session.UserName = first.From.Trim();
                await session.TrySendAsync(ChatMessage.Create(MessageType.JoinAccepted, "Sunucu",
                    "Sohbete hoş geldin, " + session.UserName + "!"));

                await BroadcastAsync(ChatMessage.Create(MessageType.System, "Sunucu", session.UserName + " sohbete katıldı."), null);
                await BroadcastUserListAsync();
                OnClientsChanged();

                // 2) Mesaj döngüsü
                while (IsRunning)
                {
                    ChatMessage msg = await session.Connection.ReceiveAsync();
                    if (msg == null || msg.Type == MessageType.Leave)
                        break;

                    msg.From = session.UserName;   // Gönderen adı sunucuda zorlanır (sahtecilik engellenir)
                    msg.Timestamp = DateTime.Now;

                    if (msg.Type == MessageType.Chat)
                    {
                        Log(FormatForLog(msg));
                        await BroadcastAsync(msg, session);
                    }
                    else if (msg.Type == MessageType.Private)
                    {
                        await SendPrivateAsync(session, msg);
                    }
                }
            }
            catch (IOException)
            {
                // İstemci beklenmedik şekilde koptu
            }
            catch (ObjectDisposedException)
            {
                // Sunucu durduruldu
            }
            catch (Exception ex)
            {
                Log("Hata (" + session.EndPointText + "): " + ex.Message);
            }
            finally
            {
                await RemoveSessionAsync(session);
            }
        }

        private string ValidateUserName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Kullanıcı adı boş olamaz.";

            name = name.Trim();
            if (name.Length > 20)
                return "Kullanıcı adı en fazla 20 karakter olabilir.";

            lock (_sessionLock)
            {
                if (_sessions.Any(s => s.UserName != null &&
                                       string.Equals(s.UserName, name, StringComparison.OrdinalIgnoreCase)))
                    return "'" + name + "' adı kullanımda. Başka bir ad seçin.";
            }
            return null;
        }

        private async Task SendPrivateAsync(ClientSession sender, ChatMessage msg)
        {
            ClientSession target;
            lock (_sessionLock)
            {
                target = _sessions.FirstOrDefault(s => s.UserName != null &&
                    string.Equals(s.UserName, msg.To, StringComparison.OrdinalIgnoreCase));
            }

            if (target == null)
            {
                await sender.TrySendAsync(ChatMessage.Create(MessageType.System, "Sunucu",
                    "'" + msg.To + "' adlı kullanıcı bulunamadı."));
                return;
            }

            Log(FormatForLog(msg));
            await target.TrySendAsync(msg);
        }

        private async Task RemoveSessionAsync(ClientSession session)
        {
            bool removed;
            lock (_sessionLock) { removed = _sessions.Remove(session); }
            session.Connection.Dispose();

            if (!removed) return;

            if (session.UserName != null)
            {
                Log(session.UserName + " (" + session.EndPointText + ") ayrıldı.");
                await BroadcastAsync(ChatMessage.Create(MessageType.System, "Sunucu", session.UserName + " sohbetten ayrıldı."), null);
                await BroadcastUserListAsync();
            }
            else
            {
                Log(session.EndPointText + " bağlantısı kapandı.");
            }
            OnClientsChanged();
        }

        /// <summary>Mesajı giriş yapmış tüm istemcilere gönderir (except: hariç tutulacak istemci).</summary>
        public async Task BroadcastAsync(ChatMessage message, ClientSession except)
        {
            if (message.Type == MessageType.System)
                Log(FormatForLog(message));

            foreach (ClientSession s in GetClients())
            {
                if (s != except)
                    await s.TrySendAsync(message);
            }
        }

        private async Task BroadcastUserListAsync()
        {
            var msg = ChatMessage.Create(MessageType.UserList, "Sunucu", null);
            msg.Users = GetClients().Select(c => c.UserName).OrderBy(n => n).ToArray();
            await BroadcastAsync(msg, null);
        }

        private static string FormatForLog(ChatMessage msg)
        {
            switch (msg.Type)
            {
                case MessageType.Chat: return msg.From + ": " + msg.Text;
                case MessageType.Private: return "(Özel) " + msg.From + " -> " + msg.To + ": " + msg.Text;
                default: return "*** " + msg.Text;
            }
        }

        /// <summary>Satırı zaman bilgisiyle günlüğe ve geçmiş dosyasına yazar.</summary>
        private void Log(string text)
        {
            string line = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + text;

            if (_history != null)
                _history.Append(DateTime.Now.ToString("dd.MM.yyyy ") + line);

            if (LogMessage != null)
                LogMessage(this, line);
        }

        private void OnClientsChanged()
        {
            if (ClientsChanged != null)
                ClientsChanged(this, EventArgs.Empty);
        }
    }
}
