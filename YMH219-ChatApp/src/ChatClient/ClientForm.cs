using System.Net.Sockets;
using ChatCommon;

namespace ChatClient;

/// <summary>
/// İstemci arayüzü. Sunucuya bağlanma, mesaj gönderme/alma, özel mesaj
/// ve mesaj geçmişini dosyaya kaydetme işlemlerini sağlar.
/// </summary>
public partial class ClientForm : Form
{
    private readonly ChatClientConnection _connection = new();
    private readonly List<string> _history = new();
    private bool _busy;

    public ClientForm()
    {
        InitializeComponent();

        // Bağlantı olayları arka plan iş parçacığından gelir; arayüz UI iş parçacığında güncellenir.
        _connection.MessageReceived += msg => RunOnUi(() => AppendMessage(msg));
        _connection.UserListReceived += users => RunOnUi(() => UpdateUserList(users));
        _connection.Disconnected += reason => RunOnUi(() => OnDisconnected(reason));

        UpdateUiState();
    }

    // ------------------------------------------------------------------
    // Bağlan / Bağlantıyı Kes
    // ------------------------------------------------------------------

    private async void btnConnect_Click(object sender, EventArgs e)
    {
        string host = txtHost.Text.Trim();
        string userName = txtUserName.Text.Trim();

        if (host.Length == 0)
        {
            ShowWarning("Lütfen sunucu IP adresini girin.");
            txtHost.Focus();
            return;
        }
        if (userName.Length == 0)
        {
            ShowWarning("Lütfen bir kullanıcı adı girin.");
            txtUserName.Focus();
            return;
        }

        _busy = true;
        UpdateUiState();
        SetStatus("● Bağlanıyor...", Color.DarkOrange);

        try
        {
            ChatMessage welcome = await _connection.ConnectAsync(host, (int)nudPort.Value, userName);
            AppendMessage(new ChatMessage(MessageType.System, null, welcome.Text));
            Text = $"YMH219 Chat - İstemci ({userName})";
            txtMessage.Focus();
        }
        catch (SocketException ex)
        {
            ShowError($"Sunucuya bağlanılamadı. Sunucunun çalıştığından, IP ve port bilgisinin doğru olduğundan emin olun.\n\nAyrıntı: {ex.Message}");
        }
        catch (TimeoutException ex)
        {
            ShowError(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            // Sunucu katılımı reddetti (ör. kullanıcı adı kullanımda)
            ShowError($"Sunucu bağlantıyı reddetti: {ex.Message}");
        }
        catch (Exception ex)
        {
            ShowError($"Bağlantı hatası: {ex.Message}");
        }
        finally
        {
            _busy = false;
            UpdateUiState();
        }
    }

    private async void btnDisconnect_Click(object sender, EventArgs e)
    {
        _busy = true;
        UpdateUiState();
        try
        {
            await _connection.DisconnectAsync();
        }
        catch (Exception ex)
        {
            ShowError($"Bağlantı kesilirken hata oluştu: {ex.Message}");
        }
        finally
        {
            _busy = false;
            UpdateUiState();
        }
    }

    private void OnDisconnected(string reason)
    {
        AppendMessage(new ChatMessage(MessageType.System, null, reason));
        lstUsers.Items.Clear();
        Text = "YMH219 Chat - İstemci";
        UpdateUiState();
    }

    // ------------------------------------------------------------------
    // Mesaj gönderme
    // ------------------------------------------------------------------

    private async void btnSend_Click(object sender, EventArgs e)
    {
        string text = txtMessage.Text.Trim();
        if (text.Length == 0 || !_connection.IsConnected) return;

        string? recipient = lstUsers.SelectedItem as string;
        try
        {
            if (recipient is null)
                await _connection.SendChatAsync(text);
            else
                await _connection.SendPrivateAsync(recipient, text);

            txtMessage.Clear();
            txtMessage.Focus();
        }
        catch (Exception ex)
        {
            ShowError($"Mesaj gönderilemedi: {ex.Message}");
        }
    }

    private void txtMessage_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            btnSend.PerformClick();
        }
    }

    private void txtUserName_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && btnConnect.Enabled)
        {
            e.SuppressKeyPress = true;
            btnConnect.PerformClick();
        }
    }

    // ------------------------------------------------------------------
    // Kullanıcı listesi / özel mesaj hedefi
    // ------------------------------------------------------------------

    private void UpdateUserList(IReadOnlyList<string> users)
    {
        string? selected = lstUsers.SelectedItem as string;

        lstUsers.BeginUpdate();
        lstUsers.Items.Clear();
        foreach (string user in users)
        {
            if (!user.Equals(_connection.UserName, StringComparison.OrdinalIgnoreCase))
                lstUsers.Items.Add(user);
        }
        lstUsers.EndUpdate();

        if (selected is not null && lstUsers.Items.Contains(selected))
            lstUsers.SelectedItem = selected;

        grpUsers.Text = $"Çevrimiçi Kullanıcılar ({users.Count})";
        UpdateTargetLabel();
    }

    private void lstUsers_SelectedIndexChanged(object sender, EventArgs e) => UpdateTargetLabel();

    private void btnEveryone_Click(object sender, EventArgs e)
    {
        lstUsers.ClearSelected();
        txtMessage.Focus();
    }

    private void UpdateTargetLabel()
    {
        if (lstUsers.SelectedItem is string user)
        {
            lblTarget.Text = $"Alıcı: {user} (özel)";
            lblTarget.ForeColor = Color.DarkMagenta;
        }
        else
        {
            lblTarget.Text = "Alıcı: Herkes";
            lblTarget.ForeColor = SystemColors.ControlText;
        }
    }

    // ------------------------------------------------------------------
    // Mesaj geçmişi
    // ------------------------------------------------------------------

    private void AppendMessage(ChatMessage message)
    {
        string line = message.ToDisplayString();
        _history.Add(line);

        Color color = message.Type switch
        {
            MessageType.System => Color.Gray,
            MessageType.Error => Color.Firebrick,
            MessageType.Private => Color.DarkMagenta,
            _ when message.Sender == _connection.UserName => Color.RoyalBlue,
            _ => Color.Black
        };

        rtbMessages.SelectionStart = rtbMessages.TextLength;
        rtbMessages.SelectionLength = 0;
        rtbMessages.SelectionColor = color;
        rtbMessages.AppendText(line + Environment.NewLine);
        rtbMessages.SelectionColor = rtbMessages.ForeColor;
        rtbMessages.ScrollToCaret();
    }

    private void btnSaveHistory_Click(object sender, EventArgs e)
    {
        if (_history.Count == 0)
        {
            ShowWarning("Kaydedilecek mesaj bulunmuyor.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"sohbet_gecmisi_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            File.WriteAllLines(dialog.FileName, _history);
            MessageBox.Show(this, "Mesaj geçmişi kaydedildi.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError($"Dosya kaydedilemedi: {ex.Message}");
        }
    }

    // ------------------------------------------------------------------
    // Yardımcılar
    // ------------------------------------------------------------------

    private void UpdateUiState()
    {
        bool connected = _connection.IsConnected;

        txtHost.Enabled = !connected && !_busy;
        nudPort.Enabled = !connected && !_busy;
        txtUserName.Enabled = !connected && !_busy;
        btnConnect.Enabled = !connected && !_busy;
        btnDisconnect.Enabled = connected && !_busy;
        txtMessage.Enabled = connected;
        btnSend.Enabled = connected;
        btnEveryone.Enabled = connected;

        if (connected)
            SetStatus($"● Bağlı: {_connection.UserName} @ {txtHost.Text.Trim()}:{nudPort.Value}", Color.ForestGreen);
        else if (!_busy)
            SetStatus("● Bağlı değil", Color.Firebrick);
    }

    private void SetStatus(string text, Color color)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = color;
    }

    private void ShowError(string text) =>
        MessageBox.Show(this, text, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

    private void ShowWarning(string text) =>
        MessageBox.Show(this, text, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private async void ClientForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_connection.IsConnected)
        {
            try { await _connection.DisconnectAsync(); } catch { /* kapanırken yoksay */ }
        }
    }

    private void RunOnUi(Action action)
    {
        if (IsDisposed || Disposing) return;
        try
        {
            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }
        catch (InvalidOperationException)
        {
            // Form kapanırken handle yok edilmiş olabilir.
        }
    }
}
