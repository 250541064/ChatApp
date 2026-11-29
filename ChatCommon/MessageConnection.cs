using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ChatCommon
{
    /// <summary>
    /// Bir TcpClient üzerinde satır tabanlı mesaj gönderip alan sınıf.
    /// Hem sunucu (her istemci için) hem istemci tarafında kullanılır.
    /// </summary>
    public class MessageConnection : IDisposable
    {
        private readonly TcpClient _client;
        private readonly StreamReader _reader;
        private readonly StreamWriter _writer;
        private readonly SemaphoreSlim _writeLock = new SemaphoreSlim(1, 1); // Aynı anda tek yazma
        private bool _disposed;

        public MessageConnection(TcpClient client)
        {
            if (client == null)
                throw new ArgumentNullException("client");

            _client = client;
            NetworkStream stream = client.GetStream();
            var utf8 = new UTF8Encoding(false);
            _reader = new StreamReader(stream, utf8);
            _writer = new StreamWriter(stream, utf8) { AutoFlush = true };
            RemoteEndPoint = client.Client.RemoteEndPoint as IPEndPoint;
        }

        public IPEndPoint RemoteEndPoint { get; private set; }

        public bool IsConnected
        {
            get { return !_disposed && _client.Connected; }
        }

        public async Task SendAsync(ChatMessage message)
        {
            string line = MessageSerializer.Serialize(message);

            await _writeLock.WaitAsync();
            try
            {
                await _writer.WriteLineAsync(line);
            }
            finally
            {
                _writeLock.Release();
            }
        }

        /// <summary>
        /// Bir sonraki mesajı okur. Bağlantı karşı taraftan kapatıldıysa null döner.
        /// Geçersiz satırlar atlanır.
        /// </summary>
        public async Task<ChatMessage> ReceiveAsync()
        {
            while (true)
            {
                string line = await _reader.ReadLineAsync();
                if (line == null)
                    return null; // Bağlantı kapandı

                ChatMessage message = MessageSerializer.Deserialize(line);
                if (message != null)
                    return message;
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            try { _reader.Dispose(); } catch (Exception) { }
            try { _writer.Dispose(); } catch (Exception) { }
            try { _client.Close(); } catch (Exception) { }
            _writeLock.Dispose();
        }
    }
}
