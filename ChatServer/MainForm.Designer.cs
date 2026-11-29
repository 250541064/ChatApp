namespace ChatServer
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
            this.grpSettings = new System.Windows.Forms.GroupBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.numPort = new System.Windows.Forms.NumericUpDown();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblClients = new System.Windows.Forms.Label();
            this.lvClients = new System.Windows.Forms.ListView();
            this.colUser = new System.Windows.Forms.ColumnHeader();
            this.colAddress = new System.Windows.Forms.ColumnHeader();
            this.colTime = new System.Windows.Forms.ColumnHeader();
            this.lblLog = new System.Windows.Forms.Label();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.lblBroadcast = new System.Windows.Forms.Label();
            this.txtBroadcast = new System.Windows.Forms.TextBox();
            this.btnBroadcast = new System.Windows.Forms.Button();
            this.grpSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            this.SuspendLayout();
            //
            // grpSettings
            //
            this.grpSettings.Controls.Add(this.lblPort);
            this.grpSettings.Controls.Add(this.numPort);
            this.grpSettings.Controls.Add(this.btnStart);
            this.grpSettings.Controls.Add(this.btnStop);
            this.grpSettings.Controls.Add(this.lblStatus);
            this.grpSettings.Location = new System.Drawing.Point(8, 8);
            this.grpSettings.Name = "grpSettings";
            this.grpSettings.Size = new System.Drawing.Size(760, 62);
            this.grpSettings.TabIndex = 0;
            this.grpSettings.TabStop = false;
            this.grpSettings.Text = "Sunucu Ayarları";
            //
            // lblPort
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(12, 28);
            this.lblPort.Name = "lblPort";
            this.lblPort.Text = "Port:";
            //
            // numPort
            //
            this.numPort.Location = new System.Drawing.Point(52, 24);
            this.numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numPort.Minimum = new decimal(new int[] { 1024, 0, 0, 0 });
            this.numPort.Name = "numPort";
            this.numPort.Size = new System.Drawing.Size(90, 23);
            this.numPort.TabIndex = 0;
            this.numPort.Value = new decimal(new int[] { 5000, 0, 0, 0 });
            //
            // btnStart
            //
            this.btnStart.Location = new System.Drawing.Point(160, 20);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(120, 30);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "Sunucuyu Başlat";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            //
            // btnStop
            //
            this.btnStop.Enabled = false;
            this.btnStop.Location = new System.Drawing.Point(290, 20);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(120, 30);
            this.btnStop.TabIndex = 2;
            this.btnStop.Text = "Sunucuyu Durdur";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.Firebrick;
            this.lblStatus.Location = new System.Drawing.Point(424, 27);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "● Durduruldu";
            //
            // lblClients
            //
            this.lblClients.AutoSize = true;
            this.lblClients.Location = new System.Drawing.Point(8, 78);
            this.lblClients.Name = "lblClients";
            this.lblClients.Text = "Bağlı istemciler (0):";
            //
            // lvClients
            //
            this.lvClients.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colUser, this.colAddress, this.colTime });
            this.lvClients.FullRowSelect = true;
            this.lvClients.GridLines = true;
            this.lvClients.Location = new System.Drawing.Point(8, 98);
            this.lvClients.Name = "lvClients";
            this.lvClients.Size = new System.Drawing.Size(360, 330);
            this.lvClients.TabIndex = 3;
            this.lvClients.UseCompatibleStateImageBehavior = false;
            this.lvClients.View = System.Windows.Forms.View.Details;
            //
            // colUser
            //
            this.colUser.Text = "Kullanıcı";
            this.colUser.Width = 110;
            //
            // colAddress
            //
            this.colAddress.Text = "IP:Port";
            this.colAddress.Width = 150;
            //
            // colTime
            //
            this.colTime.Text = "Bağlanma";
            this.colTime.Width = 80;
            //
            // lblLog
            //
            this.lblLog.AutoSize = true;
            this.lblLog.Location = new System.Drawing.Point(380, 78);
            this.lblLog.Name = "lblLog";
            this.lblLog.Text = "Sunucu günlüğü:";
            //
            // lstLog
            //
            this.lstLog.HorizontalScrollbar = true;
            this.lstLog.IntegralHeight = false;
            this.lstLog.Location = new System.Drawing.Point(380, 98);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(388, 330);
            this.lstLog.TabIndex = 4;
            //
            // lblBroadcast
            //
            this.lblBroadcast.AutoSize = true;
            this.lblBroadcast.Location = new System.Drawing.Point(8, 438);
            this.lblBroadcast.Name = "lblBroadcast";
            this.lblBroadcast.Text = "Tüm istemcilere sunucu duyurusu:";
            //
            // txtBroadcast
            //
            this.txtBroadcast.Location = new System.Drawing.Point(8, 458);
            this.txtBroadcast.Name = "txtBroadcast";
            this.txtBroadcast.Size = new System.Drawing.Size(640, 23);
            this.txtBroadcast.TabIndex = 5;
            //
            // btnBroadcast
            //
            this.btnBroadcast.Enabled = false;
            this.btnBroadcast.Location = new System.Drawing.Point(656, 456);
            this.btnBroadcast.Name = "btnBroadcast";
            this.btnBroadcast.Size = new System.Drawing.Size(112, 27);
            this.btnBroadcast.TabIndex = 6;
            this.btnBroadcast.Text = "Duyur";
            this.btnBroadcast.UseVisualStyleBackColor = true;
            this.btnBroadcast.Click += new System.EventHandler(this.btnBroadcast_Click);
            //
            // MainForm
            //
            this.AcceptButton = this.btnBroadcast;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(776, 494);
            this.Controls.Add(this.grpSettings);
            this.Controls.Add(this.lblClients);
            this.Controls.Add(this.lvClients);
            this.Controls.Add(this.lblLog);
            this.Controls.Add(this.lstLog);
            this.Controls.Add(this.lblBroadcast);
            this.Controls.Add(this.txtBroadcast);
            this.Controls.Add(this.btnBroadcast);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - Chat Sunucusu";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.grpSettings.ResumeLayout(false);
            this.grpSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpSettings;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblClients;
        private System.Windows.Forms.ListView lvClients;
        private System.Windows.Forms.ColumnHeader colUser;
        private System.Windows.Forms.ColumnHeader colAddress;
        private System.Windows.Forms.ColumnHeader colTime;
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.Label lblBroadcast;
        private System.Windows.Forms.TextBox txtBroadcast;
        private System.Windows.Forms.Button btnBroadcast;
    }
}
