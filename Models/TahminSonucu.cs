namespace ImageClassifier.Models;

/// <summary>Bir kategori ve modelin o kategoriye verdiği olasılık (0–1).</summary>
public record KategoriSkoru(string Kategori, float Olasilik)
{
    public override string ToString() => $"{Kategori}: %{Olasilik * 100:0.0}";
}

/// <summary>
/// Tek bir görüntünün tahmin sonucu: en olası kategori ve tüm kategorilerin olasılıkları (büyükten küçüğe).
/// </summary>
public record TahminSonucu(string GoruntuYolu, IReadOnlyList<KategoriSkoru> Skorlar)
{
    public string Etiket => Skorlar[0].Kategori;
    public float Guven => Skorlar[0].Olasilik;

    /// <summary>En yüksek iki olasılık birbirine çok yakınsa model kararsızdır.</summary>
    public bool Kararsiz => Skorlar.Count > 1 && Skorlar[0].Olasilik - Skorlar[1].Olasilik < 0.15f;

    public override string ToString() =>
        $"{Path.GetFileName(GoruntuYolu)} → {Etiket} (%{Guven * 100:0.0}){(Kararsiz ? " — kararsız" : "")}";
}
