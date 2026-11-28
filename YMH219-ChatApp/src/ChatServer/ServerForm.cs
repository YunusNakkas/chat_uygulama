using System.Net.Sockets;
using ChatCommon;

namespace ChatServer;

/// <summary>
/// Sunucu arayüzü. Sunucuyu başlatır/durdurur, bağlı istemcileri ve mesaj trafiğini listeler.
/// </summary>
public partial class ServerForm : Form
{
    private readonly ChatServerHost _server = new();

    public ServerForm()
    {
        InitializeComponent();

        // Sunucu olayları arka plan iş parçacıklarından gelir;
        // arayüz yalnızca UI iş parçacığında güncellenebileceği için RunOnUi kullanılır.
        _server.Log += text => RunOnUi(() => AddLog(text));
        _server.MessageRelayed += msg => RunOnUi(() => AddLog(msg.ToDisplayString()));
        _server.ClientsChanged += () => RunOnUi(RefreshClientList);
    }

    private void btnStart_Click(object sender, EventArgs e)
    {
        try
        {
            _server.Start((int)nudPort.Value);
            UpdateUiState();
        }
        catch (SocketException ex)
        {
            MessageBox.Show(this,
                $"Sunucu başlatılamadı. Port kullanımda olabilir.\n\nAyrıntı: {ex.Message}",
                "Sunucu Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Beklenmeyen hata: {ex.Message}",
                "Sunucu Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnStop_Click(object sender, EventArgs e)
    {
        _server.Stop();
        UpdateUiState();
    }

    private async void btnAnnounce_Click(object sender, EventArgs e)
    {
        string text = txtAnnouncement.Text.Trim();
        if (text.Length == 0 || !_server.IsRunning) return;

        try
        {
            await _server.SendAnnouncementAsync(text);
            txtAnnouncement.Clear();
        }
        catch (Exception ex)
        {
            AddLog($"Duyuru gönderilemedi: {ex.Message}");
        }
    }

    private void txtAnnouncement_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            btnAnnounce.PerformClick();
        }
    }

    private async void btnKick_Click(object sender, EventArgs e)
    {
        if (lvClients.SelectedItems.Count == 0) return;
        if (lvClients.SelectedItems[0].Tag is not Guid id) return;

        try
        {
            await _server.KickAsync(id);
        }
        catch (Exception ex)
        {
            AddLog($"Bağlantı kesilemedi: {ex.Message}");
        }
    }

    private void lvClients_SelectedIndexChanged(object sender, EventArgs e)
    {
        btnKick.Enabled = _server.IsRunning && lvClients.SelectedItems.Count > 0;
    }

    private void btnSaveLog_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"sunucu_gunlugu_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            File.WriteAllLines(dialog.FileName, lstLog.Items.Cast<object>().Select(i => i.ToString() ?? ""));
            AddLog($"Günlük kaydedildi: {dialog.FileName}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Dosya kaydedilemedi: {ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ServerForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        _server.Stop();
    }

    /// <summary>Bağlı istemci listesini sunucudaki güncel duruma göre yeniler.</summary>
    private void RefreshClientList()
    {
        Guid? selected = lvClients.SelectedItems.Count > 0 ? lvClients.SelectedItems[0].Tag as Guid? : null;

        lvClients.BeginUpdate();
        lvClients.Items.Clear();
        foreach (ClientConnection c in _server.Clients)
        {
            var item = new ListViewItem(c.UserName) { Tag = c.Id };
            item.SubItems.Add(c.RemoteEndPoint);
            item.SubItems.Add(c.ConnectedAt.ToString("HH:mm:ss"));
            item.SubItems.Add(c.MessageCount.ToString());
            if (!c.IsJoined) item.ForeColor = Color.Gray;
            if (c.Id == selected) item.Selected = true;
            lvClients.Items.Add(item);
        }
        lvClients.EndUpdate();

        int joined = _server.Clients.Count(c => c.IsJoined);
        lblClientCount.Text = $"Bağlı istemci sayısı: {joined}";
        btnKick.Enabled = _server.IsRunning && lvClients.SelectedItems.Count > 0;
    }

    private void UpdateUiState()
    {
        bool running = _server.IsRunning;
        btnStart.Enabled = !running;
        btnStop.Enabled = running;
        nudPort.Enabled = !running;
        btnAnnounce.Enabled = running;
        lblStatus.Text = running ? $"● Sunucu çalışıyor (port {_server.Port})" : "● Sunucu durdu";
        lblStatus.ForeColor = running ? Color.ForestGreen : Color.Firebrick;
        RefreshClientList();
    }

    private void AddLog(string text)
    {
        lstLog.Items.Add(text);
        lstLog.TopIndex = Math.Max(0, lstLog.Items.Count - 1);
    }

    /// <summary>Verilen işlemi UI iş parçacığında çalıştırır.</summary>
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
            // Form kapanırken handle yok edilmiş olabilir; güvenle yok sayılır.
        }
    }
}
