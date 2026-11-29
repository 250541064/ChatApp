using System;
using System.Drawing;
using System.Net.Sockets;
using System.Windows.Forms;
using ChatCommon;

namespace ChatServer
{
    /// <summary>
    /// Sunucu arayüzü: başlat/durdur, bağlı istemci listesi, günlük ve duyuru.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly ChatServerCore _server = new ChatServerCore();

        public MainForm()
        {
            InitializeComponent();
            _server.LogMessage += Server_LogMessage;
            _server.ClientsChanged += Server_ClientsChanged;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                _server.Start((int)numPort.Value);
                SetRunningUi(true);
            }
            catch (SocketException ex)
            {
                MessageBox.Show("Sunucu başlatılamadı. Port kullanımda olabilir.\n\nAyrıntı: " + ex.Message,
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _server.Stop();
            SetRunningUi(false);
        }

        private async void btnBroadcast_Click(object sender, EventArgs e)
        {
            string text = txtBroadcast.Text.Trim();
            if (text.Length == 0 || !_server.IsRunning)
                return;

            await _server.BroadcastAsync(ChatMessage.Create(MessageType.System, "Sunucu", "Duyuru: " + text), null);
            txtBroadcast.Clear();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _server.Stop();
        }

        // --------- Sunucu olayları (arka plan iş parçacığından gelebilir) ---------

        private void Server_LogMessage(object sender, string line)
        {
            RunOnUi(() =>
            {
                lstLog.Items.Add(line);
                lstLog.TopIndex = lstLog.Items.Count - 1;
            });
        }

        private void Server_ClientsChanged(object sender, EventArgs e)
        {
            RunOnUi(RefreshClientList);
        }

        private void RefreshClientList()
        {
            lvClients.BeginUpdate();
            lvClients.Items.Clear();
            foreach (ClientSession c in _server.GetClients())
            {
                var item = new ListViewItem(c.UserName);
                item.SubItems.Add(c.EndPointText);
                item.SubItems.Add(c.ConnectedAt.ToString("HH:mm:ss"));
                lvClients.Items.Add(item);
            }
            lvClients.EndUpdate();
            lblClients.Text = "Bağlı istemciler (" + lvClients.Items.Count + "):";
        }

        private void SetRunningUi(bool running)
        {
            btnStart.Enabled = !running;
            btnStop.Enabled = running;
            numPort.Enabled = !running;
            btnBroadcast.Enabled = running;
            lblStatus.Text = running ? "● Çalışıyor (port " + _server.Port + ")" : "● Durduruldu";
            lblStatus.ForeColor = running ? Color.ForestGreen : Color.Firebrick;
        }

        /// <summary>Kontrolleri yalnızca UI iş parçacığından güncellemek için yardımcı.</summary>
        private void RunOnUi(Action action)
        {
            if (IsDisposed || Disposing || !IsHandleCreated) return;
            try
            {
                if (InvokeRequired)
                    BeginInvoke(action);
                else
                    action();
            }
            catch (ObjectDisposedException) { }      // Form kapanırken gelen geç olaylar
            catch (InvalidOperationException) { }
        }
    }
}
