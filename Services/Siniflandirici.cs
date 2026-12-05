using ImageClassifier.Models;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Services;

/// <summary>
/// Eğitilmiş modeli (model.zip) yükler ve görüntüler için tahmin üretir.
/// </summary>
public sealed class Siniflandirici : IDisposable
{
    /// <summary>Modelin çıktısı: tahmin edilen kategori adı ve her kategori için olasılık.</summary>
    private class ModelCiktisi
    {
        [ColumnName(ModelEgitici.TahminSutunu)]
        public string TahminEtiketi { get; set; } = "";

        public float[] Score { get; set; } = [];
    }

    private readonly MLContext _ml = new();
    private PredictionEngine<GoruntuVerisi, ModelCiktisi>? _motor;
    private readonly object _kilit = new(); // PredictionEngine iş parçacığı güvenli değil

    /// <summary>Uygulamada eğitilen model; yoksa programla birlikte gelen hazır model kullanılır.</summary>
    public static string KullaniciModelYolu => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "YMH219-ImageClassifier", "model.zip");

    public static string HazirModelYolu => Path.Combine(AppContext.BaseDirectory, "Model", "model.zip");

    public static string VarsayilanModelYolu =>
        File.Exists(KullaniciModelYolu) ? KullaniciModelYolu : HazirModelYolu;

    public bool Yuklendi => _motor is not null;
    public string? ModelYolu { get; private set; }
    public IReadOnlyList<string> Kategoriler { get; private set; } = [];

    /// <summary>Modeli dosyadan yükler. Dosya yoksa ya da bozuksa ModelBulunamadiException.</summary>
    public void Yukle(string modelYolu)
    {
        if (!File.Exists(modelYolu))
            throw new ModelBulunamadiException(modelYolu);

        try
        {
            var model = _ml.Model.Load(modelYolu, out _);
            var motor = _ml.Model.CreatePredictionEngine<GoruntuVerisi, ModelCiktisi>(model);
            var kategoriler = SkorSutunuAdlari(motor.OutputSchema);

            lock (_kilit)
            {
                _motor?.Dispose();
                _motor = motor;
            }
            Kategoriler = kategoriler;
            ModelYolu = modelYolu;
        }
        catch (Exception ex) when (ex is not SiniflandiriciException)
        {
            throw new ModelBulunamadiException(modelYolu, ex);
        }
    }

    /// <summary>Bir görüntünün kategorisini tahmin eder.</summary>
    public TahminSonucu Tahmin(string goruntuYolu)
    {
        if (_motor is null)
            throw new SiniflandiriciException("Model yüklenmedi. Önce modeli eğitin ya da yükleyin.");
        GoruntuyuDogrula(goruntuYolu);

        ModelCiktisi cikti;
        try
        {
            lock (_kilit)
            {
                // Toplu tahmin arka planda sürerken form kapanmış (motor kapatılmış) olabilir.
                if (_motor is null)
                    throw new SiniflandiriciException("Model kapatıldı.");
                cikti = _motor.Predict(new GoruntuVerisi { GoruntuYolu = goruntuYolu });
            }
        }
        catch (Exception ex) when (ex is not SiniflandiriciException)
        {
            // TensorFlow, uzantısı doğru ama içeriği bozuk dosyalarda burada hata verir.
            throw new GecersizGoruntuException(goruntuYolu, "Görüntü çözümlenemedi; dosya bozuk olabilir.", ex);
        }

        var skorlar = Kategoriler
            .Zip(cikti.Score, (k, s) => new KategoriSkoru(k, s))
            .OrderByDescending(s => s.Olasilik)
            .ToList();
        return new TahminSonucu(goruntuYolu, skorlar);
    }

    /// <summary>Dosya var mı, desteklenen bir uzantı mı, gerçekten görüntü mü?</summary>
    public static void GoruntuyuDogrula(string yol)
    {
        if (!File.Exists(yol))
            throw new GecersizGoruntuException(yol, "Dosya bulunamadı.");
        if (!VeriSetiOkuyucu.GoruntuMu(yol))
            throw new GecersizGoruntuException(yol,
                $"Desteklenmeyen dosya türü. Desteklenenler: {string.Join(", ", VeriSetiOkuyucu.Uzantilar)}");

        try
        {
            using var _ = Image.FromFile(yol); // uzantısı .jpg olan ama görüntü olmayan dosyaları yakalar
        }
        catch (Exception ex) when (ex is OutOfMemoryException or ArgumentException or System.Runtime.InteropServices.ExternalException)
        {
            throw new GecersizGoruntuException(yol, "Dosya bir görüntü değil ya da bozuk.", ex);
        }
    }

    /// <summary>Score sütunundaki her olasılığın hangi kategoriye ait olduğu modelin şemasında saklıdır.</summary>
    private static List<string> SkorSutunuAdlari(DataViewSchema sema)
    {
        VBuffer<ReadOnlyMemory<char>> adlar = default;
        sema["Score"].GetSlotNames(ref adlar);
        return adlar.DenseValues().Select(a => a.ToString()).ToList();
    }

    public void Dispose()
    {
        lock (_kilit)
        {
            _motor?.Dispose();
            _motor = null;
        }
    }
}
