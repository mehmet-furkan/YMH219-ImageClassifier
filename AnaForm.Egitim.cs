using ImageClassifier.Models;
using ImageClassifier.Services;

namespace ImageClassifier;

/// <summary>
/// "Eğitim" sekmesi: veri klasörü seçimi ve özeti, arka planda model eğitimi (ilerleme + iptal),
/// eğitilen modelin kaydedilip yüklenmesi ve hazır modele geri dönüş.
/// </summary>
public partial class AnaForm
{
    private List<GoruntuVerisi>? _egitimOrnekleri;   // seçili klasörün geçerli örnekleri; geçersizse null
    private CancellationTokenSource? _egitimIptal;    // eğitim sürerken dolu

    private bool EgitimSuruyor => _egitimIptal is not null;

    // ---------------------------------------------------------------- veri klasörü

    private void btnVeriKlasoruSec_Click(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog
        {
            Description = "Eğitim verisi: her kategori için bir alt klasör (klasör adı = kategori adı)",
            UseDescriptionForTitle = true,
        };
        if (Directory.Exists(txtVeriKlasoru.Text)) dlg.InitialDirectory = txtVeriKlasoru.Text;
        if (dlg.ShowDialog(this) == DialogResult.OK)
            txtVeriKlasoru.Text = dlg.SelectedPath; // TextChanged özeti yeniler
    }

    private void txtVeriKlasoru_TextChanged(object? sender, EventArgs e) => KlasoruOzetle();

    /// <summary>Klasörü okur, kategori → görüntü sayısı tablosunu doldurur. Klasör uygun değilse nedenini yazar.</summary>
    private void KlasoruOzetle()
    {
        _egitimOrnekleri = null;
        lstKlasorOzeti.BeginUpdate();
        lstKlasorOzeti.Items.Clear();
        try
        {
            var klasor = txtVeriKlasoru.Text.Trim().Trim('"');
            if (klasor.Length == 0)
            {
                lblKlasorDurumu.Text = "Henüz klasör seçilmedi.";
                return;
            }

            var ornekler = VeriSetiOkuyucu.Oku(klasor);
            var ozet = VeriSetiOkuyucu.Ozet(ornekler);
            foreach (var (kategori, sayi) in ozet)
                lstKlasorOzeti.Items.Add(new ListViewItem([kategori, sayi.ToString()]));

            _egitimOrnekleri = ornekler;
            lblKlasorDurumu.Text = $"{ozet.Count} kategori, toplam {ornekler.Count} görüntü. " +
                                   $"%{new ModelEgitici().TestOrani * 100:0}'si test için ayrılır.";
        }
        catch (VeriSetiException ex)
        {
            lblKlasorDurumu.Text = ex.Message;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            lblKlasorDurumu.Text = "Klasör okunamadı: " + ex.Message;
        }
        finally
        {
            lstKlasorOzeti.EndUpdate();
            EgitimDugmeleriniGuncelle();
        }
    }

    // ---------------------------------------------------------------- eğitim

    private async void btnEgit_Click(object? sender, EventArgs e)
    {
        if (_egitimOrnekleri is not { } ornekler || EgitimSuruyor || TopluSuruyor) return;

        _egitimIptal = new CancellationTokenSource();
        var iptal = _egitimIptal.Token;
        var egitici = new ModelEgitici { Tur = (int)nudTur.Value };
        var ilerleme = new Progress<string>(IlerlemeYaz); // UI iş parçacığında oluşturulduğu için satırlar forma güvenle yazılır

        // Önce geçici dosyaya kaydedilir: eğitim yarıda kalır ya da başarısız olursa mevcut model bozulmaz.
        var geciciYol = Siniflandirici.KullaniciModelYolu + ".yeni";

        lstIlerleme.Items.Clear();
        lblEgitimSonucu.Text = "";
        EgitimDugmeleriniGuncelle();
        lblDurum.Text = $"Model eğitiliyor ({egitici.Tur} tur)…";

        try
        {
            var sonuc = await Task.Run(() => egitici.Egit(ornekler, geciciYol, ilerleme, iptal));
            iptal.ThrowIfCancellationRequested(); // iptal, değerlendirme/kaydetme sırasında gelmiş olabilir

            File.Move(geciciYol, Siniflandirici.KullaniciModelYolu, overwrite: true);
            sonuc = sonuc with { ModelYolu = Siniflandirici.KullaniciModelYolu };

            IlerlemeYaz("Eğitim tamamlandı. " + sonuc);
            IlerlemeYaz("Karışıklık matrisi (test kümesi):");
            foreach (var satir in sonuc.KarisiklikMatrisi.Split('\n'))
                if (satir.Trim().Length > 0) IlerlemeYaz(satir.TrimEnd('\r'));
            IlerlemeYaz("Model kaydedildi: " + sonuc.ModelYolu);
            lblEgitimSonucu.Text = sonuc.ToString();

            if (await ModeliYukleAsync(Siniflandirici.KullaniciModelYolu))
                lblDurum.Text = $"Eğitim tamamlandı, yeni model yüklendi. Test doğruluğu %{sonuc.Dogruluk * 100:0.0}";
        }
        catch (Exception) when (iptal.IsCancellationRequested)
        {
            // İptal, ML.NET'in içinden bazen başka bir hataya sarılı gelir; istenmiş olması yeterli.
            IlerlemeYaz("Eğitim iptal edildi. Mevcut model değişmedi.");
            lblDurum.Text = "Eğitim iptal edildi.";
        }
        catch (SiniflandiriciException ex)
        {
            IlerlemeYaz("Hata: " + ex.Message);
            HataGoster("Eğitim başarısız", "Eğitim başarısız: " + ex.Message, ex.Message);
        }
        catch (Exception ex)
        {
            // ML.NET / TensorFlow hataları: bozuk bir eğitim görüntüsü, temel model indirilemedi, disk dolu…
            IlerlemeYaz("Hata: " + ex.Message);
            HataGoster("Eğitim başarısız", "Eğitim başarısız: " + ex.Message,
                $"Eğitim tamamlanamadı. Mevcut model değişmedi.\n\n{ex.GetType().Name}: {ex.Message}");
        }
        finally
        {
            try { if (File.Exists(geciciYol)) File.Delete(geciciYol); } catch (IOException) { }
            _egitimIptal.Dispose();
            _egitimIptal = null;
            EgitimDugmeleriniGuncelle();
        }
    }

