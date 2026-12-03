namespace ImageClassifier.Models;

/// <summary>
/// Eğitimde kullanılan tek bir örnek: görüntü dosyasının yolu ve etiketi (kategori adı).
/// Etiket, görüntünün bulunduğu klasörün adından gelir.
/// </summary>
public class GoruntuVerisi
{
    public string GoruntuYolu { get; set; } = "";
    public string Etiket { get; set; } = "";
}
