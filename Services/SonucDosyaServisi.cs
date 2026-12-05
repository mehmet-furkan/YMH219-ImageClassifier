using System.Globalization;
using System.Text;
using ImageClassifier.Models;

namespace ImageClassifier.Services;

/// <summary>
/// Toplu tahmin sonuçlarını CSV dosyasına yazar.
/// Türkçe Excel'in doğrudan açabilmesi için: ayırıcı ';', ondalık ayırıcı ',' ve UTF-8 BOM
/// (BOM olmazsa Excel dosyayı ANSI sanar, "Ayçiçeği" bozuk görünür).
/// </summary>
public static class SonucDosyaServisi
{
    public const char Ayirici = ';';
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    /// <summary>Sonuçları dosyaya yazar. Yazılamazsa SonucDosyasiException.</summary>
    public static void CsvKaydet(string yol, IReadOnlyCollection<TopluTahminSatiri> satirlar)
    {
        try
        {
            File.WriteAllText(yol, CsvMetni(satirlar), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }
        catch (IOException ex)
        {
            throw new SonucDosyasiException(yol, "Dosya yazılamadı. Başka bir programda (ör. Excel) açık olabilir.", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new SonucDosyasiException(yol, "Bu konuma yazma izni yok.", ex);
        }
    }

    /// <summary>
    /// CSV içeriği: her görüntü bir satır; sonda her kategorinin olasılığı (%) ayrı sütunda.
    /// Atlanan (bozuk) dosyalar da yazılır, "Durum" sütununda nedeniyle.
    /// </summary>
    public static string CsvMetni(IReadOnlyCollection<TopluTahminSatiri> satirlar)
    {
        // Kategori sütunları her satırda aynı sırada olsun diye alfabetik (Türkçe) sıralanır.
        var kategoriler = satirlar
            .SelectMany(s => s.Sonuc?.Skorlar ?? [])
            .Select(k => k.Kategori)
            .Distinct()
            .Order(StringComparer.Create(Turkce, ignoreCase: false))
            .ToList();

        var sb = new StringBuilder();
        Satir(sb, ["Dosya", "Yol", "Gerçek kategori", "Tahmin", "Güven (%)", "Kararsız", "Doğru mu", "Durum",
                   .. kategoriler.Select(k => k + " (%)")]);

        foreach (var s in satirlar)
        {
            var olasiliklar = kategoriler.Select(k =>
                s.Sonuc?.Skorlar.FirstOrDefault(x => x.Kategori == k) is { } skor ? Yuzde(skor.Olasilik) : "");

            Satir(sb, [
                Path.GetFileName(s.GoruntuYolu),
                s.GoreliYol,
                s.GercekKategori ?? "",
                s.Sonuc?.Etiket ?? "",
                s.Sonuc is { } sonuc ? Yuzde(sonuc.Guven) : "",
                s.Sonuc is null ? "" : s.Sonuc.Kararsiz ? "evet" : "hayır",
                s.Dogru switch { true => "evet", false => "hayır", null => "" },
                s.Atlandi ? "atlandı: " + s.Hata : "tamam",
                .. olasiliklar,
            ]);
        }
        return sb.ToString();
    }

    private static string Yuzde(float olasilik) => (olasilik * 100).ToString("0.0", Turkce);

    private static void Satir(StringBuilder sb, IEnumerable<string> alanlar)
    {
        sb.AppendJoin(Ayirici, alanlar.Select(Kacis));
        sb.Append("\r\n");
    }

    /// <summary>Ayırıcı, tırnak ya da satır sonu içeren alan tırnağa alınır; içindeki tırnak ikilenir (RFC 4180).</summary>
    private static string Kacis(string alan) =>
        alan.IndexOfAny([Ayirici, '"', '\r', '\n']) >= 0 ? "\"" + alan.Replace("\"", "\"\"") + "\"" : alan;
}