    private void btnIptal_Click(object? sender, EventArgs e)
    {
        if (_egitimIptal is null) return;
        _egitimIptal.Cancel();
        IlerlemeYaz("İptal istendi; eğitim bir sonraki adımda duracak…");
        EgitimDugmeleriniGuncelle();
    }

    /// <summary>İlerleme satırını listeye ekler. "Özellik çıkarılıyor" satırları her görüntü için gelir; liste şişmesin diye son satırın üzerine yazılır.</summary>
    private void IlerlemeYaz(string satir)
    {
        const string OzellikOneki = "Özellik çıkarılıyor";
        int son = lstIlerleme.Items.Count - 1;
        if (satir.StartsWith(OzellikOneki) && son >= 0 && lstIlerleme.Items[son] is string onceki && onceki.StartsWith(OzellikOneki))
            lstIlerleme.Items[son] = satir;
        else
            lstIlerleme.Items.Add(satir);
        lstIlerleme.TopIndex = lstIlerleme.Items.Count - 1;
        if (EgitimSuruyor) lblDurum.Text = satir;
    }

    // ---------------------------------------------------------------- hazır model

    private async void btnHazirModeleDon_Click(object? sender, EventArgs e)
    {
        var cevap = MessageBox.Show(this,
            "Kendi eğittiğiniz model silinecek ve programla gelen hazır model yüklenecek.\n\nDevam edilsin mi?",
            "Hazır modele dön", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (cevap != DialogResult.Yes) return;

        // Önce hazır model yüklenir; yüklenemezse kullanıcının modeli silinmez.
        if (await ModeliYukleAsync(Siniflandirici.HazirModelYolu))
        {
            try
            {
                File.Delete(Siniflandirici.KullaniciModelYolu);
                lblDurum.Text = "Hazır modele dönüldü; kendi eğittiğiniz model silindi.";
                IlerlemeYaz(lblDurum.Text);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                HataGoster("Model silinemedi", "Kendi modeliniz silinemedi: " + ex.Message, ex.Message);
            }
        }
        EgitimDugmeleriniGuncelle();
    }

    // ---------------------------------------------------------------- ortak

    private void EgitimDugmeleriniGuncelle()
    {
        bool suruyor = EgitimSuruyor;
        btnEgit.Enabled = !suruyor && !TopluSuruyor && _egitimOrnekleri is not null;
        btnIptal.Enabled = suruyor && !_egitimIptal!.IsCancellationRequested;
        btnVeriKlasoruSec.Enabled = txtVeriKlasoru.Enabled = nudTur.Enabled = !suruyor;
        // Toplu tahmin sürerken model değiştirilmez: yarısı bir modelle, yarısı diğeriyle tahmin edilmesin.
        btnHazirModeleDon.Enabled = !suruyor && !TopluSuruyor && File.Exists(Siniflandirici.KullaniciModelYolu);
        TopluDugmeleriniGuncelle();
    }

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _topluIptal?.Cancel(); // toplu tahmin sorulmadan durdurulur; sonuçları kaybolsa da model değişmez
        if (!EgitimSuruyor) return;
        var cevap = MessageBox.Show(this, "Eğitim sürüyor. Kapatırsanız eğitim iptal edilir ve model kaydedilmez.\n\nÇıkılsın mı?",
            "Eğitim sürüyor", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (cevap == DialogResult.Yes) _egitimIptal?.Cancel();
        else e.Cancel = true;
    }
}
