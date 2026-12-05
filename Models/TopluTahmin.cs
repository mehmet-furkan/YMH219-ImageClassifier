using System.Globalization;

namespace ImageClassifier.Models;

/// <summary>
/// Toplu tahminde tek bir dosyanın sonucu. Dosya bozuksa Sonuc null olur ve Hata nedenini taşır.
/// GercekKategori, dosyanın bulunduğu klasörün adı modelin kategorilerinden biriyse doludur.
/// </summary>
public record TopluTahminSatiri(string GoruntuYolu, string GoreliYol, string? GercekKategori, TahminSonucu? Sonuc, string? Hata)
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    public bool Atlandi => Sonuc is null;

    /// <summary>Gerçek kategori biliniyorsa tahmin doğru mu; bilinmiyorsa (ya da dosya atlandıysa) null.</summary>
    public bool? Dogru { get; } = Sonuc is null || GercekKategori is null
        ? null
        : string.Compare(Sonuc.Etiket, GercekKategori, Turkce, CompareOptions.IgnoreCase) == 0;
}

/// <summary>Toplu tahminin özeti: kaç dosya işlendi, kaçı atlandı, klasör adlarına göre doğruluk.</summary>
public record TopluTahminOzeti(int Toplam, int TahminEdilen, int Atlanan, int Kararsiz, int Etiketli, int DogruSayisi)
{
    /// <summary>Etiketli (klasör adı kategoriyle eşleşen) görüntü yoksa doğruluk hesaplanamaz.</summary>
    public double? Dogruluk => Etiketli == 0 ? null : (double)DogruSayisi / Etiketli;

    public static TopluTahminOzeti Hesapla(IReadOnlyCollection<TopluTahminSatiri> satirlar) => new(
        Toplam: satirlar.Count,
        TahminEdilen: satirlar.Count(s => !s.Atlandi),
        Atlanan: satirlar.Count(s => s.Atlandi),
        Kararsiz: satirlar.Count(s => s.Sonuc?.Kararsiz == true),
        Etiketli: satirlar.Count(s => s.Dogru is not null),
        DogruSayisi: satirlar.Count(s => s.Dogru == true));

    public override string ToString()
    {
        var metin = $"{Toplam} görüntü: {TahminEdilen} tahmin edildi";
        if (Atlanan > 0) metin += $", {Atlanan} bozuk dosya atlandı";
        if (Kararsiz > 0) metin += $", {Kararsiz} kararsız";
        metin += ".";
        metin += Dogruluk is { } d
            ? $" Doğruluk (klasör adına göre): %{d * 100:0.0} ({DogruSayisi}/{Etiketli})"
            : " Klasör adları kategori adlarıyla eşleşmediği için doğruluk hesaplanmadı.";
        return metin;
    }
}
