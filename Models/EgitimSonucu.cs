namespace ImageClassifier.Models;

/// <summary>Bir eğitim çalışmasının özeti: test kümesindeki doğruluk ve veri dağılımı.</summary>
public record EgitimSonucu(
    double Dogruluk,                          // test kümesinde doğru tahmin oranı (micro accuracy)
    double SinifOrtalamaDogruluk,             // her kategorinin doğruluğunun ortalaması (macro accuracy)
    int EgitimOrnekSayisi,
    int TestOrnekSayisi,
    IReadOnlyDictionary<string, int> Kategoriler,
    TimeSpan Sure,
    string KarisiklikMatrisi,
    string ModelYolu)
{
    public override string ToString() =>
        $"Doğruluk %{Dogruluk * 100:0.0} (sınıf ortalaması %{SinifOrtalamaDogruluk * 100:0.0}) — " +
        $"{Kategoriler.Count} kategori, {EgitimOrnekSayisi} eğitim / {TestOrnekSayisi} test görüntüsü, {(int)Sure.TotalMinutes} dk {Sure.Seconds} sn";
}
