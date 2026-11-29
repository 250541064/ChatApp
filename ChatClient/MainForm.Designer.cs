namespace ChatClient
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpConn = new System.Windows.Forms.GroupBox();
            this.lblServer = new System.Windows.Forms.Label();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.numPort = new System.Windows.Forms.NumericUpDown();
            this.lblUser = new System.Windows.Forms.Label();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.lblConnStatus = new System.Windows.Forms.Label();
            this.lstMessages = new System.Windows.Forms.ListBox();
            this.lblUsers = new System.Windows.Forms.Label();
            this.lstUsers = new System.Windows.Forms.ListBox();
            this.chkPrivate = new System.Windows.Forms.CheckBox();
            this.btnSaveHistory = new System.Windows.Forms.Button();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.grpConn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            this.SuspendLayout();
            //
            // grpConn
            //
            this.grpConn.Controls.Add(this.lblServer);
            this.grpConn.Controls.Add(this.txtServer);
            this.grpConn.Controls.Add(this.lblPort);
            this.grpConn.Controls.Add(this.numPort);
            this.grpConn.Controls.Add(this.lblUser);
            this.grpConn.Controls.Add(this.txtUserName);
            this.grpConn.Controls.Add(this.btnConnect);
            this.grpConn.Controls.Add(this.btnDisconnect);
            this.grpConn.Location = new System.Drawing.Point(8, 8);
            this.grpConn.Name = "grpConn";
            this.grpConn.Size = new System.Drawing.Size(784, 62);
            this.grpConn.TabIndex = 0;
            this.grpConn.TabStop = false;
            this.grpConn.Text = "Bağlantı";
            //
            // lblServer
            //
            this.lblServer.AutoSize = true;
            this.lblServer.Location = new System.Drawing.Point(12, 28);
            this.lblServer.Name = "lblServer";
            this.lblServer.Text = "Sunucu:";
            //
            // txtServer
            //
            this.txtServer.Location = new System.Drawing.Point(66, 24);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(120, 23);
            this.txtServer.TabIndex = 0;
            this.txtServer.Text = "127.0.0.1";
            //
            // lblPort
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(196, 28);
            this.lblPort.Name = "lblPort";
            this.lblPort.Text = "Port:";
            //
            // numPort
            //
            this.numPort.Location = new System.Drawing.Point(234, 24);
            this.numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPort.Name = "numPort";
            this.numPort.Size = new System.Drawing.Size(70, 23);
            this.numPort.TabIndex = 1;
            this.numPort.Value = new decimal(new int[] { 5000, 0, 0, 0 });
            //
            // lblUser
            //
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(314, 28);
            this.lblUser.Name = "lblUser";
            this.lblUser.Text = "Kullanıcı adı:";
            //
            // txtUserName
            //
            this.txtUserName.Location = new System.Drawing.Point(398, 24);
            this.txtUserName.MaxLength = 20;
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(130, 23);
            this.txtUserName.TabIndex = 2;
            //
            // btnConnect
            //
            this.btnConnect.Location = new System.Drawing.Point(540, 20);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(110, 30);
            this.btnConnect.TabIndex = 3;
            this.btnConnect.Text = "Bağlan";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            //
            // btnDisconnect
            //
            this.btnDisconnect.Enabled = false;
            this.btnDisconnect.Location = new System.Drawing.Point(658, 20);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(116, 30);
            this.btnDisconnect.TabIndex = 4;
            this.btnDisconnect.Text = "Bağlantıyı Kes";
            this.btnDisconnect.UseVisualStyleBackColor = true;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            //
            // lblConnStatus
            //
            this.lblConnStatus.AutoSize = true;
            this.lblConnStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblConnStatus.ForeColor = System.Drawing.Color.Firebrick;
            this.lblConnStatus.Location = new System.Drawing.Point(8, 76);
            this.lblConnStatus.Name = "lblConnStatus";
            this.lblConnStatus.Text = "● Bağlı değil";
            //
            // lstMessages
            //
            this.lstMessages.HorizontalScrollbar = true;
            this.lstMessages.IntegralHeight = false;
            this.lstMessages.Location = new System.Drawing.Point(8, 98);
            this.lstMessages.Name = "lstMessages";
            this.lstMessages.Size = new System.Drawing.Size(600, 340);
            this.lstMessages.TabIndex = 5;
            //
            // lblUsers
            //
            this.lblUsers.AutoSize = true;
            this.lblUsers.Location = new System.Drawing.Point(618, 78);
            this.lblUsers.Name = "lblUsers";
            this.lblUsers.Text = "Çevrimiçi kullanıcılar:";
            //
            // lstUsers
            //
            this.lstUsers.IntegralHeight = false;
            this.lstUsers.Location = new System.Drawing.Point(618, 98);
            this.lstUsers.Name = "lstUsers";
            this.lstUsers.Size = new System.Drawing.Size(174, 288);
            this.lstUsers.TabIndex = 6;
            //
            // chkPrivate
            //
            this.chkPrivate.AutoSize = true;
            this.chkPrivate.Location = new System.Drawing.Point(618, 392);
            this.chkPrivate.Name = "chkPrivate";
            this.chkPrivate.TabIndex = 7;
            this.chkPrivate.Text = "Seçili kişiye özel mesaj";
            //
            // btnSaveHistory
            //
            this.btnSaveHistory.Location = new System.Drawing.Point(618, 414);
            this.btnSaveHistory.Name = "btnSaveHistory";
            this.btnSaveHistory.Size = new System.Drawing.Size(174, 26);
            this.btnSaveHistory.TabIndex = 8;
            this.btnSaveHistory.Text = "Geçmişi Kaydet (.txt)";
            this.btnSaveHistory.UseVisualStyleBackColor = true;
            this.btnSaveHistory.Click += new System.EventHandler(this.btnSaveHistory_Click);
            //
            // txtMessage
            //
            this.txtMessage.Enabled = false;
            this.txtMessage.Location = new System.Drawing.Point(8, 450);
            this.txtMessage.MaxLength = 500;
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Size = new System.Drawing.Size(600, 23);
            this.txtMessage.TabIndex = 9;
            //
            // btnSend
            //
            this.btnSend.Enabled = false;
            this.btnSend.Location = new System.Drawing.Point(618, 448);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(174, 27);
            this.btnSend.TabIndex = 10;
            this.btnSend.Text = "Mesaj Gönder";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            //
            // saveFileDialog
            //
            this.saveFileDialog.DefaultExt = "txt";
            this.saveFileDialog.Filter = "Metin dosyası (*.txt)|*.txt";
            //
            // MainForm
            //
            this.AcceptButton = this.btnConnect;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 484);
            this.Controls.Add(this.grpConn);
            this.Controls.Add(this.lblConnStatus);
            this.Controls.Add(this.lstMessages);
            this.Controls.Add(this.lblUsers);
            this.Controls.Add(this.lstUsers);
            this.Controls.Add(this.chkPrivate);
            this.Controls.Add(this.btnSaveHistory);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.btnSend);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - Chat İstemcisi";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.grpConn.ResumeLayout(false);
            this.grpConn.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpConn;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Label lblConnStatus;
        private System.Windows.Forms.ListBox lstMessages;
        private System.Windows.Forms.Label lblUsers;
        private System.Windows.Forms.ListBox lstUsers;
        private System.Windows.Forms.CheckBox chkPrivate;
        private System.Windows.Forms.Button btnSaveHistory;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
    }
}
