namespace ChatServer;

partial class ServerForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pnlTop = new Panel();
        lblStatus = new Label();
        btnStop = new Button();
        btnStart = new Button();
        nudPort = new NumericUpDown();
        lblPort = new Label();
        splitMain = new SplitContainer();
        grpClients = new GroupBox();
        lvClients = new ListView();
        colUser = new ColumnHeader();
        colEndPoint = new ColumnHeader();
        colConnected = new ColumnHeader();
        colMessages = new ColumnHeader();
        pnlClientButtons = new Panel();
        lblClientCount = new Label();
        btnKick = new Button();
        grpLog = new GroupBox();
        lstLog = new ListBox();
        pnlBottom = new Panel();
        btnSaveLog = new Button();
        btnAnnounce = new Button();
        txtAnnouncement = new TextBox();
        lblAnnouncement = new Label();
        pnlTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        grpClients.SuspendLayout();
        pnlClientButtons.SuspendLayout();
        grpLog.SuspendLayout();
        pnlBottom.SuspendLayout();
        SuspendLayout();
        //
        // pnlTop
        //
        pnlTop.Controls.Add(lblStatus);
        pnlTop.Controls.Add(btnStop);
        pnlTop.Controls.Add(btnStart);
        pnlTop.Controls.Add(nudPort);
        pnlTop.Controls.Add(lblPort);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new Padding(8);
        pnlTop.Size = new Size(984, 52);
        pnlTop.TabIndex = 0;
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStatus.ForeColor = Color.Firebrick;
        lblStatus.Location = new Point(390, 16);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(140, 19);
        lblStatus.TabIndex = 4;
        lblStatus.Text = "● Sunucu durdu";
        //
        // btnStop
        //
        btnStop.Enabled = false;
        btnStop.Location = new Point(270, 11);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(100, 30);
        btnStop.TabIndex = 3;
        btnStop.Text = "Durdur";
        btnStop.UseVisualStyleBackColor = true;
        btnStop.Click += btnStop_Click;
        //
        // btnStart
        //
        btnStart.Location = new Point(160, 11);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(100, 30);
        btnStart.TabIndex = 2;
        btnStart.Text = "Başlat";
        btnStart.UseVisualStyleBackColor = true;
        btnStart.Click += btnStart_Click;
        //
        // nudPort
        //
        nudPort.Location = new Point(55, 15);
        nudPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        nudPort.Minimum = new decimal(new int[] { 1024, 0, 0, 0 });
        nudPort.Name = "nudPort";
        nudPort.Size = new Size(90, 23);
        nudPort.TabIndex = 1;
        nudPort.Value = new decimal(new int[] { 5000, 0, 0, 0 });
        //
        // lblPort
        //
        lblPort.AutoSize = true;
        lblPort.Location = new Point(14, 18);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(32, 15);
        lblPort.TabIndex = 0;
        lblPort.Text = "Port:";
        //
        // splitMain
        //
        splitMain.Dock = DockStyle.Fill;
        splitMain.Location = new Point(0, 52);
        splitMain.Name = "splitMain";
        //
        // splitMain.Panel1
        //
        splitMain.Panel1.Controls.Add(grpClients);
        splitMain.Panel1.Padding = new Padding(8, 0, 0, 0);
        //
        // splitMain.Panel2
        //
        splitMain.Panel2.Controls.Add(grpLog);
        splitMain.Panel2.Padding = new Padding(0, 0, 8, 0);
        splitMain.Size = new Size(984, 457);
        splitMain.SplitterDistance = 470;
        splitMain.TabIndex = 1;
        //
        // grpClients
        //
        grpClients.Controls.Add(lvClients);
        grpClients.Controls.Add(pnlClientButtons);
        grpClients.Dock = DockStyle.Fill;
        grpClients.Location = new Point(8, 0);
        grpClients.Name = "grpClients";
        grpClients.Size = new Size(462, 457);
        grpClients.TabIndex = 0;
        grpClients.TabStop = false;
        grpClients.Text = "Bağlı İstemciler";
        //
        // lvClients
        //
        lvClients.Columns.AddRange(new ColumnHeader[] { colUser, colEndPoint, colConnected, colMessages });
        lvClients.Dock = DockStyle.Fill;
        lvClients.FullRowSelect = true;
        lvClients.GridLines = true;
        lvClients.Location = new Point(3, 19);
        lvClients.MultiSelect = false;
        lvClients.Name = "lvClients";
        lvClients.Size = new Size(456, 395);
        lvClients.TabIndex = 0;
        lvClients.UseCompatibleStateImageBehavior = false;
        lvClients.View = View.Details;
        lvClients.SelectedIndexChanged += lvClients_SelectedIndexChanged;
        //
        // colUser
        //
        colUser.Text = "Kullanıcı Adı";
        colUser.Width = 120;
        //
        // colEndPoint
        //
        colEndPoint.Text = "IP:Port";
        colEndPoint.Width = 130;
        //
        // colConnected
        //
        colConnected.Text = "Bağlanma Zamanı";
        colConnected.Width = 120;
        //
        // colMessages
        //
        colMessages.Text = "Mesaj";
        colMessages.Width = 60;
        //
        // pnlClientButtons
        //
        pnlClientButtons.Controls.Add(lblClientCount);
        pnlClientButtons.Controls.Add(btnKick);
        pnlClientButtons.Dock = DockStyle.Bottom;
        pnlClientButtons.Location = new Point(3, 414);
        pnlClientButtons.Name = "pnlClientButtons";
        pnlClientButtons.Size = new Size(456, 40);
        pnlClientButtons.TabIndex = 1;
        //
        // lblClientCount
        //
        lblClientCount.AutoSize = true;
        lblClientCount.Location = new Point(3, 13);
        lblClientCount.Name = "lblClientCount";
        lblClientCount.Size = new Size(116, 15);
        lblClientCount.TabIndex = 1;
        lblClientCount.Text = "Bağlı istemci sayısı: 0";
        //
        // btnKick
        //
        btnKick.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnKick.Enabled = false;
        btnKick.Location = new Point(316, 6);
        btnKick.Name = "btnKick";
        btnKick.Size = new Size(137, 28);
        btnKick.TabIndex = 0;
        btnKick.Text = "Bağlantıyı Kes";
        btnKick.UseVisualStyleBackColor = true;
        btnKick.Click += btnKick_Click;
        //
        // grpLog
        //
        grpLog.Controls.Add(lstLog);
        grpLog.Dock = DockStyle.Fill;
        grpLog.Location = new Point(0, 0);
        grpLog.Name = "grpLog";
        grpLog.Size = new Size(502, 457);
        grpLog.TabIndex = 0;
        grpLog.TabStop = false;
        grpLog.Text = "Sunucu Günlüğü ve Mesajlar";
        //
        // lstLog
        //
        lstLog.Dock = DockStyle.Fill;
        lstLog.Font = new Font("Consolas", 9.75F);
        lstLog.FormattingEnabled = true;
        lstLog.HorizontalScrollbar = true;
        lstLog.IntegralHeight = false;
        lstLog.Location = new Point(3, 19);
        lstLog.Name = "lstLog";
        lstLog.Size = new Size(496, 435);
        lstLog.TabIndex = 0;
        //
        // pnlBottom
        //
        pnlBottom.Controls.Add(btnSaveLog);
        pnlBottom.Controls.Add(btnAnnounce);
        pnlBottom.Controls.Add(txtAnnouncement);
        pnlBottom.Controls.Add(lblAnnouncement);
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Location = new Point(0, 509);
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Size = new Size(984, 52);
        pnlBottom.TabIndex = 2;
        //
        // btnSaveLog
        //
        btnSaveLog.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSaveLog.Location = new Point(842, 11);
        btnSaveLog.Name = "btnSaveLog";
        btnSaveLog.Size = new Size(130, 30);
        btnSaveLog.TabIndex = 3;
        btnSaveLog.Text = "Günlüğü Kaydet";
        btnSaveLog.UseVisualStyleBackColor = true;
        btnSaveLog.Click += btnSaveLog_Click;
        //
        // btnAnnounce
        //
        btnAnnounce.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAnnounce.Enabled = false;
        btnAnnounce.Location = new Point(706, 11);
        btnAnnounce.Name = "btnAnnounce";
        btnAnnounce.Size = new Size(130, 30);
        btnAnnounce.TabIndex = 2;
        btnAnnounce.Text = "Duyuru Gönder";
        btnAnnounce.UseVisualStyleBackColor = true;
        btnAnnounce.Click += btnAnnounce_Click;
        //
        // txtAnnouncement
        //
        txtAnnouncement.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtAnnouncement.Location = new Point(70, 15);
        txtAnnouncement.MaxLength = 500;
        txtAnnouncement.Name = "txtAnnouncement";
        txtAnnouncement.PlaceholderText = "Tüm istemcilere gönderilecek duyuru...";
        txtAnnouncement.Size = new Size(628, 23);
        txtAnnouncement.TabIndex = 1;
        txtAnnouncement.KeyDown += txtAnnouncement_KeyDown;
        //
        // lblAnnouncement
        //
        lblAnnouncement.AutoSize = true;
        lblAnnouncement.Location = new Point(14, 18);
        lblAnnouncement.Name = "lblAnnouncement";
        lblAnnouncement.Size = new Size(48, 15);
        lblAnnouncement.TabIndex = 0;
        lblAnnouncement.Text = "Duyuru:";
        //
        // ServerForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(984, 561);
        Controls.Add(splitMain);
        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);
        MinimumSize = new Size(760, 400);
        Name = "ServerForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Chat - Sunucu";
        FormClosing += ServerForm_FormClosing;
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudPort).EndInit();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        grpClients.ResumeLayout(false);
        pnlClientButtons.ResumeLayout(false);
        pnlClientButtons.PerformLayout();
        grpLog.ResumeLayout(false);
        pnlBottom.ResumeLayout(false);
        pnlBottom.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlTop;
    private Label lblPort;
    private NumericUpDown nudPort;
    private Button btnStart;
    private Button btnStop;
    private Label lblStatus;
    private SplitContainer splitMain;
    private GroupBox grpClients;
    private ListView lvClients;
    private ColumnHeader colUser;
    private ColumnHeader colEndPoint;
    private ColumnHeader colConnected;
    private ColumnHeader colMessages;
    private Panel pnlClientButtons;
    private Label lblClientCount;
    private Button btnKick;
    private GroupBox grpLog;
    private ListBox lstLog;
    private Panel pnlBottom;
    private Label lblAnnouncement;
    private TextBox txtAnnouncement;
    private Button btnAnnounce;
    private Button btnSaveLog;
}
