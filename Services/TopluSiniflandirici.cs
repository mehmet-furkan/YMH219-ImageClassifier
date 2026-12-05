using System.Globalization;
using ImageClassifier.Models;

namespace ImageClassifier.Services;

/// <summary>
/// Bir klasördeki (alt klasörler dahil) tüm görüntüleri sınıflandırır.
/// Bozuk dosyalar işi durdurmaz: atlanır ve satırında nedeni yazılır.
/// </summary>
public sealed class TopluSiniflandirici(Siniflandirici siniflandirici)
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    /// <summary>Klasördeki desteklenen uzantılı dosyaları ada göre sıralı döndürür.</summary>
    public static List<string> GoruntuleriBul(string klasor)
    {
        if (!Directory.Exists(klasor))
            throw new VeriSetiException($"Klasör bulunamadı: {klasor}");

        var secenekler = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true };
        var dosyalar = Directory.EnumerateFiles(klasor, "*", secenekler)
            .Where(VeriSetiOkuyucu.GoruntuMu)
            .Order(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (dosyalar.Count == 0)
            throw new VeriSetiException(
                $"Klasörde görüntü bulunamadı. Desteklenen uzantılar: {string.Join(", ", VeriSetiOkuyucu.Uzantilar)}");
        return dosyalar;
    }

    /// <summary>
    /// Dosyaları sırayla sınıflandırır; her sonuç ilerleme ile bildirilir.
    /// İptal istenirse o ana kadarki sonuçlarla döner (hata fırlatmaz).
    /// </summary>
    public List<TopluTahminSatiri> Calistir(string kokKlasor, IReadOnlyList<string> dosyalar,
        IProgress<TopluTahminSatiri>? ilerleme = null, CancellationToken iptal = default)
    {
        var kategoriler = siniflandirici.Kategoriler;
        var satirlar = new List<TopluTahminSatiri>(dosyalar.Count);

        foreach (var dosya in dosyalar)
        {
            if (iptal.IsCancellationRequested) break;

            var goreli = Path.GetRelativePath(kokKlasor, dosya);
            var gercek = GercekKategori(dosya, kategoriler);
            TopluTahminSatiri satir;
            try
            {
                satir = new(dosya, goreli, gercek, siniflandirici.Tahmin(dosya), null);
            }
            catch (GecersizGoruntuException ex)
            {
                satir = new(dosya, goreli, gercek, null, ex.Message);
            }

            satirlar.Add(satir);
            ilerleme?.Report(satir);
        }
        return satirlar;
    }

    /// <summary>
    /// Dosyanın bulunduğu klasörün adı modelin bir kategorisiyle eşleşiyorsa (büyük/küçük harf ayrımı olmadan)
    /// o kategori "gerçek" etiket kabul edilir; böylece eğitim klasörü düzenindeki bir test klasöründe doğruluk ölçülür.
    /// </summary>
    private static string? GercekKategori(string dosya, IReadOnlyList<string> kategoriler)
    {
        var klasorAdi = Path.GetFileName(Path.GetDirectoryName(dosya));
        if (string.IsNullOrEmpty(klasorAdi)) return null;
        return kategoriler.FirstOrDefault(k => string.Compare(k, klasorAdi, Turkce, CompareOptions.IgnoreCase) == 0);
    }
}
