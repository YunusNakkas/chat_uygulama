namespace ChatClient;

static class Program
{
    /// <summary>
    ///  İstemci uygulamasının giriş noktası.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Yakalanmamış UI hatalarında uygulama kapanmak yerine kullanıcıya bilgi verir.
        Application.ThreadException += (_, e) =>
            MessageBox.Show(e.Exception.Message, "Beklenmeyen Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

        Application.Run(new ClientForm());
    }
}
