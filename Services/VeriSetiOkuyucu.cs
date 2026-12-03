using ImageClassifier.Models;

namespace ImageClassifier.Services;

/// <summary>
/// Eğitim klasörünü okur. Beklenen yapı: her kategori için bir alt klasör, içinde o kategorinin görüntüleri.
///   veri/
///     papatya/  001.jpg 002.jpg ...
///     lale/     ...
/// Klasör adı etiket olur.
/// </summary>
public static class VeriSetiOkuyucu
{
    public static readonly string[] Uzantilar = [".jpg", ".jpeg", ".png", ".bmp"];

    public const int EnAzKategori = 2;
    public const int KategoriBasinaEnAzGoruntu = 5;

    public static bool GoruntuMu(string dosya) =>
        Uzantilar.Contains(Path.GetExtension(dosya).ToLowerInvariant());

    /// <summary>
    /// Klasördeki örnekleri okur. sinir verilirse her kategoriden en fazla o kadar görüntü alınır
    /// (eğitim süresini kısaltmak için). Her zaman aynı dosyalar seçilsin diye ada göre sıralanır.
    /// </summary>
    public static List<GoruntuVerisi> Oku(string klasor, int? sinir = null)
    {
        if (!Directory.Exists(klasor))
            throw new VeriSetiException($"Klasör bulunamadı: {klasor}");

        var ornekler = new List<GoruntuVerisi>();
        var kategoriler = Directory.GetDirectories(klasor).Order().ToList();

        foreach (var kategoriKlasoru in kategoriler)
        {
            var etiket = Path.GetFileName(kategoriKlasoru);
            var dosyalar = Directory.EnumerateFiles(kategoriKlasoru)
                .Where(GoruntuMu)
                .Order()
                .Take(sinir ?? int.MaxValue)
                .ToList();

            if (dosyalar.Count < KategoriBasinaEnAzGoruntu)
                continue; // görüntüsü olmayan ya da çok az olan klasörler kategori sayılmaz

            ornekler.AddRange(dosyalar.Select(d => new GoruntuVerisi { GoruntuYolu = d, Etiket = etiket }));
        }

        int kategoriSayisi = ornekler.Select(o => o.Etiket).Distinct().Count();
        if (kategoriSayisi < EnAzKategori)
            throw new VeriSetiException(
                $"En az {EnAzKategori} kategori klasörü gerekir ve her birinde en az {KategoriBasinaEnAzGoruntu} görüntü olmalı. " +
                $"Bulunan kategori: {kategoriSayisi}.");

        return ornekler;
    }

    /// <summary>Kategori adı → görüntü sayısı özeti.</summary>
    public static Dictionary<string, int> Ozet(IEnumerable<GoruntuVerisi> ornekler) =>
        ornekler.GroupBy(o => o.Etiket).ToDictionary(g => g.Key, g => g.Count());
}
