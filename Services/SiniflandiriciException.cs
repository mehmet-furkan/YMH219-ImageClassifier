namespace ImageClassifier.Services;

/// <summary>Uygulamaya özgü hataların ortak üst sınıfı.</summary>
public class SiniflandiriciException : Exception
{
    public SiniflandiriciException(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
}

/// <summary>Eğitilmiş model dosyası (model.zip) yok ya da okunamıyor.</summary>
public class ModelBulunamadiException : SiniflandiriciException
{
    public string DosyaYolu { get; }

    public ModelBulunamadiException(string dosyaYolu, Exception? ic = null)
        : base("Eğitilmiş model dosyası bulunamadı ya da okunamadı.", ic)
    {
        DosyaYolu = dosyaYolu;
    }
}

/// <summary>Seçilen dosya yok ya da görüntü olarak açılamıyor.</summary>
public class GecersizGoruntuException : SiniflandiriciException
{
    public string DosyaYolu { get; }

    public GecersizGoruntuException(string dosyaYolu, string neden, Exception? ic = null)
        : base(neden, ic)
    {
        DosyaYolu = dosyaYolu;
    }
}

/// <summary>Sonuç dosyası (CSV) yazılamadı: dosya başka programda açık ya da konuma yazma izni yok.</summary>
public class SonucDosyasiException : SiniflandiriciException
{
    public string DosyaYolu { get; }

    public SonucDosyasiException(string dosyaYolu, string neden, Exception? ic = null)
        : base(neden, ic)
    {
        DosyaYolu = dosyaYolu;
    }
}

/// <summary>Eğitim klasörü beklenen yapıda değil (en az iki kategori klasörü, her birinde görüntü).</summary>
public class VeriSetiException : SiniflandiriciException
{
    public VeriSetiException(string mesaj) : base(mesaj) { }
}
