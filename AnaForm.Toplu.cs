using System.Diagnostics;
using ImageClassifier.Models;
using ImageClassifier.Services;

namespace ImageClassifier;

/// <summary>
/// "Toplu tahmin" sekmesi: seçilen klasördeki tüm görüntüler arka planda sınıflandırılır,
/// sonuçlar geldikçe listeye eklenir. Bozuk dosyalar atlanır; klasör adları kategori adıysa doğruluk hesaplanır.
/// Sonuçlar CSV olarak kaydedilebilir (SonucDosyaServisi).
/// </summary>
public partial class AnaForm
{
    private CancellationTokenSource? _topluIptal;          // toplu tahmin sürerken dolu
    private int _topluCalismaNo;                           // eski çalışmanın geç gelen satırları yenisine karışmasın
    private readonly List<TopluTahminSatiri> _topluCanli = [];  // çalışma sürerken gelen satırlar (canlı özet için)
    private List<TopluTahminSatiri> _topluSonuclar = [];   // tamamlanan (ya da durdurulan) son çalışmanın sonuçları
    private string? _topluKlasor;

    private static readonly Color YanlisRengi = Color.FromArgb(255, 228, 225);

    private bool TopluSuruyor => _topluIptal is not null;

    private async void btnTopluSec_Click(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog
        {
            Description = "Sınıflandırılacak görüntülerin klasörü (alt klasörler de taranır)",
            UseDescriptionForTitle = true,
        };
        if (_topluKlasor is not null && Directory.Exists(_topluKlasor)) dlg.InitialDirectory = _topluKlasor;
        if (dlg.ShowDialog(this) == DialogResult.OK)
            await TopluTahminAsync(dlg.SelectedPath);
    }

    private void btnTopluDurdur_Click(object? sender, EventArgs e)
    {
        _topluIptal?.Cancel();
        btnTopluDurdur.Enabled = false;
        lblDurum.Text = "Toplu tahmin durduruluyor…";
    }

    /// <summary>Klasördeki görüntüleri arka planda sınıflandırır. Hatalar burada yakalanır (async void işleyicilerden çağrılır).</summary>
    private async Task TopluTahminAsync(string klasor)
    {
        if (TopluSuruyor || EgitimSuruyor) return;
        sekmeler.SelectedTab = tabToplu;

        if (!_siniflandirici.Yuklendi)
        {
            HataGoster("Model yüklü değil", "Toplu tahmin için önce bir model yüklenmeli.",
                "Model yüklü olmadığı için tahmin yapılamıyor.\n\n\"Eğitim\" sekmesinden bir model eğitin.");
            return;
        }

        List<string> dosyalar;
        try
        {
            dosyalar = TopluSiniflandirici.GoruntuleriBul(klasor);
        }
        catch (VeriSetiException ex)
        {
            HataGoster("Toplu tahmin", ex.Message, $"{ex.Message}\n\n{klasor}");
            return;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            HataGoster("Klasör okunamadı", "Klasör okunamadı: " + ex.Message, ex.Message);
            return;
        }

        int no = ++_topluCalismaNo;
        _topluKlasor = klasor;
        _topluIptal = new CancellationTokenSource();
        var iptal = _topluIptal.Token;
        _topluCanli.Clear();
        _topluSonuclar = [];
        lstToplu.Items.Clear();
        prgToplu.Maximum = dosyalar.Count;
        prgToplu.Value = 0;
        lblTopluOzet.Text = $"{dosyalar.Count} görüntü bulundu, sınıflandırılıyor…";
        lblDurum.Text = $"Toplu tahmin: {klasor}";
        EgitimDugmeleriniGuncelle(); // toplu tahmin sürerken eğitim ve model değişikliği kapalı

        // Progress, UI iş parçacığında oluşturulduğu için satırlar forma güvenle eklenir.
        var ilerleme = new Progress<TopluTahminSatiri>(s => TopluSatirEkle(no, s));
        var toplu = new TopluSiniflandirici(_siniflandirici);
        var kronometre = Stopwatch.StartNew();
        try
        {
            var sonuclar = await Task.Run(() => toplu.Calistir(klasor, dosyalar, ilerleme, iptal));
            kronometre.Stop();
            if (IsDisposed) return;

            _topluSonuclar = sonuclar;
            var ozet = TopluTahminOzeti.Hesapla(sonuclar);
            var durum = iptal.IsCancellationRequested ? $"Durduruldu ({sonuclar.Count}/{dosyalar.Count}). " : "";
            lblTopluOzet.Text = durum + ozet;
            lblDurum.Text = $"Toplu tahmin {(iptal.IsCancellationRequested ? "durduruldu" : "bitti")}: " +
                            $"{sonuclar.Count} görüntü, {kronometre.Elapsed.TotalSeconds:0.0} sn";
        }
        catch (Exception ex)
        {
            if (IsDisposed) return; // form kapanırken durduruldu; gösterilecek bir şey yok
            lblTopluOzet.Text = "Toplu tahmin yarıda kaldı: " + ex.Message;
            HataGoster("Toplu tahmin", "Toplu tahmin yarıda kaldı: " + ex.Message, ex.Message);
        }
        finally
        {
            _topluIptal.Dispose();
            _topluIptal = null;
            if (!IsDisposed) EgitimDugmeleriniGuncelle();
        }
    }

