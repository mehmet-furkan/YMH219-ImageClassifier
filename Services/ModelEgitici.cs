using System.Diagnostics;
using ImageClassifier.Models;
using Microsoft.ML;
using Microsoft.ML.Vision;

namespace ImageClassifier.Services;

/// <summary>
/// ML.NET ile görüntü sınıflandırma modeli eğitir.
/// Sıfırdan eğitmek yerine "transfer learning" yapılır: ImageNet üzerinde önceden eğitilmiş MobileNetV2 ağının
/// son katmanı bizim kategorilerimize göre yeniden eğitilir. Bu sayede birkaç yüz görüntü ve sıradan bir CPU yeter.
/// </summary>
public class ModelEgitici
{
    // Sütun adları: pipeline adımları birbirine bu adlarla bağlanır.
    public const string EtiketAnahtari = "EtiketAnahtari";
    public const string GoruntuBaytlari = "GoruntuBaytlari";
    public const string TahminSutunu = "TahminEtiketi";

    public static string CalismaKlasoru => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "YMH219-ImageClassifier", "egitim-calisma");

    public int Tur { get; set; } = 30;              // epoch
    public double TestOrani { get; set; } = 0.2;     // verinin %20'si teste ayrılır
    public int Tohum { get; set; } = 1;              // aynı veriyle aynı sonucu almak için sabit

    /// <summary>
    /// Klasördeki görüntülerle modeli eğitir, test kümesinde ölçer ve modelYolu'na kaydeder.
    /// Uzun sürer; arayüzü dondurmamak için arka planda çağrılmalıdır.
    /// </summary>
    public EgitimSonucu Egit(IReadOnlyList<GoruntuVerisi> ornekler, string modelYolu,
        IProgress<string>? ilerleme = null, CancellationToken iptal = default)
    {
        var kategoriler = VeriSetiOkuyucu.Ozet(ornekler);
        if (kategoriler.Count < VeriSetiOkuyucu.EnAzKategori)
            throw new VeriSetiException("Eğitim için en az iki kategori gerekir.");

        var sure = Stopwatch.StartNew();
        var ml = new MLContext(seed: Tohum);

        IDataView tumu = ml.Data.ShuffleRows(ml.Data.LoadFromEnumerable(ornekler), seed: Tohum);
        var bolme = ml.Data.TrainTestSplit(tumu, testFraction: TestOrani, seed: Tohum);

        // 1) Hazırlık: etiketi sayısal anahtara çevir, görüntü dosyasını bayt dizisi olarak oku.
        var hazirlik = ml.Transforms.Conversion.MapValueToKey(EtiketAnahtari, nameof(GoruntuVerisi.Etiket))
            .Append(ml.Transforms.LoadRawImageBytes(GoruntuBaytlari, imageFolder: null,
                inputColumnName: nameof(GoruntuVerisi.GoruntuYolu)));

        // Eğitim sırasında her turdan sonra doğruluğu görmek için test kümesi de hazırlanır.
        var dogrulamaKumesi = hazirlik.Fit(bolme.TrainSet).Transform(bolme.TestSet);

        // 2) Sınıflandırıcı: MobileNetV2 tabanlı transfer learning.
        var secenekler = new ImageClassificationTrainer.Options
        {
            FeatureColumnName = GoruntuBaytlari,
            LabelColumnName = EtiketAnahtari,
            Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
            Epoch = Tur,
            BatchSize = 10,
            LearningRate = 0.01f,
            ValidationSet = dogrulamaKumesi,
            WorkspacePath = CalismaKlasoru,
            // Fit tek bir uzun çağrıdır ve CancellationToken almaz. Eğitici her görüntüden / turdan sonra bu
            // geri çağrıyı çalıştırdığı için iptal burada denetlenir; atılan hata Fit'i yarıda keser.
            MetricsCallback = m =>
            {
                iptal.ThrowIfCancellationRequested();
                ilerleme?.Report(MetrigiYaz(m));
            },
        };

        // 3) Tahmin edilen anahtarı tekrar kategori adına çevir.
        var pipeline = hazirlik
            .Append(ml.MulticlassClassification.Trainers.ImageClassification(secenekler))
            .Append(ml.Transforms.Conversion.MapKeyToValue(TahminSutunu, "PredictedLabel"));

        Directory.CreateDirectory(CalismaKlasoru);
        iptal.ThrowIfCancellationRequested();
        ilerleme?.Report($"Eğitim başlıyor: {kategoriler.Count} kategori, {ornekler.Count} görüntü. " +
                         "İlk çalıştırmada temel model (MobileNetV2) indirilir.");

        var model = pipeline.Fit(bolme.TrainSet);
        iptal.ThrowIfCancellationRequested();

        // 4) Test kümesinde ölç.
        var tahminler = model.Transform(bolme.TestSet);
        var metrik = ml.MulticlassClassification.Evaluate(tahminler, labelColumnName: EtiketAnahtari,
            predictedLabelColumnName: "PredictedLabel");

        var klasor = Path.GetDirectoryName(modelYolu);
        if (!string.IsNullOrEmpty(klasor)) Directory.CreateDirectory(klasor);
        ml.Model.Save(model, tumu.Schema, modelYolu);

        sure.Stop();
        int testSayisi = (int)(bolme.TestSet.GetRowCount() ?? ml.Data.CreateEnumerable<GoruntuVerisi>(bolme.TestSet, false).Count());
        return new EgitimSonucu(
            metrik.MicroAccuracy,
            metrik.MacroAccuracy,
            ornekler.Count - testSayisi,
            testSayisi,
            kategoriler,
            sure.Elapsed,
            metrik.ConfusionMatrix.GetFormattedConfusionTable(),
            modelYolu);
    }

    private static string MetrigiYaz(ImageClassificationTrainer.ImageClassificationMetrics m)
    {
        if (m.Bottleneck is { } b)
            return $"Özellik çıkarılıyor ({b.DatasetUsed}): {b.Index + 1}. görüntü";
        if (m.Train is { } t)
            return $"Tur {t.Epoch + 1}: doğruluk %{t.Accuracy * 100:0.0}, kayıp {t.CrossEntropy:0.000} ({t.DatasetUsed})";
        return m.ToString();
    }
}
