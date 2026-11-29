using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ChatCommon;

namespace ChatClient
{
    /// <summary>
    /// İstemci arayüzü: bağlan, mesaj gönder, özel mesaj, bağlantıyı kes, geçmişi kaydet.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly ChatClientCore _client = new ChatClientCore();

        public MainForm()
        {
            InitializeComponent();
            _client.MessageReceived += Client_MessageReceived;
            _client.Disconnected += Client_Disconnected;
        }

        // ================= Butonlar =================

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            btnConnect.Enabled = false;
            SetStatus("● Bağlanıyor...", Color.DarkOrange);

            try
            {
                string welcome = await _client.ConnectAsync(txtServer.Text, (int)numPort.Value, txtUserName.Text);
                AddLine(ChatMessage.Create(MessageType.System, "Sunucu", welcome).ToDisplayString());
                SetConnectedUi(true);
                txtMessage.Focus();
            }
            catch (ChatConnectionException ex)
            {
                SetConnectedUi(false);
                MessageBox.Show(ex.Message, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                SetConnectedUi(false);
                MessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDisconnect_Click(object sender, EventArgs e)
        {
            await _client.DisconnectAsync();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string text = txtMessage.Text.Trim();
            if (text.Length == 0)
                return;

            try
            {
                ChatMessage local;
                if (chkPrivate.Checked)
                {
                    string target = lstUsers.SelectedItem as string;
                    if (target == null)
                    {
                        MessageBox.Show("Özel mesaj için sağdaki listeden bir kullanıcı seçin.", "Uyarı",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (string.Equals(target, _client.UserName, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Kendinize özel mesaj gönderemezsiniz.", "Uyarı",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    await _client.SendPrivateAsync(target, text);
                    local = new ChatMessage { Type = MessageType.Private, From = _client.UserName, To = target, Text = text };
                }
                else
                {
                    await _client.SendChatAsync(text);
                    local = new ChatMessage { Type = MessageType.Chat, From = _client.UserName + " (ben)", Text = text };
                }

                AddLine(local.ToDisplayString()); // Gönderilen mesaj zaman bilgisiyle gösterilir
                txtMessage.Clear();
                txtMessage.Focus();
            }
            catch (ChatConnectionException ex)
            {
                MessageBox.Show(ex.Message, "Gönderim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveHistory_Click(object sender, EventArgs e)
        {
            if (lstMessages.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek mesaj yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            saveFileDialog.FileName = "chat_gecmisi_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
            if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                ChatHistoryLogger.SaveAll(saveFileDialog.FileName, lstMessages.Items.Cast<object>().Select(o => o.ToString()));
                MessageBox.Show("Geçmiş kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya yazılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_client.IsConnected)
                await _client.DisconnectAsync();
        }

        // ================= İstemci olayları =================

        private void Client_MessageReceived(object sender, ChatMessage msg)
        {
            RunOnUi(() =>
            {
                if (msg.Type == MessageType.UserList)
                {
                    string selected = lstUsers.SelectedItem as string;
                    lstUsers.Items.Clear();
                    if (msg.Users != null)
                        lstUsers.Items.AddRange(msg.Users);
                    if (selected != null && lstUsers.Items.Contains(selected))
                        lstUsers.SelectedItem = selected;
                    lblUsers.Text = "Çevrimiçi kullanıcılar (" + lstUsers.Items.Count + "):";
                }
                else
                {
                    AddLine(msg.ToDisplayString());
                }
            });
        }

        private void Client_Disconnected(object sender, string reason)
        {
            RunOnUi(() =>
            {
                AddLine(ChatMessage.Create(MessageType.System, "", reason).ToDisplayString());
                SetConnectedUi(false);
                lstUsers.Items.Clear();
                lblUsers.Text = "Çevrimiçi kullanıcılar:";
            });
        }

        // ================= Yardımcılar =================

        private void SetConnectedUi(bool connected)
        {
            btnConnect.Enabled = !connected;
            btnDisconnect.Enabled = connected;
            txtServer.Enabled = numPort.Enabled = txtUserName.Enabled = !connected;
            txtMessage.Enabled = btnSend.Enabled = connected;
            AcceptButton = connected ? btnSend : btnConnect; // Enter tuşu

            if (connected)
                SetStatus("● Bağlı: " + _client.UserName + " @ " + txtServer.Text + ":" + numPort.Value, Color.ForestGreen);
            else
                SetStatus("● Bağlı değil", Color.Firebrick);
        }

        private void SetStatus(string text, Color color)
        {
            lblConnStatus.Text = text;
            lblConnStatus.ForeColor = color;
        }

        private void AddLine(string line)
        {
            lstMessages.Items.Add(line);
            lstMessages.TopIndex = lstMessages.Items.Count - 1;
        }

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
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }
    }
}