    /// <summary>Arka plandan gelen bir sonucu listeye ekler ve canlı özeti günceller.</summary>
    private void TopluSatirEkle(int no, TopluTahminSatiri satir)
    {
        if (no != _topluCalismaNo || IsDisposed) return;

        // Klasör adı "Gerçek" sütununda görünür; burada yalnızca dosya adı, tam yol ipucunda.
        var oge = new ListViewItem(Path.GetFileName(satir.GoruntuYolu)) { Tag = satir, ToolTipText = satir.GoruntuYolu };
        oge.SubItems.Add(satir.GercekKategori ?? "—");
        if (satir.Sonuc is { } s)
        {
            oge.SubItems.Add(s.Etiket);
            oge.SubItems.Add($"%{s.Guven * 100:0.0}");
            oge.SubItems.Add(s.Kararsiz ? "⚠ evet" : "");
            if (satir.Dogru == false) oge.BackColor = YanlisRengi;
        }
        else
        {
            oge.SubItems.Add("atlandı");
            oge.SubItems.Add("—");
            oge.SubItems.Add("");
            oge.ForeColor = SystemColors.GrayText;
            oge.ToolTipText = $"{satir.GoruntuYolu}\nAtlandı: {satir.Hata}";
        }
        lstToplu.Items.Add(oge);

        prgToplu.Value = Math.Min(prgToplu.Value + 1, prgToplu.Maximum);
        if (TopluSuruyor)
        {
            _topluCanli.Add(satir);
            lblTopluOzet.Text = $"{prgToplu.Value}/{prgToplu.Maximum} — " + TopluTahminOzeti.Hesapla(_topluCanli);
        }
    }

    private void btnCsvKaydet_Click(object? sender, EventArgs e)
    {
        if (TopluSuruyor || _topluSonuclar.Count == 0) return;

        var klasorAdi = _topluKlasor is null ? "" : "-" + Path.GetFileName(Path.TrimEndingDirectorySeparator(_topluKlasor));
        using var dlg = new SaveFileDialog
        {
            Title = "Toplu tahmin sonuçlarını kaydet",
            Filter = "CSV (Excel, ; ayırıcılı)|*.csv",
            DefaultExt = "csv",
            FileName = $"toplu-tahmin{klasorAdi}-{DateTime.Now:yyyyMMdd-HHmm}.csv",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            SonucDosyaServisi.CsvKaydet(dlg.FileName, _topluSonuclar);
            lblDurum.Text = $"{_topluSonuclar.Count} satır kaydedildi: {dlg.FileName}";
        }
        catch (SonucDosyasiException ex)
        {
            HataGoster("Kaydedilemedi", "CSV kaydedilemedi: " + ex.Message,
                $"{ex.Message}\n\n{ex.DosyaYolu}\n\nAyrıntı: {ex.InnerException?.Message}");
        }
    }

    /// <summary>Listede seçilen görüntü solda gösterilir ve "Tahmin" sekmesindeki tüm olasılıklar onunla dolar.</summary>
    private async void lstToplu_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstToplu.SelectedItems.Count == 1 && lstToplu.SelectedItems[0].Tag is TopluTahminSatiri { Atlandi: false } satir)
            await GoruntuAcAsync(satir.GoruntuYolu);
    }

    private void TopluDugmeleriniGuncelle()
    {
        btnTopluSec.Enabled = !TopluSuruyor && !EgitimSuruyor && _siniflandirici.Yuklendi;
        btnTopluDurdur.Enabled = TopluSuruyor && !_topluIptal!.IsCancellationRequested;
        btnCsvKaydet.Enabled = !TopluSuruyor && _topluSonuclar.Count > 0;
    }
}
