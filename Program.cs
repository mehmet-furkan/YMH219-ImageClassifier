namespace ImageClassifier;

internal static class Program
{
    /// <summary>Uygulamanın giriş noktası.</summary>
    /// <param name="args">İsteğe bağlı: açılışta sınıflandırılacak görüntü dosyası ("Birlikte aç" ya da komut satırı)
    /// ya da klasör (içindeki tüm görüntüler için toplu tahmin).</param>
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new AnaForm(args.FirstOrDefault()));
    }
}
