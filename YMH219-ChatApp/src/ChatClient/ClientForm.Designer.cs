namespace ChatClient;

partial class ClientForm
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
        btnDisconnect = new Button();
        btnConnect = new Button();
        txtUserName = new TextBox();
        lblUserName = new Label();
        nudPort = new NumericUpDown();
        lblPort = new Label();
        txtHost = new TextBox();
        lblHost = new Label();
        splitMain = new SplitContainer();
        grpMessages = new GroupBox();
        rtbMessages = new RichTextBox();
        grpUsers = new GroupBox();
        lstUsers = new ListBox();
        pnlUsersBottom = new Panel();
        btnEveryone = new Button();
        lblUsersHint = new Label();
        pnlBottom = new Panel();
        btnSaveHistory = new Button();
        btnSend = new Button();
        txtMessage = new TextBox();
        lblTarget = new Label();
        pnlTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        grpMessages.SuspendLayout();
        grpUsers.SuspendLayout();
        pnlUsersBottom.SuspendLayout();
        pnlBottom.SuspendLayout();
        SuspendLayout();
        //
        // pnlTop
        //
        pnlTop.Controls.Add(lblStatus);
        pnlTop.Controls.Add(btnDisconnect);
        pnlTop.Controls.Add(btnConnect);
        pnlTop.Controls.Add(txtUserName);
        pnlTop.Controls.Add(lblUserName);
        pnlTop.Controls.Add(nudPort);
        pnlTop.Controls.Add(lblPort);
        pnlTop.Controls.Add(txtHost);
        pnlTop.Controls.Add(lblHost);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Size = new Size(884, 84);
        pnlTop.TabIndex = 0;
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStatus.ForeColor = Color.Firebrick;
        lblStatus.Location = new Point(14, 54);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(124, 19);
        lblStatus.TabIndex = 8;
        lblStatus.Text = "● Bağlı değil";
        //
        // btnDisconnect
        //
        btnDisconnect.Enabled = false;
        btnDisconnect.Location = new Point(704, 11);
        btnDisconnect.Name = "btnDisconnect";
        btnDisconnect.Size = new Size(130, 30);
        btnDisconnect.TabIndex = 7;
        btnDisconnect.Text = "Bağlantıyı Kes";
        btnDisconnect.UseVisualStyleBackColor = true;
        btnDisconnect.Click += btnDisconnect_Click;
        //
        // btnConnect
        //
        btnConnect.Location = new Point(588, 11);
        btnConnect.Name = "btnConnect";
        btnConnect.Size = new Size(110, 30);
        btnConnect.TabIndex = 6;
        btnConnect.Text = "Bağlan";
        btnConnect.UseVisualStyleBackColor = true;
        btnConnect.Click += btnConnect_Click;
        //
        // txtUserName
        //
        txtUserName.Location = new Point(432, 15);
        txtUserName.MaxLength = 20;
        txtUserName.Name = "txtUserName";
        txtUserName.PlaceholderText = "ör. ahmet";
        txtUserName.Size = new Size(140, 23);
        txtUserName.TabIndex = 5;
        txtUserName.KeyDown += txtUserName_KeyDown;
        //
        // lblUserName
        //
        lblUserName.AutoSize = true;
        lblUserName.Location = new Point(352, 18);
        lblUserName.Name = "lblUserName";
        lblUserName.Size = new Size(74, 15);
        lblUserName.TabIndex = 4;
        lblUserName.Text = "Kullanıcı Adı:";
        //
        // nudPort
        //
        nudPort.Location = new Point(262, 15);
        nudPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        nudPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudPort.Name = "nudPort";
        nudPort.Size = new Size(75, 23);
        nudPort.TabIndex = 3;
        nudPort.Value = new decimal(new int[] { 5000, 0, 0, 0 });
        //
        // lblPort
        //
        lblPort.AutoSize = true;
        lblPort.Location = new Point(224, 18);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(32, 15);
        lblPort.TabIndex = 2;
        lblPort.Text = "Port:";
        //
        // txtHost
        //
        txtHost.Location = new Point(86, 15);
        txtHost.Name = "txtHost";
        txtHost.Size = new Size(125, 23);
        txtHost.TabIndex = 1;
        txtHost.Text = "127.0.0.1";
        //
        // lblHost
        //
        lblHost.AutoSize = true;
        lblHost.Location = new Point(14, 18);
        lblHost.Name = "lblHost";
        lblHost.Size = new Size(66, 15);
        lblHost.TabIndex = 0;
        lblHost.Text = "Sunucu IP:";
        //
        // splitMain
        //
        splitMain.Dock = DockStyle.Fill;
        splitMain.FixedPanel = FixedPanel.Panel2;
        splitMain.Location = new Point(0, 84);
        splitMain.Name = "splitMain";
        //
        // splitMain.Panel1
        //
        splitMain.Panel1.Controls.Add(grpMessages);
        splitMain.Panel1.Padding = new Padding(8, 0, 0, 0);
        //
        // splitMain.Panel2
        //
        splitMain.Panel2.Controls.Add(grpUsers);
        splitMain.Panel2.Padding = new Padding(0, 0, 8, 0);
        splitMain.Size = new Size(884, 425);
        splitMain.SplitterDistance = 650;
        splitMain.TabIndex = 1;
        //
        // grpMessages
        //
        grpMessages.Controls.Add(rtbMessages);
        grpMessages.Dock = DockStyle.Fill;
        grpMessages.Location = new Point(8, 0);
        grpMessages.Name = "grpMessages";
        grpMessages.Size = new Size(642, 425);
        grpMessages.TabIndex = 0;
        grpMessages.TabStop = false;
        grpMessages.Text = "Mesajlar";
        //
        // rtbMessages
        //
        rtbMessages.BackColor = Color.White;
        rtbMessages.Dock = DockStyle.Fill;
        rtbMessages.Font = new Font("Segoe UI", 10F);
        rtbMessages.Location = new Point(3, 19);
        rtbMessages.Name = "rtbMessages";
        rtbMessages.ReadOnly = true;
        rtbMessages.Size = new Size(636, 403);
        rtbMessages.TabIndex = 0;
        rtbMessages.TabStop = false;
        rtbMessages.Text = "";
        //
        // grpUsers
        //
        grpUsers.Controls.Add(lstUsers);
        grpUsers.Controls.Add(pnlUsersBottom);
        grpUsers.Dock = DockStyle.Fill;
        grpUsers.Location = new Point(0, 0);
        grpUsers.Name = "grpUsers";
        grpUsers.Size = new Size(222, 425);
        grpUsers.TabIndex = 0;
        grpUsers.TabStop = false;
        grpUsers.Text = "Çevrimiçi Kullanıcılar";
        //
        // lstUsers
        //
        lstUsers.Dock = DockStyle.Fill;
        lstUsers.Font = new Font("Segoe UI", 10F);
        lstUsers.FormattingEnabled = true;
        lstUsers.IntegralHeight = false;
        lstUsers.Location = new Point(3, 19);
        lstUsers.Name = "lstUsers";
        lstUsers.Size = new Size(216, 323);
        lstUsers.TabIndex = 0;
        lstUsers.SelectedIndexChanged += lstUsers_SelectedIndexChanged;
        //
        // pnlUsersBottom
        //
        pnlUsersBottom.Controls.Add(btnEveryone);
        pnlUsersBottom.Controls.Add(lblUsersHint);
        pnlUsersBottom.Dock = DockStyle.Bottom;
        pnlUsersBottom.Location = new Point(3, 342);
        pnlUsersBottom.Name = "pnlUsersBottom";
        pnlUsersBottom.Size = new Size(216, 80);
        pnlUsersBottom.TabIndex = 1;
        //
        // btnEveryone
        //
        btnEveryone.Dock = DockStyle.Bottom;
        btnEveryone.Location = new Point(0, 50);
        btnEveryone.Name = "btnEveryone";
        btnEveryone.Size = new Size(216, 30);
        btnEveryone.TabIndex = 1;
        btnEveryone.Text = "Herkese Gönder";
        btnEveryone.UseVisualStyleBackColor = true;
        btnEveryone.Click += btnEveryone_Click;
        //
        // lblUsersHint
        //
        lblUsersHint.Dock = DockStyle.Top;
        lblUsersHint.ForeColor = Color.DimGray;
        lblUsersHint.Location = new Point(0, 0);
        lblUsersHint.Name = "lblUsersHint";
        lblUsersHint.Size = new Size(216, 45);
        lblUsersHint.TabIndex = 0;
        lblUsersHint.Text = "Özel mesaj göndermek için listeden bir kullanıcı seçin.";
        //
        // pnlBottom
        //
        pnlBottom.Controls.Add(btnSaveHistory);
        pnlBottom.Controls.Add(btnSend);
        pnlBottom.Controls.Add(txtMessage);
        pnlBottom.Controls.Add(lblTarget);
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Location = new Point(0, 509);
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Size = new Size(884, 52);
        pnlBottom.TabIndex = 2;
        //
        // btnSaveHistory
        //
        btnSaveHistory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSaveHistory.Location = new Point(742, 11);
        btnSaveHistory.Name = "btnSaveHistory";
        btnSaveHistory.Size = new Size(130, 30);
        btnSaveHistory.TabIndex = 3;
        btnSaveHistory.Text = "Geçmişi Kaydet";
        btnSaveHistory.UseVisualStyleBackColor = true;
        btnSaveHistory.Click += btnSaveHistory_Click;
        //
        // btnSend
        //
        btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSend.Enabled = false;
        btnSend.Location = new Point(616, 11);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(120, 30);
        btnSend.TabIndex = 2;
        btnSend.Text = "Mesaj Gönder";
        btnSend.UseVisualStyleBackColor = true;
        btnSend.Click += btnSend_Click;
        //
        // txtMessage
        //
        txtMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtMessage.Enabled = false;
        txtMessage.Location = new Point(150, 15);
        txtMessage.MaxLength = 500;
        txtMessage.Name = "txtMessage";
        txtMessage.PlaceholderText = "Mesajınızı yazın ve Enter'a basın...";
        txtMessage.Size = new Size(458, 23);
        txtMessage.TabIndex = 1;
        txtMessage.KeyDown += txtMessage_KeyDown;
        //
        // lblTarget
        //
        lblTarget.AutoEllipsis = true;
        lblTarget.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTarget.Location = new Point(10, 18);
        lblTarget.Name = "lblTarget";
        lblTarget.Size = new Size(136, 15);
        lblTarget.TabIndex = 0;
        lblTarget.Text = "Alıcı: Herkes";
        //
        // ClientForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(884, 561);
        Controls.Add(splitMain);
        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);
        MinimumSize = new Size(860, 400);
        Name = "ClientForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Chat - İstemci";
        FormClosing += ClientForm_FormClosing;
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudPort).EndInit();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        grpMessages.ResumeLayout(false);
        grpUsers.ResumeLayout(false);
        pnlUsersBottom.ResumeLayout(false);
        pnlBottom.ResumeLayout(false);
        pnlBottom.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlTop;
    private Label lblHost;
    private TextBox txtHost;
    private Label lblPort;
    private NumericUpDown nudPort;
    private Label lblUserName;
    private TextBox txtUserName;
    private Button btnConnect;
    private Button btnDisconnect;
    private Label lblStatus;
    private SplitContainer splitMain;
    private GroupBox grpMessages;
    private RichTextBox rtbMessages;
    private GroupBox grpUsers;
    private ListBox lstUsers;
    private Panel pnlUsersBottom;
    private Label lblUsersHint;
    private Button btnEveryone;
    private Panel pnlBottom;
    private Label lblTarget;
    private TextBox txtMessage;
    private Button btnSend;
    private Button btnSaveHistory;
}
