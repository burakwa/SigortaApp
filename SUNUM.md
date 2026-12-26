# SigortaApp — Görsel Arayüz Tasarımı Sunum Rehberi

> Bu doküman, projeyi hiç bilmeyen birinin **SigortaApp** uygulamasının görsel arayüz tasarımını rahatça sunabilmesi için hazırlanmıştır. Slayt sırasına benzer şekilde ilerler; her bölümde "ne anlatılmalı" sorusunun cevabı, projedeki gerçek örnekler ve "neden bu kontrol seçildi" açıklamaları vardır.
>
> **Önerilen sunum süresi:** 10–15 dakika (canlı demo dahil)
> **Hedef kitle:** Projeyi ilk kez gören öğretmen, jüri veya sınıf arkadaşları

---

## İçindekiler

1. [30 saniyede proje](#1-30-saniyede-proje)
2. [Arayüzün iskeleti](#2-arayüzün-iskeleti)
3. [Tasarım dili: sakin, tutarlı, ferah](#3-tasarım-dili-sakin-tutarlı-ferah)
4. [Kontroller: hangi kontrol nerede ve neden?](#4-kontroller-hangi-kontrol-nerede-ve-neden)
5. [Ekran ekran sunum turu (demo rehberi)](#5-ekran-ekran-sunum-turu-demo-rehberi)
6. [Sunumda sorulabilecek sorular ve kısa cevaplar](#6-sunumda-sorulabilecek-sorular-ve-kısa-cevaplar)
7. [Kontrol envanteri (sayılar)](#7-kontrol-envanteri-sayılar)
8. [Dosya haritası](#8-dosya-haritası)
9. [Önerilen 10–12 dakikalık sunum planı](#9-önerilen-1012-dakikalık-sunum-planı)
10. [Sözlük (hiç bilmeyenler için)](#10-sözlük-hiç-bilmeyenler-için)
11. [Kapanış cümlesi](#11-kapanış-cümlesi)

---

## 1. 30 saniyede proje

**Tek cümlelik tanım:** SigortaApp; sigorta acentelerinin müşteri, poliçe, hasar, provizyon, ödeme ve tanım işlerini tek bir Windows masaüstü uygulamasından yönettiği, sade ve okunaklı bir arayüze sahip bir sağlık sigortası yönetim uygulamasıdır.

### Neler yapılabiliyor?

- Kullanıcı girişi (Yönetici / Personel rolleri) ve parola değiştirme
- Müşteri ekleme, düzenleme, silme, arama ve müşteri geçmişi
- Poliçe oluşturma (teklif veya bağlı poliçe), taksitlendirme, zeyil, iptal
- Teminat bazlı hasar takibi
- Anlaşmalı kurumlardan provizyon (ön onay) talebi ve sonuçlandırma
- Sağlık beyanı: boy, kilo, VKİ ve risk puanı hesabı
- Yaklaşan yenileme, taksit ve provizyon hatırlatmaları
- Ürün, teminat, tarife, vergi, kısa dönem oranı ve kurum tanımları
- Prim, tahsilat, hasar özetleri ve CSV raporu
- Ayarlar ve demo verisi sıfırlama

### Teknoloji özeti

| Katman | Teknoloji | Görev |
|---|---|---|
| Dil / platform | C# / .NET 10 | Uygulama kodu |
| Arayüz | Windows Forms (WinForms) | Masaüstü pencereleri |
| Veritabanı | SQLite + Entity Framework Core 8 | Yerel veri saklama |
| Mimari | `Forms/` pencereler, `UI/` sayfalar + özel kontroller, `Services/` iş kuralları | Katmanlı yapı |
| Tema | `UI/Tema.cs` + GDI+ ile çizilen özel kontroller | Tek elden görsel dil |

### Çalıştırma bilgileri

```powershell
# Proje klasörünün içinde:
dotnet run
# veya kök klasörden:
dotnet run --project SigortaApp
```

- İlk açılışta veritabanı otomatik oluşur: `%LocalAppData%\SigortaApp\sigorta.db`
- İlk açılışta örnek (demo) veriler yüklenir.
- Varsayılan yönetici hesabı: `admin` / `admin123`
- Program giriş ekranıyla başlar; çıkış yapıldığında tekrar giriş ekranına döner.

> **Sunumda söyleyin:** "SigortaApp, bir sigorta acentesinin gün boyu açık tutacağı bir uygulama olarak tasarlandı. Bu yüzden arayüzü sakin, tutarlı ve yoğun veri girişinde göz yormayacak şekilde kurguladık."

---

## 2. Arayüzün iskeleti

### 2.1 Program akışı

```
Program.cs
  │
  ├─ Veritabanı migration + demo veriler + varsayılan yönetici
  │
  ├─ LoginFormu (ShowDialog)
  │     │
  │     ├─ giriş başarısız / pencere kapatıldı ──> uygulama kapanır
  │     │
  │     └─ giriş başarılı ──> AnaForm (Application.Run)
  │                               │
  │                               ├─ Sol menü (13 MenuButonu)
  │                               └─ Sağ içerik (UserControl sayfalar)
  │
  └─ AnaForm'dan "Çıkış" seçilirse ──> döngü tekrar LoginFormu'nu açar
```

Bu akış `SigortaApp/Program.cs:33-41` içinde açıkça görülür: `while (true)` döngüsü içinde önce giriş penceresi, sonra ana pencere çalıştırılır.

### 2.2 İki temel yapı: Form ve UserControl

Projede arayüz iki tür yapıdan oluşur:

| | **Form (pencere)** | **UserControl (sayfa)** |
|---|---|---|
| Nedir? | Bağımsız bir pencere | AnaForm'un içine yerleşen bir ekran parçası |
| Nasıl açılır? | `ShowDialog()` ile modal (kilitli) pencere | `pnlIcerik.Controls.Add()` ile gömülür |
| Örnekler | `LoginFormu`, `MusteriFormu`, `PoliceFormu`, `PoliceDetayPenceresi` | `AnaSayfa`, `MusteriListeSayfasi`, `PoliceListeSayfasi`, `RaporlarSayfasi` |
| Ne içindir? | Veri girişi, detay görüntüleme, onay | Menüden ulaşılan kalıcı ekranlar |

**Neden bu ayrım?** Sayfalar menüde sürekli değişir; pencereler ise belirli bir işi bitirip kapanır. Ana ekran bağlamını kaybetmemek için veri girişleri modal pencerelerle yapılır. Kullanıcı "Kaydet" veya "Vazgeç" dediğinde pencere kapanır ve liste sayfası tazelenir.

### 2.3 AnaForm'un yerleşimi

| Bölge | Ne var? | Teknik detay |
|---|---|---|
| Sol menü (sidebar) | Logo, grup başlıkları, 13 menü butonu, kullanıcı bilgisi, Parola / Çıkış butonları | Beyaz zemin, `Dock = Left`, genişlik 236 px (`AnaForm.Designer.cs:87-95`) |
| İçerik alanı | Seçili sayfanın tamamı | Açık gri zemin `#F8FAFC`, `Dock = Fill`, iç boşluk 28/22/28/18 px (`AnaForm.Designer.cs:336-342`) |
| Pencere | Varsayılan 1280 × 800, minimum 1180 × 650 | `AutoScaleMode = Dpi` ile ölçeklenir (`AnaForm.Designer.cs:344-353`) |

**Menü grupları:** GENEL, TANIMLAR, SİSTEM. Grup başlıkları da aslında birer `Label`'dır (`lblGenel`, `lblTanimlar`, `lblSistem`).

### 2.4 Menü → Sayfa eşleşmesi

| Menü öğesi | Açılan sayfa (`UI/`) | Görevi |
|---|---|---|
| Ana Sayfa | `AnaSayfa` | 4 özet kart + yenileme ve hasar tabloları |
| Müşteriler | `MusteriListeSayfasi` | Müşteri listesi, arama, ekleme, düzenleme, geçmiş, sağlık beyanı |
| Poliçeler | `PoliceListeSayfasi` | Poliçe listesi, detay, düzenleme, iptal |
| Hasarlar | `HasarListeSayfasi` | Hasar kayıtları ve durum takibi |
| Provizyonlar | `ProvizyonListeSayfasi` | Ön onay talepleri |
| Hatırlatmalar | `HatirlatmalarSayfasi` | Yenileme, taksit ve provizyon bildirimleri |
| Raporlar | `RaporlarSayfasi` | Özet kartlar, ürün performansı, CSV dışa aktarma |
| Ürünler | `UrunListeSayfasi` | Sigorta ürünleri |
| Teminatlar | `TeminatListeSayfasi` | Teminat kataloğu |
| Tarife & Vergiler | `TanimlarSayfasi` | Tarifeler, vergiler, kısa dönem oranları (3 sekme) |
| Kurumlar | `KurumListeSayfasi` | Anlaşmalı hastane, eczane vb. kurumlar |
| Kullanıcılar | `KullanicilarSayfasi` | Kullanıcı yönetimi — **sadece yöneticide görünür** |
| Ayarlar | `AyarlarSayfasi` | Hatırlatma günü, demo verisi sıfırlama, veri özeti |

### 2.5 Sayfa geçişi nasıl çalışır?

`SigortaApp/Forms/AnaForm.cs:25-37` içinde her menü butonu bir sayfa üreticisine bağlanır. `GitAsync` metodu (`AnaForm.cs:89-127`):

1. Tıklanan menü butonunu `Aktif = true` yapar, diğerlerini pasif yapar.
2. Daha önce açılmış sayfaları gizler.
3. Sayfa ilk kez açılıyorsa oluşturur ve `pnlIcerik` içine `Dock = Fill` olarak ekler.
4. Sayfa önceden oluşturulmuşsa ve `IYenilenebilirSayfa` arayüzünü uyguluyorsa `YenileAsync()` çağırır.

**Neden böyle?** Sayfalar ilk açılışta bir kez üretilir ve bellekte tutulur; sekmeler arası geçiş anında olur. Güncel veri ise her dönüşte `YenileAsync` ile tazelenir.

### 2.6 Rol bazlı menü

`AnaForm.cs:39-40`: Kullanıcı yönetici değilse `btnKullanicilar.Visible = false` yapılır. Yani personel kullanıcı yönetimi ekranını hiç görmez. Bu, güvenliği arayüz seviyesinde de yansıtan basit bir karardır.

### 2.7 AnaForm'da kullanılan özel kontroller

- `MenuButonu` x 13: ikon + metin + aktif durum
- `YuvarlakButon` x 2: "Parola" (ikincil stil) ve "Çıkış" (tehlike stili)
- `Label`: logo adı/sloganı (`lblLogoAd`, `lblLogoAlt`), grup başlıkları, kullanıcı adı ve rolü

---

## 3. Tasarım dili: sakin, tutarlı, ferah

### 3.1 Dört tasarım ilkesi

| İlke | Anlamı | Projeden kanıt |
|---|---|---|
| **Minimal** | Gereksiz süs yok. Her ekranda bir başlık, bir araç çubuğu, bir tablo kartı var. | Tüm liste sayfaları aynı düzene sahip: `lblBaslik` + `lblAlt` + arama/filtre + butonlar + `KartPanel` içinde `DataGridView` |
| **Tutarlı** | Aynı işi yapan her şey aynı görünür. | Tüm tablolar `Tema.GridUygula`, tüm formlar `Tema.FormUygula`, tüm butonlar `YuvarlakButon` kullanır |
| **Ferah** | Geniş satır yüksekliği, bol boşluk, yuvarlatılmış köşeler. | Tablo satırı 42 px, başlık 38 px, kart köşe yarıçapı 10 px, buton köşe yarıçapı 8 px, içerik boşluğu 28 px |
| **Anlamlı renk** | Renk süs değil, bilgi taşır. | Yeşil = başarılı/aktif/ödendi; turuncu = uyarı/bekliyor; kırmızı = tehlike/iptal/red; mavi = birincil işlem/vurgu |

### 3.2 Renk paleti

Tüm renkler `SigortaApp/UI/Tema.cs:12-40` içinde tek yerde tanımlıdır.

| Rol | Renk (HEX) | `Tema` alanı | Nerede kullanılır? |
|---|---|---|---|
| Birincil | `#2563EB` | `Birincil` | Kaydet, Giriş Yap, + Yeni butonları; aktif menü; odak çerçevesi |
| Birincil hover | `#1D4ED8` | `BirincilHover` | Buton üzerine gelince |
| Sayfa zemini | `#F8FAFC` | `Arkaplan` / `Yuzey` | İçerik alanı ve sayfa arka planı |
| Kart | `#FFFFFF` | `Kart` | Tablo kartları, formlar, özet kartları |
| Aktif menü / seçim | `#EFF6FF` | `SidebarAktif` / `Secim` | Seçili menü öğesi, seçili tablo satırı |
| Ana metin | `#0F172A` | `Metin` | Başlıklar, değerler, tablo metinleri |
| Soluk metin | `#64748B` | `MetinSoluk` | Açıklamalar, alan etiketleri, başlık satırları |
| Başarı | `#16A34A` | `Basari` | Aktif, Ödendi, Onaylandı, geçerli TC |
| Başarı zemini | `#F0FDF4` | `BasariYumusak` | Özet kartı ikon zemini |
| Uyarı | `#D97706` | `Uyari` | Beklemede, yaklaşan vade, orta risk |
| Uyarı zemini | `#FFFBEB` | `UyariYumusak` | Özet kartı ikon zemini |
| Tehlike | `#DC2626` | `Tehlike` | İptal, Reddedildi, Sil, hata mesajları |
| Tehlike zemini | `#FEF2F2` | `TehlikeYumusak` | Hata vurguları |
| Çizgi | `#E2E8F0` | `Cizgi` | Kart kenarlığı, ayraç çizgileri |
| Açık çizgi | `#F1F5F9` | `CizgiAcik` | Tablo yatay çizgileri, pasif alan zemini |

**Neden az renk?** Ekranın odak noktası veri olmalıdır. Renk yalnızca durum ve eylem anlamı taşıdığında kullanıcı ekrana baktığında neyin önemli olduğunu hemen anlar.

### 3.3 Tipografi ve ikonlar

- **Yazı tipi:** Segoe UI (başlıklarda Segoe UI Semibold). Windows'ta hazır gelir, ek kurulum gerektirmez.
- **Font boyutları (`Tema.cs:43-52`):**
  - `Baslik`: 17.5 pt Semibold — sayfa başlıkları (`lblBaslik`)
  - `AltBaslik`: 12 pt Semibold — kart başlıkları
  - `Deger`: 18.5 pt Semibold — özet kartı büyük değeri
  - `Normal`: 9.5 pt — genel metin
  - `Kucuk`: 8.5 pt — yardımcı metinler
  - `Ikon`, `IkonKucuk`, `IkonBuyuk`: Segoe MDL2 Assets fontu
- **İkonlar:** Görsel dosya (PNG, SVG) kullanılmaz; Windows'un **Segoe MDL2 Assets** ikon fontundan gelen karakterler kullanılır. Örnekler:
  - Arama ikonu: `\uE721` (`AramaKutusu.cs:46`)
  - Kullanıcı ikonu: `\uE77B` (`LoginFormu.Designer.cs:145`, menüde Kullanıcılar)
  - Kilit (parola) ikonu: `\uE72E` (`LoginFormu.Designer.cs:160`)
  - Menü ikonları: Ana Sayfa `\uE80F`, Müşteriler `\uE716`, Poliçeler `\uE8A5` vb.

**Neden ikon fontu?** Her çözünürlükte net görünür, dosya bağımlılığı yoktur, rengi tema üzerinden tek satırla değiştirilebilir.

### 3.4 Özel arayüz bileşenleri (mini kütüphane)

WinForms'un varsayılan görünümü eski göründüğü için projede GDI+ ile çizilen küçük bir bileşen kütüphanesi geliştirilmiştir:

| Bileşen | Taban sınıfı | Görevi | Nerede kullanılır? |
|---|---|---|---|
| `KartPanel` | `Panel` | Yuvarlak köşeli, ince çerçeveli beyaz kart | Tablo kartları, form bölümleri, ayar kartları |
| `YuvarlakButon` | `Button` | 3 stilli (birincil, ikincil, tehlike) yuvarlak buton | Tüm ekranlardaki işlem butonları |
| `AramaKutusu` | `KartPanel` | Büyüteç ikonlu, odak vurgulu arama alanı | 9 liste sayfası |
| `GirdiKutusu` | `KartPanel` | İkonlu, yuvarlak, odak vurgulu giriş kutusu | Giriş ekranı (kullanıcı adı, parola) |
| `MenuButonu` | `Button` | İkonlu, aktif durumu vurgulanan menü öğesi | AnaForm sol menüsü (13 adet) |
| `OzetKarti` | `KartPanel` | Başlık, büyük değer, alt not ve ikon içeren gösterge kartı | Ana Sayfa, Raporlar, Poliçe Detayı, Müşteri Geçmişi |
| `BosSayfa` | `UserControl` | Boş sayfa iskeleti (başlık + açıklama) | Şu an kullanılmıyor; gelecekteki sayfalar için hazır |

**Neden özel kontroller?**

- Varsayılan WinForms butonları gri ve düzdür; `YuvarlakButon` üç anlamlı stil sunar.
- Kontroller kendi `OnPaint` metotlarında kenarları, hover, basılı ve pasif durumlarını çizer.
- Tüm renkler `Tema` sınıfından geldiği için tutarlılık korunur; tema değişikliği tek dosyadan yapılır.
- Yine de hepsi standart kontrollerden türetilir (`Button`, `Panel`), böylece tıklama, odak ve erişilebilirlik davranışları korunur.

### 3.5 Tema.cs: tek karar noktası

| Metot / alan | Görevi |
|---|---|
| Renk ve font alanları | Tüm özel kontrollerin ortak dili (`Tema.cs:12-52`) |
| `YuvarlakYol` | Yuvarlatılmış dikdörtgen çizim yolu (`Tema.cs:99-118`) |
| `ZeminRengi` | Saydam ebeveynin arka planını bulur; taşma/karartma sorununu önler (`Tema.cs:89-97`) |
| `GridUygula` | Bir `DataGridView`'i uygulamanın tablo temasına uygular (`Tema.cs:121-155`) |
| `SagaHizala` | Sayısal/tutar sütunlarını sağa hizalar (`Tema.cs:158-167`) |
| `FormUygula` | Formdaki `TextBox`, `ComboBox`, `DateTimePicker`, `NumericUpDown` kontrollerini tutarlı görünüme getirir (`Tema.cs:170-203`) |
| `PoliceDurumRengi`, `HasarDurumRengi`, `ProvizyonDurumRengi`, `KurumDurumRengi` | Durum metnini anlamlı renge çevirir (`Tema.cs:54-83`) |

`FormUygula` özel giriş kontrollerini (`GirdiKutusu`, `AramaKutusu`) bilinçli olarak atlar; onlar kendi çizimlerini kendileri yapar.

---

## 4. Kontroller: hangi kontrol nerede ve neden?

> **Sunumda anlatmak için kısa çerçeve:** Her kontrol kullanıcıya bir "soru" sorar.
> Label "bu bir bilgidir, yazmana gerek yok" der; TextBox "serbest yaz"; ComboBox "listeden seç"; NumericUpDown "sadece sayı gir"; DateTimePicker "tarih seç"; CheckBox "evet/hayır işaretle"; DataGridView "kayıtları tablo halinde gör".

### 4.1 Label — "Sadece gösterir, giriş almaz"

**Label nedir?** Ekranda kullanıcıya yazı gösteren, üzerine yazı yazılamayan, tıklanınca bir şey yapmayan temel metin kontrolüdür. Tab sırasına girmez (odak almaz), bu yüzden formlarda kullanıcıyı yormaz.

**Nerede kullanıldı?**

| Kullanım yeri | Örnek | Dosya |
|---|---|---|
| Sayfa başlığı | `lblBaslik` = "Müşteriler", "Poliçeler", "Raporlar" | `MusteriListeSayfasi.Designer.cs` |
| Sayfa alt açıklaması | `lblAlt` = "Müşteri ve sigortalı kayıtlarını görüntüleyin..." | Tüm liste sayfaları, `AnaSayfa`, `AyarlarSayfasi` |
| Formdaki alan etiketi | `lblTcEtiket` = "T.C. Kimlik No", `lblAdEtiket` = "Ad" | `MusteriFormu.Designer.cs:118-126` |
| Canlı doğrulama geri bildirimi | `lblTc`: "3/11" → "Geçerli T.C. Kimlik No" (yeşil) / "Geçersiz..." (kırmızı) | `MusteriFormu.cs:56-80` |
| Hata mesajı | `lblHata` (kırmızı, formun altında) | `MusteriFormu.cs:109`, `LoginFormu.cs:56` |
| Sonuç sayacı | `lblSayi` = "12 müşteri listeleniyor" | `MusteriListeSayfasi.cs:68` |
| Bilgi / açıklama | `lblBilgi`, `lblSekmeAciklama`, `lblTeminatBilgi` | `PoliceDetayPenceresi.cs`, `TanimlarSayfasi.cs` |
| Hesaplanan değer | `lblVkiDeger`, `lblRiskDeger`, `lblVergi`, `lblToplam`, `lblIadeDeger` | `SaglikBeyaniFormu.cs:96-107`, `PoliceFormu.cs:162-164` |
| Marka ve kullanıcı bilgisi | `lblLogoAd`, `lblKullaniciAd`, `lblKullaniciRol` | `AnaForm.Designer.cs:107-128`, `283-303` |
| Menü grup başlığı | "GENEL", "TANIMLAR", "SİSTEM" | `AnaForm.Designer.cs:157-165` |
| İkon gösterimi | Arama kutusundaki büyüteç: `_lblIkon.Text = "\uE721"` | `AramaKutusu.cs:43-53` |

**Neden Label?**

- Veri girişi gerektirmeyen her metin için hafif ve doğru kontroldür.
- Odak almadığı için kullanıcının yazı yazma sırası bozulmaz.
- Renk ve metni kod içinden anlık değiştirilebilir: aynı `lblTc` etiketi sayaç, başarı veya hata mesajı olarak kullanılabilir.
- Tablolarda/özet kartlarında çizim `TextRenderer` ile yapılsa da başlık ve değerler için aynı mantık geçerlidir.

> Projede `new Label(` çağrısıyla oluşturulan **240'tan fazla Label** vardır. Bu, Label'ın en yaygın kullanılan arayüz kontrolü olduğunu gösterir.

### 4.2 TextBox — "Serbest metin girişi"

**TextBox nedir?** Kullanıcının klavyeden serbestçe yazı yazdığı dikdörtgen giriş alanıdır.

**Nerede kullanıldı?**

| Ekran / form | Alanlar | Dosya |
|---|---|---|
| Müşteri formu | `txtTc`, `txtAd`, `txtSoyad`, `txtTelefon`, `txtEmail`, `txtAdres` | `MusteriFormu.Designer.cs:128-255` |
| Aile bireyi formu | `txtTc`, `txtAd`, `txtSoyad` | `AileBireyiFormu` |
| Poliçe formu | `txtPoliceNo` (poliçe numarası, 30 karakter) | `PoliceFormu.Designer.cs` |
| Hasar / provizyon formları | `txtAciklama` (olay/hasar açıklaması) | `HasarFormu`, `ProvizyonFormu` |
| Kullanıcı formu | `txtKullaniciAdi`, `txtAdSoyad`, `txtParola`, `txtParolaTekrar` | `KullaniciFormu` |
| Parola değiştirme | `txtMevcut`, `txtYeni`, `txtYeniTekrar` | `ParolaDegistirFormu` |
| Tanım formları | Ürün kodu/adı, teminat kodu/adı/açıklaması, kurum adı/şehri/telefonu/notları, vergi adı, teminat istisnaları | `UrunFormu`, `TeminatFormu`, `KurumFormu`, `VergiFormu`, `UrunTeminatiFormu` |
| İptal / zeyil formları | `txtNeden` / `txtAciklama` | `IptalFormu`, `ZeyilFormu` |
| Sağlık beyanı | `txtAciklama` (500 karakter, çok satırlı) | `SaglikBeyaniFormu` |
| Giriş ekranı | Kullanıcı adı ve parola alanları `GirdiKutusu` içindedir; onun da içinde bir `TextBox` vardır | `LoginFormu.Designer.cs:145-167` |

**Hangi TextBox özellikleri kullanıldı?**

| Özellik | Örnek | Amaç |
|---|---|---|
| `MaxLength` | TC 11, ad/soyad 80, telefon 15, e-posta 120, adres 300 | Baştan sınır koyarak hatalı uzunluğu engellemek |
| `PlaceholderText` | `txtTelefon`: "5XX XXX XX XX" | Alanın nasıl doldurulacağını göstermek |
| `Multiline` + `ScrollBars.Vertical` | `txtAdres`, `txtAciklama` | Uzun metni satırlara bölerek göstermek |
| `KeyPress` filtresi | TC alanında sadece rakam ve kontrol tuşlarına izin | Yanlış karakter girişini daha yazarken engellemek |
| `TextChanged` | TC uzunluğu/doğruluğu anında `lblTc`'ye yazılır | Kullanıcıyı kaydetmeden önce bilgilendirmek |
| `UseSystemPasswordChar` | `GirdiKutusu.ParolaMi = true` | Parolayı yıldız/nokta olarak gizlemek |
| `Trim()` ve boş alan kontrolü | `MusteriFormu.cs:87-97` | Baştaki/sondaki boşlukları temizlemek, isteğe bağlı alanları `null` yapmak |

**Neden TextBox?**

- Serbest metin (ad, adres, açıklama, e-posta) için doğru kontroldür.
- TC 11 haneli olsa bile rakam + uzunluk + doğrulama kurallarıyla birlikte esnek bir giriş sağlar.
- Çok satırlı adres ve açıklama için `Multiline` destekler.

**Neden giriş ekranında düz TextBox değil de GirdiKutusu?**

Çünkü giriş ekranı uygulamanın ilk izlenimidir: ikon, yuvarlak köşe, placeholder ve parola gizleme özelliklerini tek pakette sunar. İçindeki `TextBox` sayesinde tüm metin davranışları aynen korunur.

> Projede formlarda doğrudan **37 TextBox** vardır; ayrıca `AramaKutusu` ve `GirdiKutusu` içinde birer TextBox bulunur.

### 4.3 ComboBox — "Hazır listeden tek seçim"

**ComboBox nedir?** Açılan listeden tek bir seçenek seçilmesini sağlayan açılır menüdür. Projede iki biçimde kullanılır:

1. **`DropDownList`:** Kullanıcı listeye yazı yazamaz, yalnızca listeden seçer. Filtreler, rol, tür, durum gibi sabit seçimlerde kullanılır.
2. **`DropDown` + `AutoComplete`:** Kullanıcı yazarak uzun liste içinde arayabilir. Müşteri, ürün, poliçe gibi kayıt seçimlerinde kullanılır (`PoliceFormu`: `cmbMusteri`, `cmbUrun`).

**Nerede kullanıldı?**

| Kullanım amacı | Örnek | Seçenekler |
|---|---|---|
| Liste filtresi | `PoliceListeSayfasi.cmbDurum` | Tümü, Aktif, Teklif, Süresi Dolmuş, İptal, Yenilendi |
| Liste filtresi | `HasarListeSayfasi.cmbDurum` | Tümü, Beklemede, Onaylandı, Reddedildi, Ödendi |
| Liste filtresi | `ProvizyonListeSayfasi.cmbDurum` | Tümü, Beklemede, Onaylandı, Reddedildi |
| Liste filtresi | `KurumListeSayfasi.cmbTur` | Tümü, Hastane, Tıp Merkezi, Poliklinik, Laboratuvar, Görüntüleme Merkezi, Eczane, Diğer |
| Liste filtresi | `HatirlatmalarSayfasi.cmbTur` | Tümü, Poliçe Yenileme, Taksit, Provizyon |
| Kayıt seçimi (yazarak arama) | `PoliceFormu.cmbMusteri`, `cmbUrun` | Müşteriler / Ürünler (`Gorunum` ve `Id` alanlarına bağlı) |
| Kayıt seçimi | `HasarFormu.cmbPolice`, `cmbTeminat`; `ProvizyonFormu.cmbPolice`, `cmbTeminat`, `cmbKurum` | Poliçe, teminat, kurum kayıtları |
| Kayıt seçimi | `TarifeFormu.cmbUrun`, `VergiFormu.cmbUrun`, `UrunTeminatiFormu.cmbTeminat` | Ürün / teminat kayıtları |
| Sabit seçenek | `PoliceFormu.cmbTarifeGrubu`, `TarifeFormu.cmbGrup` | Bireysel, Aile, Kurumsal |
| Sabit seçenek | `AileBireyiFormu.cmbYakinlik` | Eş, Çocuk, Anne, Baba, Diğer |
| Sabit seçenek | `KurumFormu.cmbTur` | Hastane, Tıp Merkezi, Poliklinik, Laboratuvar, Görüntüleme Merkezi, Eczane, Diğer |
| Sabit seçenek | `IptalFormu.cmbYontem` | Gün Esaslı, Kısa Dönem Tarifesi |
| Sabit seçenek | `ZeyilFormu.cmbTur` | Teminat Ekleme, Teminat Çıkarma, Sigortalı Ekleme, Sigortalı Çıkarma |
| Sabit seçenek | `KullaniciFormu.cmbRol` | Personel, Yönetici |
| Durum seçimi | `HasarFormu.cmbDurum`, `ProvizyonFormu.cmbDurum` | Beklemede, Onaylandı, Reddedildi (hasarda ayrıca Ödendi) |

**Veri bağlama nasıl yapılıyor?**

`PoliceFormu` örneğinde:

```csharp
cmbMusteri.DataSource = musteriler;   // Müşteri listesi
cmbMusteri.DisplayMember = "Gorunum"; // Ekranda "Ad Soyad · TC" görünür
cmbMusteri.ValueMember = "Id";        // Arka planda müşteri Id'si tutulur
```

`Musteri.Gorunum` özelliği `"Ad Soyad · TcKimlikNo"` biçiminde bir görüntü metni üretir. Ürünlerde ise `Secenek` sınıfı (`Id`, `Gorunum = "Kod · Ad"`) kullanılır.

**Neden ComboBox?**

- Kullanıcının var olmayan bir müşteri/ürün/tür yazmasını engeller.
- İlişkili kayıtları Id ile tutar; yazım hatası veya veri tutarsızlığı oluşmaz.
- Filtrelerde tek tıkla listeyi daraltmayı sağlar (`SelectedIndexChanged` → `YukleAsync()`).
- `DropDownList` modu geçersiz değerleri tamamen engeller; `DropDown` + AutoComplete ise uzun listelerde hız kazandırır.

> Projede **26 ComboBox** vardır. RadioButton hiç yoktur; tek seçim gereken her yerde ComboBox kullanılmıştır.

### 4.4 NumericUpDown — "Sadece sayı, sınırlar içinde"

**NumericUpDown nedir?** Yanında yukarı/aşağı okları olan, yalnızca sayısal değer kabul eden kontrol. Minimum/maximum sınırı ve ondalık basamak sayısı önceden ayarlanır.

**Nerede kullanıldı?**

| Form | Alan | Kural / davranış |
|---|---|---|
| `SaglikBeyaniFormu` | `numBoy`, `numKilo` | Boy 100–250 cm; kilo 30–300 kg (1 ondalık). Değiştikçe VKİ ve risk seviyesi anında güncellenir (`SaglikBeyaniFormu.cs:34-42, 96-107`) |
| `PoliceFormu` | `numPrim` | Net prim: 2 ondalık, binlik ayraç, en fazla 100.000.000. Değiştikçe vergi yeniden hesaplanır |
| `PoliceFormu` | `numTaksit` | 1–12 arası taksit sayısı; yalnızca yeni poliçede görünür |
| `HasarFormu` | `numTutar` | Hasar tutarı: 2 ondalık, binlik ayraç |
| `ProvizyonFormu` | `numTahmini`, `numOnaylanan` | Tahmini ve onaylanan tutar; "Onaylanan Tutar" yalnızca durum Onaylandı iken etkinleşir |
| `KurumFormu` | `numIndirim` | Anlaşma indirimi (%) |
| `UrunTeminatiFormu` | `numLimit`, `numKatilim`, `numBekleme` | Limit, katılım payı (%), bekleme süresi (gün). "Limitsiz" işaretlenince limit alanı pasifleşir |
| `TarifeFormu` | `numYasMin`, `numYasMax`, `numYillikPrim` | Yaş aralığı 0–120; yıllık net prim |
| `VergiFormu` | `numOran` | Vergi oranı (%) |
| `KisaDonemFormu` | `numGun`, `numOran` | Maksimum gün ve kazanılan prim oranı (%) |
| `ZeyilFormu` | `numPrimFarki` | Prim farkı; negatif (teminat çıkarma) veya pozitif olabilir |
| `AyarlarSayfasi` | `numHatirlatma` | Hatırlatma günü 1–365; varsayılan 30. Yanındaki örnek metin anında güncellenir |

**Neden NumericUpDown?**

- Aralık dışı değer girilemez (örneğin kilo 30'un altına, hatırlatma 365'in üstüne çıkamaz).
- Harf veya geçersiz metin yazılamaz; "abc" girip hata yakalama derdi yoktur.
- Ondalık basamak, binlik ayraç ve ok tuşlarıyla artırma/azaltma hazır gelir.
- Para, oran, yaş, gün gibi sayısal iş kuralları kontrolün kendi sınırlarıyla arayüze yansıtılır.

### 4.5 DateTimePicker — "Tarihi takvimden seç"

**DateTimePicker nedir?** Açılır takvimden tarih seçilen kontroldür. Geçersiz tarih yazma ihtimalini ortadan kaldırır.

**Nerede kullanıldı?**

| Form | Alan | Kural / davranış |
|---|---|---|
| `MusteriFormu`, `AileBireyiFormu` | `dtDogum` | `MaxDate = DateTime.Today`; gelecekte doğum tarihi seçilemez. Varsayılan 01.01.1990, kısa format |
| `PoliceFormu` | `dtBaslangic`, `dtBitis` | Başlangıç değişince bitiş otomatik +1 yıl olur; vergi hesabı başlangıç tarihine göre yapılır |
| `HasarFormu` | `dtHasar` | `MaxDate = DateTime.Today`; ileri tarihli hasar girilemez |
| `ProvizyonFormu` | `dtTalep`, `dtGecerlilik` | Talep tarihi bugünden ileri olamaz; geçerlilik varsayılan olarak +15 gün |
| `IptalFormu` | `dtIptal` | `MinDate`/`MaxDate` poliçe dönemiyle sınırlıdır; seçilen tarihe göre iade tutarı anında hesaplanır (`IptalFormu.cs:61-67`) |
| `ZeyilFormu` | `dtYururluk` | Yürürlük tarihi poliçe dönemi içinde kalmak zorundadır |
| `KurumFormu` | `dtBaslangic`, `dtBitis` | `dtBitis.ShowCheckBox = true`; kutucuk işaretli değilse sözleşme süresiz sayılır (`KurumFormu.Designer.cs:271`, `KurumFormu.cs:40-48`) |
| `TarifeFormu` | `dtBaslangic`, `dtBitis` | "Süresiz" işaretlenince bitiş tarihi alanı pasifleşir |
| `VergiFormu` | `dtBaslangic` | Verginin geçerlilik başlangıç tarihi |

**Neden DateTimePicker?**

- Tarih formatı her kullanıcıda aynıdır; "23/12/2026", "23.12.2026" gibi karmaşa oluşmaz.
- `MinDate`/`MaxDate` ile iş kuralları arayüzde uygulanır (gelecekte doğum günü yok, poliçe dönemi dışına iptal yok).
- Takvimden seçim, elle yazmaya göre daha hızlı ve hatasızdır.
- Bazı tarihler "süresiz/isteğe bağlı" olabildiği için `ShowCheckBox` özelliği kullanılır.

### 4.6 CheckBox — "Evet/hayır işaretle"

**CheckBox nedir?** İşaretlenip işaretlenmeyen küçük bir kutudur; bağımsız evet/hayır soruları için kullanılır.

**Nerede kullanıldı?**

| Form | CheckBox | Etkisi |
|---|---|---|
| `SaglikBeyaniFormu` | `chkSigara`, `chkKronik`, `chkIlac`, `chkAmeliyat`, `chkAlerji`, `chkAile` | 6 bağımsız sağlık sorusu. Her değişimde risk puanı ve seviyesi yeniden hesaplanır, `lblRiskDeger` rengi güncellenir |
| `PoliceFormu` | `chkTeklif` = "Teklif olarak kaydet" | Sadece yeni kayıtta görünür. İşaretliyse teklif, değilse bağlı poliçe serisi kullanılır; poliçe numarası buna göre üretilir |
| `UrunTeminatiFormu` | `chkLimitsiz` | İşaretliyken limit alanı pasifleşir ve limit `null` kaydedilir |
| `TarifeFormu` | `chkSuresiz` | İşaretliyken bitiş tarihi alanı pasifleşir |
| `KurumFormu` | `chkAktif` | Kurumun yeni provizyonlarda seçilebilir olmasını belirler |
| `KullaniciFormu` | `chkAktif` | Kullanıcının panele giriş yapabilmesini belirler; yeni kullanıcıda varsayılan işaretlidir |
| `VergiFormu` | `chkAktif` | Vergi tanımının aktif/pasif durumu |

**Neden CheckBox, neden RadioButton değil?**

- Sağlık soruları birbirinden bağımsızdır: "sigara kullanıyor" ve "kronik hastalık var" aynı anda doğru olabilir. RadioButton aynı grup içinde yalnızca tek seçime izin verir; burada yanlış olurdu.
- `chkLimitsiz` ve `chkSuresiz` gibi seçenekler diğer alanları etkileyen bağımsız aç/kapa anahtarlarıdır.
- Projede hiç RadioButton yoktur; tüm ikili durumlar CheckBox ile temsil edilir.

### 4.7 DataGridView (GridView) — "Kayıtların tablosu"

**DataGridView nedir?** Satır ve sütunlardan oluşan, veri listesini tablo halinde gösteren WinForms kontrolüdür. Sunumda "grid" veya "tablo" diyebilirsiniz. Projede **17 dosyada toplam 19 DataGridView** vardır.

**Nerede kullanıldı?**

| Ekran | Grid adı | İçerik |
|---|---|---|
| Ana Sayfa | `gridYenilemeler` | Yaklaşan/gecikmiş yenilemeler: kalan gün, poliçe no, müşteri, telefon, bitiş, prim |
| Ana Sayfa | `gridHasarlar` | Son hasarlar |
| Müşteri listesi | `gridMusteriler` | T.C. no, ad soyad, telefon, doğum tarihi, kayıt tarihi |
| Poliçe listesi | `gridPoliceler` | Poliçe no, müşteri, ürün, başlangıç, bitiş, prim, durum |
| Hasar listesi | `gridHasarlar` | Hasar tarihi, poliçe no, müşteri, teminat, açıklama, tutar, durum |
| Provizyon listesi | `gridProvizyonlar` | Provizyon no, poliçe no, müşteri, teminat, kurum, talep, tahmini, onaylanan, durum |
| Hatırlatmalar | `gridHatirlatmalar` | Tür, başlık, müşteri, tarih, kalan, açıklama |
| Ürünler | `gridUrunler` | Kod, ürün adı, tür, teminat sayısı, durum |
| Teminatlar | `gridTeminatlar` | Kod, teminat, açıklama |
| Kurumlar | `gridKurumlar` | Kurum, tür, şehir, telefon, indirim, sözleşme bitişi, durum |
| Kullanıcılar | `gridKullanicilar` | Kullanıcı adı, ad soyad, rol, durum, son giriş, oluşturma |
| Tanımlar | `gridTanimlar` | Sekmeye göre değişen kolonlar: tarifeler, vergiler veya kısa dönem oranları |
| Raporlar | `gridUrun` | Ürün bazında poliçe, prim, tahsilat, hasar, hasar/prim oranı |
| Ayarlar | `gridSayilar` | Veri türü ve kayıt adedi |
| Poliçe Detayı | `gridIcerik` | Sekmeye göre teminatlar / aile / zeyiller / hasarlar / ödemeler |
| Müşteri Geçmişi | `gridPolice`, `gridHasar` | Müşterinin poliçeleri ve hasarları |
| Aile Bireyleri | `gridAile` | Poliçeye bağlı kişiler |
| Ürün Teminatları | `gridTeminatlar` | Ürüne bağlı teminat koşulları |

**Neden DataGridView? ListBox veya elle çizilen bir tablo değil?**

- Çok sütunlu veri gösterir: müşteri, poliçe, hasar gibi kayıtlar 5–9 alandan oluşur.
- `DataSource` ile bir listeye bağlanır; veri yenilenince tablo kendini günceller.
- Sütun başlıkları, hizalama, tarih/para formatı (`dd.MM.yyyy`, `N2`), hücre renklendirme (`CellFormatting`) ve satır seçimi hazır gelir.
- `CellDoubleClick` ile satıra çift tıklayınca düzenleme/detay açılır.
- `SelectionChanged` ile seçili satıra göre butonlar etkinleştirilir/pasifleştirilir.

**Tablo görünümü nasıl standart hale getirildi?**

Tüm gridler `Tema.GridUygula` metodundan geçirilir (`SigortaApp/UI/Tema.cs:121-155`):

| Ayar | Değer | Neden? |
|---|---|---|
| `ReadOnly` | `true` | Tablo yalnızca görüntüleme içindir; düzenleme formlarda yapılır |
| `AllowUserToAddRows` / `AllowUserToDeleteRows` | `false` | Kullanıcı boş satır ekleyemez/silemez |
| `SelectionMode` | `FullRowSelect` | Satırın tamamı seçilir; hangi kaydın seçili olduğu netleşir |
| `MultiSelect` | `false` | Aynı anda tek kayıt seçilir; işlemler tek kayda göre çalışır |
| `RowHeadersVisible` | `false` | Gereksiz satır başlığı sütunu gizlenir |
| `RowTemplate.Height` | `42` | Ferah, okunaklı satır yüksekliği |
| `ColumnHeadersHeight` | `38` | Başlık satırına nefes alanı |
| `ColumnHeadersDefaultCellStyle` | Soluk renk, küçük kalın font, beyaz zemin | Başlıklar veriden ayrışır ama dikkat çalmaz |
| `DefaultCellStyle.Padding` | Yatayda 12 px | Metin kenara yapışmaz |
| `CellBorderStyle` | `SingleHorizontal` | Yalnızca ince yatay çizgi; dikey ızgara kalabalığı yok |
| `GridColor` | `CizgiAcik` (`#F1F5F9`) | Çok hafif ayraç rengi |
| `BackColor` | Kart beyazı | Kartla bütünleşik görünüm |
| `AlternatingRowsDefaultCellStyle` | Beyaz (zebra yok) | Sade ve sakin görünüm |
| `SelectionBackColor` | `#EFF6FF` | Seçili satır açık mavi ile vurgulanır |
| `AutoGenerateColumns` | `false` | Kolonlar elle tanımlanır; teknik alanlar gizlenir, başlıklar Türkçe büyük harf olur |
| `ShowCellToolTips` | `true` | Uzun hücrelerde ipucu gösterilir |
| `AutoSizeColumnsMode` | `Fill` + kolon başına `FillWeight` | Ekran genişliğine oranla sütun genişlikleri |

**Kolonlar neden elle tanımlandı?**

- `DataPropertyName` ile model alanına bağlanır (`TcKimlikNo`, `AdSoyad`, `DogumTarihi`...).
- `HeaderText` ile başlıklar Türkçe büyük harf yazılır: "T.C. KİMLİK NO", "DOĞUM TARİHİ".
- `FillWeight` ile sütunlara oransal genişlik verilir (örneğin müşteri listesinde ad soyad %27, TC %18).
- Tarih `dd.MM.yyyy`, para `N2` biçiminde gösterilir.
- `Tema.SagaHizala` ile tutar/oran sütunları ve başlıkları sağa hizalanır: sayılar alt alta okunur ve karşılaştırma kolaylaşır.

**Renkler tabloda nasıl anlam kazanıyor?**

`CellFormatting` olayında durum sütunu renklendirilir:

| Durum | Renk | Kaynak |
|---|---|---|
| Poliçe: Aktif | Yeşil | `Tema.PoliceDurumRengi` |
| Poliçe: Teklif | Mavi | `Tema.PoliceDurumRengi` |
| Poliçe: İptal | Kırmızı | `Tema.PoliceDurumRengi` |
| Poliçe: Yenilendi | Gri | `Tema.PoliceDurumRengi` |
| Hasar: Ödendi / Onaylandı / Reddedildi | Yeşil / Mavi / Kırmızı | `Tema.HasarDurumRengi` |
| Provizyon: Onaylandı / Reddedildi | Yeşil / Kırmızı | `Tema.ProvizyonDurumRengi` |
| Kurum: Aktif / Süresi Doldu | Yeşil / Turuncu | `Tema.KurumDurumRengi` |
| Kalan gün < 0 / ≤ 7 / diğer | Kırmızı / Turuncu / Normal | `AnaSayfa.cs:27-37` |
| Rapor oranı ≥ %100 / ≥ %60 / diğer | Kırmızı / Turuncu / Yeşil | `RaporlarSayfasi.cs:30-40` |

**Önemli:** Renk tek başına anlam taşımaz; durum metni de hücrede yazılıdır ("Aktif", "Reddedildi", "Ödendi"). Böylece renk körlüğü olan kullanıcılar da bilgiyi okuyabilir.

**Neden DataGridView satırları doğrudan düzenlenemiyor?**

1. Kayıtlar zaten diyalog formlarıyla (`MusteriFormu`, `PoliceFormu`...) düzenlenir.
2. Doğrulama tek noktada, servis katmanında yapılır; tabloda serbest düzenleme bu bütünlüğü bozardı.
3. Yanlışlıkla hücre değiştirme riski ortadan kalkar.
4. Formda kullanıcı tüm alanları ve hata mesajlarını bir arada görür.

**Tek grid, çok sekme:** `TanimlarSayfasi` (Tarifeler / Vergiler / Kısa Dönem) ve `PoliceDetayPenceresi` (Teminatlar / Aile / Zeyiller / Hasarlar / Ödemeler) aynı `DataGridView`'i kullanıp kolonlarını sekmeye göre yeniden kurar (`KolonlariKur`, `EkleKolon`). Böylece her sekme için ayrı grid oluşturulmaz; görünüm ve davranış birebir aynı kalır.

### 4.8 YuvarlakButon — işlem butonları

**Nedir?** Standart `Button`'dan türetilen, yuvarlatılmış köşeli ve üç farklı görsel stile sahip özel buton (`SigortaApp/UI/YuvarlakButon.cs`). Projede **98 adet** vardır.

| Stil | Görünüm | Örnek butonlar |
|---|---|---|
| `Birincil` (varsayılan) | Mavi zemin, beyaz yazı | "Kaydet", "Giriş Yap", "+ Yeni Müşteri", "+ Yeni Poliçe", "Tahsil Et", "CSV Dışa Aktar", "Kaydet" (ayarlar) |
| `Ikincil` | Beyaz zemin, ince çerçeve, koyu yazı | "Vazgeç", "Düzenle", "Geçmiş", "Sağlık Beyanı", "Yenile", "Kapat", "Parola", "Tarifeden Hesapla" |
| `Tehlike` | Açık kırmızı zemin, kırmızı yazı | "Sil", "Çıkış", "İptal Et", "Demo Verisini Sıfırla", iptal onay butonu |

**Davranışlar:**

- Üzerine gelince (hover) ve basılıyken renk değişir; pasifken gri görünür ve el işareti kaybolur (`YuvarlakButon.cs:44-53, 90-95`).
- `KoseYaricapi` varsayılan 8'dir.
- `Button`'dan türediği için klavye ile odaklanma, tıklama ve `Enabled` davranışı standarttır.

**Neden özel buton?** WinForms'un varsayılan butonu sıkıcı ve gri görünür. Üç anlamlı stil sayesinde kullanıcı bir bakışta hangi butonun ana işlem (mavi), yardımcı işlem (beyaz) veya yıkıcı işlem (kırmızı) olduğunu anlar.

**Butonların etkin/pasif olması:** Bir listede satır seçili değilse "Düzenle", "Sil", "Detay", "Geçmiş" gibi butonlar pasiftir (`MusteriListeSayfasi.cs:74-81`). Bazı durumlarda iş kuralı da kontrol edilir: örneğin ödenmiş hasar düzenlenemez (`HasarListeSayfasi.cs:86-90`), iptal edilmiş veya teklif durumundaki poliçede bazı butonlar gizlenir/pasifleşir (`PoliceDetayPenceresi.cs:103-111`).

### 4.9 AramaKutusu — ikonlu arama alanı

**Nedir?** Yuvarlak köşeli, içinde büyüteç ikonu bulunan ve odaklanınca kenarlığı maviye dönen özel arama kutusu (`SigortaApp/UI/AramaKutusu.cs`).

**Nerede kullanıldı?** Menüdeki 9 liste sayfasının araç çubuğunda: Müşteriler, Poliçeler, Hasarlar, Provizyonlar, Ürünler, Teminatlar, Kurumlar, Kullanıcılar, Hatırlatmalar.

**Nasıl çalışır?**

- `Ipucu` özelliği placeholder metnini belirler: "TC, ad soyad veya telefon ara...", "Poliçe no, müşteri veya açıklama ara..."
- Kutuya yazıldıkça `Kutu.TextChanged` olayı tetiklenir.
- Liste sayfaları **300 ms gecikme (debounce)** kullanır: kullanıcı yazmayı bırakınca arama yapılır (`MusteriListeSayfasi.cs:46-60`). Önceki bekleyen arama `CancellationTokenSource` ile iptal edilir.
- Eski bir aramanın geç dönüp yeni sonucu ezmesini engellemek için yükleme sürümü (`_yuklemeSurum`) kontrol edilir.

**Neden özel?** Her listede aynı görünüm ve aynı davranışı tekrar tekrar kurmamak için tek bir bileşen kullanıldı. Büyüteç ikonu ve ipucu metni kullanıcıya arama yapılabileceğini hemen anlatır.

### 4.10 GirdiKutusu — ikonlu giriş kutusu

**Nedir?** İçinde bir `TextBox`, solda bir ikon ve placeholder bulunan yuvarlak giriş alanı (`SigortaApp/UI/GirdiKutusu.cs`). Odaklanınca kenarlık ve ikon mavi olur.

**Nerede kullanıldı?** Yalnızca giriş ekranında: kullanıcı adı alanı (kişi ikonu `\uE77B`) ve parola alanı (kilit ikonu `\uE72E`, `ParolaMi = true` ile gizli).

**Neden?** Giriş ekranı uygulamanın ilk izlenimidir; güçlü ve markaya uygun bir görünüm için özel olarak tasarlanmıştır. İçindeki `TextBox` sayesinde odak, yazma ve `TextChanged` davranışları standart şekilde çalışır.

### 4.11 MenuButonu — sol menü öğeleri

**Nedir?** İkon + metin gösteren, aktif durumu vurgulanan özel buton (`SigortaApp/UI/MenuButonu.cs`). Sol menüde **13 adet** vardır.

**Aktif durum tasarımı:**

- Açık mavi zemin (`#EFF6FF`)
- Sol kenarda 3 px mavi vurgu çizgisi
- Mavi ikon ve mavi kalın yazı (`MenuButonu.cs:53-72`)
- Üzerine gelince hafif açık zemin
- Pasif öğelerde soluk gri ikon, koyu gri metin

**Rol bağlantısı:** `AnaForm.cs:39-40` ile yönetici olmayan kullanıcıda `btnKullanicilar` gizlenir.

**Neden özel?** Standart butonla ikon + metin + sol vurgu çizgisi + aktif zemin düzenini bu kadar temiz ve tutarlı kurmak zor olurdu. Tek sınıf, 13 öğede aynı görünümü sağlar.

### 4.12 OzetKarti — özet gösterge kartları

**Nedir?** Başlık, büyük bir değer, alt not ve opsiyonel ikon içeren kart (`SigortaApp/UI/OzetKarti.cs`). İçerik `OnPaint` içinde `TextRenderer` ile çizilir; değer sığmazsa font otomatik küçültülür (`OzetKarti.cs:109-131`). Projede **16 adet** vardır.

**Nerede kullanıldı?**

| Ekran | 4 kart |
|---|---|
| Ana Sayfa | Müşteri, Aktif Poliçe, Bekleyen Hasar, Yaklaşan Yenileme |
| Raporlar | Poliçe Primi, Tahsilat, Toplam Hasar, Hasar / Prim Oranı |
| Poliçe Detayı | Prim, Süre, Teminat, Aile |
| Müşteri Geçmişi | Poliçe, Toplam Prim, Hasar, Ödenen Hasar |

**Neden?** Yoğun sayfaların üstünde önemli sayıları tek bakışta göstermek için. Kullanıcı tabloyu okumadan önce durumu (kaç müşteri, ne kadar prim, kaç bekleyen hasar) anlar. Kartın ikon zemini ve rengi anlamlıdır: yeşil aktif poliçe, turuncu bekleyen hasar gibi.

### 4.13 KartPanel — beyaz yuvarlak kartlar

**Nedir?** Yuvarlak köşeli, ince çerçeveli panel (`SigortaApp/UI/KartPanel.cs`). Projede **24 adet** kullanılır.

**Nerede kullanıldı?**

- Tablo kartları: `kartMusteriler`, `kartPoliceler`, `kartHasarlar`, `kartUrunler`, `kartTanimlar`...
- Ayar kartları: `kartHatirlatma`, `kartDemo`, `kartVeriOzet`
- Form içi bölüm: sağlık beyanındaki risk özeti (`pnlRisk`)
- Rapor kartı: `kartRapor`

**Neden?** İçerik açık gri zemin üzerinde beyaz bir kartın içine alındığında görsel hiyerarşi oluşur. Yuvarlak köşe ve ince çerçeve modern, yumuşak bir görünüm verir. `ZeminRengi` yardımcısı sayesinde saydam ebeveyn üzerinde de doğru arka plan çizilir.

### 4.14 Yerleşim kapları: Panel, FlowLayoutPanel, TableLayoutPanel

| Kontrol | Görevi | Projeden örnek |
|---|---|---|
| `Panel` | Bölge/şerit ayırır, `Dock` ile yerleşir | `pnlSidebar` (sol menü), `pnlIcerik` (içerik), `pnlBaslik` (başlık şeridi), `pnlArac` (arama + filtre + butonlar), `pnlAlt` (form alt buton şeridi) |
| `FlowLayoutPanel` | Çocuk kontrolleri sırayla dizer | Form alanları dikey akar (`FlowDirection.TopDown`, `WrapContents = false`, `AutoScroll = true`); butonlar sağa yaslanır (`FlowDirection.RightToLeft`, `Dock = Right`); sidebar menüsü dikey akar |
| `TableLayoutPanel` | Satır/sütun oranlı ızgara | Ana Sayfa'da 4 özet kart `%25` x 4 sütun (`tlpKartlar`), iki tablo `%56 / %44` (`tlpIcerik`); Ayarlar'da iki kart yan yana; Poliçe formunda başlangıç/bitiş tarihi yan yana (`tlpTarifeler`, `tlpTarihler`) |

**Neden bu kaplar?** Pencere yeniden boyutlandığında kontroller elle koordinat hesaplamadan düzgün yerleşir. Formlarda `FlowLayoutPanel` sayesinde yeni alan eklemek sadece `Controls.Add` demektir.

### 4.15 Küçük ama önemli parçalar

| Parça | Nerede? | Neden? |
|---|---|---|
| `AcceptButton` / `CancelButton` | Tüm formlar (ör. `MusteriFormu.cs:50-51`, `LoginFormu.cs:17-18`) | Enter = Kaydet/Giriş, Esc = Vazgeç/Kapat. Klavye ile hızlı kullanım |
| `KeyDown` Esc yakalama | `PoliceDetayPenceresi.cs:39-42`, `MusteriGecmisiPenceresi.cs:52-55` | Sekmeli detay pencerelerinde de Esc ile kapanma |
| `MessageBox` onayları | Silme, iptal, çıkış, demo sıfırlama | Geri alınamaz işlemlerden önce "Emin misiniz?" sorusu |
| `SaveFileDialog` | `RaporlarSayfasi.cs:90-126` | CSV dosyasının nereye kaydedileceğini kullanıcıya seçtirme |
| Boş durum mesajları | `lblBilgi`: "Bu poliçeye tanımlı teminat yok." | Boş tabloda kullanıcının ne yapacağını anlamasını sağlama |
| Yükleme durumu | `lblSayi` = "Yükleniyor..." / buton pasifleştirme | İşlem sürerken ikinci kez tıklamayı engelleme |
| İlk odak | `LoginFormu.cs:24` kullanıcı adına odaklanır | Kullanıcı hemen yazmaya başlar |
| Hata sonrası odak | `LoginFormu.cs:57-58` parolayı seçip odaklar | Düzeltmeyi kolaylaştırma |
| `IYenilenebilirSayfa` | Tüm liste sayfaları, Ana Sayfa, Ayarlar vb. | Sayfaya dönüldüğünde verinin tazelenmesi |
| `BosSayfa` | `UI/BosSayfa.cs` | Başlık + açıklamadan oluşan boş sayfa iskeleti (şu an kullanılmıyor) |

---

## 5. Ekran ekran sunum turu (demo rehberi)

Aşağıdaki sıra, canlı demoda ekranları gezerken kullanılabilir. Her ekran için "ne göster / ne anlat" notları vardır.

### 5.1 Giriş ekranı (`LoginFormu`)

- **Göster:** Sol tarafta marka paneli (SigortaApp, slogan, 3 madde, sürüm); sağ tarafta giriş formu. Kullanıcı adı ve parola alanları ikonlu `GirdiKutusu`. Altta `admin / admin123` ipucu.
- **Anlat:** İki alan da `TextBox` tabanlı ama `GirdiKutusu` ile sarılmış; parola yıldızlı görünür. Hatalı girişte kırmızı `lblHata` mesajı çıkar ve parola otomatik seçilir. Enter giriş yapar, Esc kapatır. Boş alan kontrolü formda, asıl doğrulama `KullaniciService` içindedir.
- **Neden:** İlk izlenim; tutarlı, sade ve odaklı bir giriş.

### 5.2 Ana pencere ve sol menü (`AnaForm`)

- **Göster:** Sol menüde üç grup: GENEL, TANIMLAR, SİSTEM. Aktif "Ana Sayfa" açık mavi zemin ve sol mavi çizgiyle vurgulu. Altta kullanıcı adı, rolü, "Parola" ve "Çıkış" butonları.
- **Anlat:** Her menü öğesi bir `UserControl` sayfası açar. Sayfalar ilk açıldığında oluşturulup önbelleğe alınır; geri dönüldüğünde tazelenir. Yönetici olmayan kullanıcı "Kullanıcılar" menüsünü görmez.

### 5.3 Ana Sayfa (`AnaSayfa`)

- **Göster:** Üstte 4 özet kart (Müşteri, Aktif Poliçe, Bekleyen Hasar, Yaklaşan Yenileme). Altında iki tablo: Yenileme Takibi ve Son Hasarlar.
- **Anlat:** `lblAlt` bugünün tarihini Türkçe yazar ("26 Aralık 2026, cumartesi" gibi). Özet kartlar `OzetKarti` bileşenidir. Yenileme tablosunda kalan gün < 0 ise kırmızı, ≤ 7 ise turuncu; satıra çift tıklayınca `PoliceDetayPenceresi` açılır. Kartların alt notları anlamlı bilgi taşır ("2 teklif bekliyor", "1 poliçenin vadesi geçmiş").

### 5.4 Müşteriler (`MusteriListeSayfasi` + `MusteriFormu`)

- **Göster:** Başlık "Müşteriler", alt açıklama; araç çubuğunda arama kutusu ve sağda 5 buton (+ Yeni Müşteri, Düzenle, Geçmiş, Sağlık Beyanı, Sil). Beyaz kart içinde 5 kolonlu tablo; altta "N müşteri listeleniyor".
- **Anlat:** Arama 300 ms gecikmeli çalışır. Satır seçilmeden Düzenle/Geçmiş/Sağlık Beyanı/Sil pasiftir. Satıra çift tıklamak düzenleme formunu açar. Silme öncesi onay istenir; geçmiş poliçe ve hasarlar korunur.
- **Form:** `MusteriFormu` 480 × 700 sabit penceredir; alanlar dikey akar. TC alanında rakam dışı karakter girilemez, 11 hane zorunludur; yazarken `lblTc` önce "3/11" der, geçerli olunca yeşil "Geçerli T.C. Kimlik No", yanlışsa kırmızı "Geçersiz T.C. Kimlik No" gösterir. Doğum tarihi takvimden seçilir (gelecek tarih seçilemez). Adres çok satırlıdır. Kaydet/Vazgeç sağ altta; işlem sürerken Kaydet pasifleşir. Hata mesajı formun altındaki kırmızı `lblHata` etiketine yazılır.

### 5.5 Poliçeler (`PoliceListeSayfasi` + `PoliceFormu`)

- **Göster:** Müşteri, ürün, başlangıç, bitiş, prim, durum kolonları. Filtre ComboBox'ı ("Tümü, Aktif, Teklif..."). Butonlar: + Yeni Poliçe, Detay, Düzenle, İptal Et.
- **Anlat:** Durum sütunu renklidir; ancak metin de okunur. Düzenle butonu yalnızca "Bağlı" veya "Teklif" durumundaki kayıtlarda etkindir; "İptal Et" yalnızca bağlı ve süresi gelmemiş aktif poliçede etkindir.
- **Form:** Müşteri ve ürün `ComboBox` ile yazarak aranır. Poliçe no otomatik üretilir. Başlangıç tarihi değişince bitiş +1 yıl olur. "Tarife Grubu" ComboBox'ı (Bireysel/Aile/Kurumsal) ve "Tarifeden Hesapla" butonu ile net prim otomatik doldurulur; sonuç mavi/turuncu/yeşil bilgi metniyle `lblTarifeSonuc`'a yazılır. Net prim değiştikçe vergi ve toplam `Label`'ları anında güncellenir. "Teklif olarak kaydet" CheckBox'ı yalnızca yeni kayıtta görünür ve numara serisini değiştirir. Taksit sayısı `NumericUpDown`'dır (1–12).

### 5.6 Hasarlar (`HasarListeSayfasi` + `HasarFormu`)

- **Göster:** 7 kolonlu tablo, durum filtresi, arama. Formda poliçe ve teminat ComboBox'ları, hasar tarihi, tutar, açıklama.
- **Anlat:** Yeni hasarda poliçe seçilince dönem bilgisi ve teminat seçenekleri yüklenir; "Teminat seçilmedi (isteğe bağlı)" seçeneği de vardır. Teminat seçilince limit/bekleme süresi bilgisi `lblTeminatBilgi`'de gösterilir. Düzenleme modunda poliçe alanı sabit metin olur, durum ComboBox'ı görünür. Ödenmiş hasar düzenlenemez.

### 5.7 Provizyonlar (`ProvizyonListeSayfasi` + `ProvizyonFormu`)

- **Göster:** 9 kolonlu tablo; formda poliçe, teminat, anlaşmalı kurum ComboBox'ları; talep ve geçerlilik tarihleri; tahmini ve onaylanan tutarlar.
- **Anlat:** Yeni provizyonda önce poliçe, sonra teminat ve kurum seçilir. Düzenleme modunda "karar paneli" açılır: durum "Onaylandı" seçilmedikçe "Onaylanan Tutar" alanı pasiftir. Silme onayı istenir.

### 5.8 Hatırlatmalar (`HatirlatmalarSayfasi`)

- **Göster:** Tür filtresi (Tümü / Poliçe Yenileme / Taksit / Provizyon), arama kutusu, "Yenile" ve "Poliçeyi Aç" butonları. Tabloda "KALAN" kolonu renklidir.
- **Anlat:** Gecikmiş hatırlatmalar kırmızı, 7 gün ve altı turuncu. Satıra çift tıklamak poliçe detayını açar.

### 5.9 Raporlar (`RaporlarSayfasi`)

- **Göster:** Üstte 4 özet kart (Poliçe Primi, Tahsilat, Toplam Hasar, Hasar/Prim Oranı); "CSV Dışa Aktar" (birincil) ve "Yenile" (ikincil) butonları; 9 kolonlu ürün performans tablosu.
- **Anlat:** Hasar/prim oranı %100 ve üzeri kırmızı, %60 ve üzeri turuncu, altı yeşil. "CSV Dışa Aktar" `SaveFileDialog` ile dosya konumu sorar ve noktalı virgülle ayrılmış, UTF-8 BOM'lu dosya yazar.

### 5.10 Tanımlar (`TanimlarSayfasi`)

- **Göster:** "Tarifeler", "Vergiler", "Kısa Dönem" butonları (sekmeler). Seçili sekme birincil mavi stille, diğerleri ikincil stille görünür. Altında açıklama etiketi ve tek tablo.
- **Anlat:** Burada gerçek bir `TabControl` yoktur; sekmeler `YuvarlakButon` ile yapılmıştır ki tema ile bütünleşsin. Sekme değişince `gridTanimlar`'ın kolonları yeniden kurulur. "+ Yeni" ilgili formu açar (`TarifeFormu`, `VergiFormu`, `KisaDonemFormu`).

### 5.11 Ürünler, Teminatlar, Kurumlar, Kullanıcılar

- **Ortak şablon:** Başlık + açıklama + arama kutusu + sağda işlem butonları + beyaz kart içinde tablo + alt sayacı.
- **Ürünler:** "+ Yeni Ürün", "Düzenle", "Teminatlar" (→ `UrunTeminatlariPenceresi`), "Aktif / Pasif". Durum sütunu yeşil/gri.
- **Teminatlar:** "+ Yeni Teminat", "Düzenle", "Sil".
- **Kurumlar:** Tür filtresi ComboBox'ı; sütunlarda tür, şehir, telefon, indirim, sözleşme bitişi, durum (Aktif yeşil, Süresi Doldu turuncu).
- **Kullanıcılar:** Yalnızca yönetici erişir. Kullanıcı formunda rol ComboBox'ı, "Kullanıcı aktif" CheckBox'ı, parola ve parola tekrarı alanları vardır. Kullanıcı kendi hesabını silemez (`btnSil` pasif).

### 5.12 Ayarlar (`AyarlarSayfasi`)

- **Göster:** İki kart yan yana: "Yenileme Hatırlatma" ve "Demo Verisi". Altta "Veri Özeti" tablosu.
- **Anlat:** Hatırlatma günü `NumericUpDown` ile 1–365 arası seçilir; yanındaki örnek metin "Bitişe 30 gün kala listelenir." şeklinde canlı güncellenir. "Demo Verisini Sıfırla" tehlike stilli butondur ve onay ister. Veri Özeti tablosu her tablodaki kayıt sayısını gösterir.

### 5.13 Detay pencereleri

| Pencere | İçerik ve arayüz özellikleri |
|---|---|
| `PoliceDetayPenceresi` | Üstte 4 `OzetKarti` (Prim, Süre, Teminat, Aile). Altında 5 sekme butonu: "Teminatlar (n)", "Aile (n)", "Zeyiller (n)", "Hasarlar (n)", "Ödemeler (n)". Aynı `gridIcerik` sekmeye göre farklı kolonlarla dolar. "Tahsil Et" yalnızca Ödemeler sekmesinde görünür. Aksiyon butonları duruma göre görünür/gizlenir (Düzenle, Poliçeleştir, Yenile, Zeyil Ekle, İptal Et). Esc kapatır |
| `MusteriGecmisiPenceresi` | 4 `OzetKarti` (Poliçe, Toplam Prim, Hasar, Ödenen Hasar); "Poliçeler (n)" ve "Hasarlar (n)" sekmeleri; iki ayrı grid görünürlükle değişir; `lblBilgi` alt bilgi verir |
| `AileBireyleriPenceresi` | Başlık + alt açıklama; "+ Ekle", "Düzenle", "Sil"; `gridAile`; çift tıkla düzenle; Esc kapatır |
| `UrunTeminatlariPenceresi` | "Ürün Teminatları"; "+ Teminat Ekle", "Düzenle", "Çıkar"; `gridTeminatlar` (teminat, limit, katılım, bekleme, istisnalar) |

---

## 6. Sunumda sorulabilecek sorular ve kısa cevaplar

| Soru | Kısa cevap | Detay / dosya |
|---|---|---|
| **Label nerelerde kullanıldı?** | Sayfa başlıkları, alt açıklamalar, form alan etiketleri, hata mesajları, sayaçlar, canlı hesap sonuçları ve ikonlar için. | `lblBaslik`, `lblAlt`, `lblTcEtiket`, `lblHata`, `lblSayi`, `lblVkiDeger`, `lblRiskDeger` → `SaglikBeyaniFormu`, `AnaForm` |
| **Label neden bu kadar çok?** | Ekrandaki tüm sabit ve dinamik yazılar Label'dır; giriş almaz, odak çalmaz, hafiftir. | 240+ `new Label(` |
| **TextBox nerede kullanıldı?** | Müşteri bilgileri, poliçe no, açıklamalar, notlar, parolalar gibi serbest metin alanlarında. | `MusteriFormu.Designer.cs:128-255` |
| **Neden TextBox yerine bazen NumericUpDown?** | Sayısal alanlarda aralık, ondalık ve binlik ayraç garantisi için; TextBox'a harf yazılabilir. | `numPrim`, `numTutar`, `numBoy`, `numKilo` |
| **Neden ComboBox?** | Kullanıcının listede olmayan değer yazmasını engeller; kayıtları Id ile bağlar; filtreleri tek tıkla değiştirir. | `PoliceFormu.cmbMusteri`, `HasarListeSayfasi.cmbDurum` |
| **Neden DropDownList ile DropDown karışık?** | Sabit seçimlerde yazmayı kapatmak için `DropDownList`; uzun müşteri/ürün listelerinde yazarak arama için `DropDown + AutoComplete`. | `PoliceFormu.cmbMusteri` |
| **Neden CheckBox, RadioButton yok?** | Tüm işaretler bağımsız evet/hayır sorularıdır (6 sağlık sorusu, teklif, limitsiz, süresiz, aktif). RadioButton tek seçim içindir. | `SaglikBeyaniFormu` (6 CheckBox) |
| **Neden DateTimePicker?** | Geçersiz tarih yazılamaz; `MinDate`/`MaxDate` ile iş kuralları arayüzde uygulanır; format tektir. | `dtDogum.MaxDate = DateTime.Today`, `dtIptal.MinDate/MaxDate` |
| **DataGridView (GridView) neden kullanıldı?** | Çok kolonlu kayıtları, başlık, format, renk ve seçim davranışıyla tek bileşende göstermek için. ListBox tek kolonludur, yetmez. | 19 grid, 17 dosya |
| **Grid neden düzenlenemiyor?** | Tüm düzenlemeler diyalog formlarında yapılır; doğrulama servis katmanında tek noktadadır; yanlışlıkla değişikliği önler. | `Tema.GridUygula`: `ReadOnly = true`, `AllowUserToAddRows = false` |
| **Grid kolonları neden elle tanımlandı?** | Teknik alanları (Id vb.) gizlemek, Türkçe büyük başlık vermek, oranlı genişlik ve tarih/para formatı belirlemek için. | `AutoGenerateColumns = false`, `DataPropertyName`, `FillWeight` |
| **Tablolardaki renkler ne anlatıyor?** | Durum: yeşil başarılı/aktif, mavi teklif/onaylı, turuncu uyarı/bekleyen, kırmızı tehlike/red. Metin de hücrede yazılı olduğu için renk tek başına anlam taşımaz. | `Tema.cs:54-83`, `CellFormatting` olayları |
| **Neden özel butonlar?** | Üç anlamlı stil (birincil/ikincil/tehlike), hover/pressed/pasif durumları ve tutarlı yuvarlak görünüm için. | `YuvarlakButon.cs` (98 adet) |
| **Neden hem Form hem UserControl?** | Menü sayfaları ana pencerede kalıcıdır (UserControl); giriş/detay işleri modal pencerede bitip kapanır (Form). | `AnaForm`, `MusteriListeSayfasi`, `MusteriFormu` |
| **Formlar neden sabit boyutlu?** | Diyaloglar küçük ve öngörülebilir olmalı; sabit boyut yerleşimi bozmaz, ekran ortasında açılır. Ana pencere ise esnektir. | `FormBorderStyle.FixedDialog`, `StartPosition.CenterParent` |
| **Renkler neden bu kadar az?** | Renk bilgi taşıdığı yerde kullanılır; geri kalan her şey beyaz/gri tonlarıdır. Bu, veriyi öne çıkarır ve gözü yormaz. | `Tema.cs:12-40` |
| **Renk körü kullanıcılar düşünüldü mü?** | Evet: durum metinleri her zaman hücrede yazılıdır; renk yalnızca ek vurgudur. Metin/zemin kontrastı yüksektir (koyu metin açık zemin). | Örn. "Aktif" + yeşil |
| **Arama nasıl çalışıyor?** | Yazarken 300 ms beklenir; süre dolunca servis çağrılır; önceki arama iptal edilir; eski sonuç yeni sonucu ezmesin diye sürüm kontrolü vardır. | `MusteriListeSayfasi.cs:46-69` |
| **Doğrulama (validasyon) nerede?** | Formda ipucu/alan kontrolü (boş alan, rakam filtresi, canlı TC durumu) + asıl iş kuralları `Services/` içindeki `Dogrula` metotlarında. Hata mesajı `Sonuc` ile dönüp `lblHata`'da gösterilir. | `MusteriService.cs`, `Sonuc.cs`, `MusteriFormu.cs` |
| **Uygulama neden donmuyor?** | Veritabanı işlemleri `async/await` ile yapılır; işlem sürerken butonlar pasifleşir; aramalar geciktirilir; eski/geç sonuçlar sürüm sayacıyla atılır. | `PoliceFormu.cs`, `MusteriListeSayfasi.cs` |
| **Hata mesajları nasıl gösteriliyor?** | Form içi doğrulama hataları `lblHata` etiketinde kırmızı; başarılı işlemler çoğunlukla pencere kapanışı veya `MessageBox`; kritik işlem öncesi onay `MessageBox` ile. | `MusteriFormu.cs:109`, `AyarlarSayfasi.cs:113-126` |
| **Neden ikonlar resim değil?** | Segoe MDL2 Assets fontu her çözünürlükte net, ekstra dosya gerektirmez, rengi tema ile değişir. | `Tema.Ikon`, `MenuButonu`, `AramaKutusu` |
| **Neden sekmeler gerçek TabControl değil?** | Tema ile uyumlu yuvarlak butonlar ve tek grid kullanmak için. Ayrıca tema tutarlılığı korunuyor. | `TanimlarSayfasi.cs:52-58`, `PoliceDetayPenceresi.cs:116-210` |
| **Neden çok Label içeren özel kartlar var (OzetKarti)?** | Değer çok uzun olursa font otomatik küçülsün ve hizalama kusursuz olsun diye içerik `OnPaint` içinde `TextRenderer` ile çizilir. | `OzetKarti.cs:109-131` |
| **Yeni bir ekran nasıl eklenir?** | Bir `UserControl` + `InitializeComponent`; `IYenilenebilirSayfa` uygulanır; `AnaForm._sayfalar` sözlüğüne bir `MenuButonu` ile eklenir. Form ise `Form`'dan türetilir, `ShowDialog` ile açılır. | `AnaForm.cs:25-46` |
| **Veri nerede saklanıyor?** | Yerel SQLite veritabanı `%LocalAppData%\SigortaApp\sigorta.db`; Entity Framework Core migration'ları ilk açılışta uygulanır. | `Program.cs:15-25`, `Data/AppDbContext.cs` |

---

## 7. Kontrol envanteri (sayılar)

Kaynak kodda (`*.cs`, Designer dahil) `new X(` çağrıları sayıldığında yaklaşık envanter:

| Kontrol / bileşen | Adet | Kullanım özeti |
|---|---:|---|
| `Label` | 244+ | Başlık, etiket, hata, sayaç, bilgi, ikon |
| `YuvarlakButon` | 98 | Tüm işlem butonları (3 stil) |
| `Panel` | 62 | Sidebar, içerik, şeritler, form alt bölümleri |
| `FlowLayoutPanel` | 53 | Dikey form alanları, sağa yaslı butonlar, menü |
| `TextBox` | 37 (+2 özel kutu içinde) | Serbest metin girişleri |
| `ComboBox` | 26 | Filtreler, kayıt seçimi, sabit seçenekler |
| `KartPanel` | 24 | Beyaz yuvarlak kartlar |
| `DataGridView` | 19 | 17 dosyada tablo görünümü |
| `NumericUpDown` | 19 | Sayısal alanlar (para, yaş, oran, gün, boy/kilo) |
| `OzetKarti` | 16 | 4 ekranda 4'er özet kart |
| `DateTimePicker` | 14 | Tarih alanları |
| `MenuButonu` | 13 | Sol menü öğeleri |
| `CheckBox` | 12 | Bağımsız evet/hayır işaretleri |
| `AramaKutusu` | 9 | 9 liste sayfasında arama |
| `TableLayoutPanel` | 8 | Kart/panel ızgaraları, yan yana tarih alanları |
| `GirdiKutusu` | 2 | Giriş ekranı kullanıcı adı ve parola |
| `RadioButton` | 0 | Bağımsız seçimler için CheckBox tercih edildi |
| `MaskedTextBox` | 0 | TC/telefon için TextBox + MaxLength + KeyPress |
| `ListBox` | 0 | Çok kolonlu veri için DataGridView |
| `TabControl` | 0 | Sekmeler YuvarlakButon ile yapıldı |
| `PictureBox` | 0 | İkonlar Segoe MDL2 Assets fontundan |

> Not: Sayılar yalnızca `new Kontrol(` kalıbıyla sayılmıştır; bu nedenle "244+" gibi yaklaşık ifadeler kullanılmıştır. Bir kontrolün nerede kullanıldığını görmek için `Forms/` ve `UI/` klasörlerindeki `*.Designer.cs` dosyalarına bakmak yeterlidir.

### "Neden bazı kontroller hiç yok?"

- **RadioButton yok:** Tüm ikili seçimler birbirinden bağımsız evet/hayır bilgileridir; CheckBox doğru kontrol.
- **MaskedTextBox yok:** TC için `TextBox` + `MaxLength = 11` + rakam filtresi + canlı doğrulama; sayılar için `NumericUpDown`; tarihler için `DateTimePicker` kullanıldı.
- **ListBox yok:** Kayıtlar birden fazla sütun içerdiğinden `DataGridView` tercih edildi.
- **TabControl yok:** Tema ile bütünleşen sekmeler `YuvarlakButon` stil değişimiyle kuruldu.
- **PictureBox yok:** İkonlar font tabanlı olduğu için ayrı görsel kontrolüne gerek kalmadı.

---

## 8. Dosya haritası

Sunum sırasında "bu nerede?" sorusuna hızlı bakış:

| Dosya / klasör | Rolü | Öne çıkan içerik |
|---|---|---|
| `SigortaApp/Program.cs` | Başlangıç noktası | Migration, demo veri, varsayılan kullanıcı, giriş döngüsü |
| `SigortaApp/SigortaApp.csproj` | Proje tanımı | .NET 10 WinForms, EF Core SQLite paketleri |
| `SigortaApp/UI/Tema.cs` | Tasarım sistemi | Renkler, fontlar, `GridUygula`, `FormUygula`, `SagaHizala`, durum renkleri |
| `SigortaApp/UI/KartPanel.cs` | Özel kontrol | Yuvarlak köşeli kart |
| `SigortaApp/UI/YuvarlakButon.cs` | Özel kontrol | 3 stilli buton, hover/pressed/pasif |
| `SigortaApp/UI/AramaKutusu.cs` | Özel kontrol | Büyüteç ikonlu arama kutusu |
| `SigortaApp/UI/GirdiKutusu.cs` | Özel kontrol | İkonlu, parola destekli giriş kutusu |
| `SigortaApp/UI/MenuButonu.cs` | Özel kontrol | İkonlu, aktif durumlu menü öğesi |
| `SigortaApp/UI/OzetKarti.cs` | Özel kontrol | Başlık/değer/alt not/ikon kartı |
| `SigortaApp/UI/BosSayfa.cs` | Özel kontrol | Boş sayfa iskeleti (şu an kullanılmıyor) |
| `SigortaApp/UI/IYenilenebilirSayfa.cs` | Arayüz | Sayfa tekrar açıldığında `YenileAsync` |
| `SigortaApp/Forms/AnaForm.cs` | Uygulama kabuğu | Menü, sayfa geçişi, önbellek, rol kontrolü |
| `SigortaApp/Forms/LoginFormu.cs` | Giriş ekranı | Giriş doğrulaması, hata mesajı, odak yönetimi |
| `SigortaApp/Forms/*Formu.cs` | Veri giriş pencereleri | Müşteri, poliçe, hasar, provizyon, sağlık beyanı, kurum, tanım formları |
| `SigortaApp/Forms/*Penceresi.cs` | Detay/alt listeler | Poliçe detayı, müşteri geçmişi, aile bireyleri, ürün teminatları |
| `SigortaApp/UI/*ListeSayfasi.cs` | Menü sayfaları | Müşteri, poliçe, hasar, provizyon, ürün, teminat, kurum listeleri |
| `SigortaApp/UI/AnaSayfa.cs` | Ana Sayfa | Özet kartlar + iki tablo |
| `SigortaApp/UI/RaporlarSayfasi.cs` | Raporlar | Özet kartlar, ürün tablosu, CSV dışa aktarma |
| `SigortaApp/UI/TanimlarSayfasi.cs` | Tanımlar | 3 sekme, dinamik grid kolonları |
| `SigortaApp/UI/AyarlarSayfasi.cs` | Ayarlar | Hatırlatma günü, demo sıfırlama, veri özeti |
| `SigortaApp/UI/HatirlatmalarSayfasi.cs` | Hatırlatmalar | Tür filtresi, renkli kalan gün |
| `SigortaApp/UI/KullanicilarSayfasi.cs` | Kullanıcılar | Arama, ekleme/düzenleme/silme, kendi hesabını silememe |
| `SigortaApp/Models/` | Veri modelleri | `Musteri`, `Police`, `Hasar`, `Kurum`, `Kullanici`, ekran satır modelleri |
| `SigortaApp/Services/` | İş kuralları | `Dogrula`, ekleme/güncelleme/silme, hesaplamalar, arama |
| `SigortaApp/Data/` | Veritabanı erişimi | `AppDbContext`, `DemoVeri` |
| `SigortaApp/Helpers/` | Yardımcılar | TC doğrulayıcı, parola hash, çok kelimeli arama |
| `SigortaApp/Migrations/` | Veritabanı geçişleri | EF Core migration dosyaları |
| `*.Designer.cs` | Görsel yerleşim | `InitializeComponent`: kontrollerin konumu, boyutu, rengi, metni |
| `*.cs` (Designer dışı) | Davranış | Olaylar, veri yükleme, hesaplama, doğrulama, `ShowDialog` |
| `*.resx` | Kaynak dosyaları | Form kaynakları (varsayılan WinForms dosyaları) |

**Designer.cs ve .cs ayrımı nasıl anlatılır?**

> "WinForms'ta her formun iki dosyası olur: `Designer.cs` ekranda neyin nerede duracağını tarif eder; diğer `.cs` dosyası ise butona basınca ne olacağını yazar. Yani biri görünüm, diğeri davranış."

---

## 9. Önerilen 10–12 dakikalık sunum planı

| Süre | Bölüm | Ne yapılır? | İlgili kısım |
|---|---|---|---|
| 0:00–1:00 | Giriş | Projenin ne olduğu, kime hitap ettiği, teknoloji özeti | Bölüm 1 |
| 1:00–2:30 | Arayüz iskeleti | Giriş → AnaForm akışı, sol menü + içerik yapısı, rol bazlı menü | Bölüm 2 |
| 2:30–4:00 | Tasarım dili | 4 ilke, renk paleti, Segoe UI + ikon fontu, özel kontrol kütüphanesi | Bölüm 3 |
| 4:00–7:30 | Kontroller | Label → TextBox → ComboBox → NumericUpDown → DateTimePicker → CheckBox → DataGridView → butonlar ve özel kontroller | Bölüm 4 |
| 7:30–9:30 | Canlı demo | Bölüm 5'teki sırayla 4–5 ekran gezilir | Bölüm 5, 9.1 |
| 9:30–10:30 | Kapanış ve sorular | Neden kararlar + sık sorular + özet cümle | Bölüm 6, 11 |

### 9.1 Canlı demo adımları (kontrol listesi)

1. `dotnet run --project SigortaApp` ile uygulamayı aç.
2. `admin` / `admin123` ile giriş yap.
3. **Ana Sayfa:** 4 özet kartı ve iki tabloyu göster; kırmızı/turuncu "Kalan" değerlerine dikkat çek.
4. **Müşteriler:** Arama kutusuna bir şey yaz; `+ Yeni Müşteri` penceresinde TC alanına deneme yaz — canlı "x/11" ve yeşil/kırmızı geri bildirimi göster; Kaydet.
5. **Poliçeler:** Durum filtresini değiştir; `+ Yeni Poliçe` → müşteri ve ürünü ComboBox'ta yazarak ara, "Tarifeden Hesapla" ile prim/vergi/toplamın anlık güncellendiğini göster; "Teklif olarak kaydet" CheckBox'ını göster; Kaydet.
6. Poliçe satırına **çift tıkla** → Detay penceresinde 5 sekmeyi gez; `Tahsil Et` butonunun yalnızca Ödemeler sekmesinde çıktığını göster.
7. **Müşteriler → Sağlık Beyanı:** Boy/kilo değiştir, 6 CheckBox'ı işaretle; VKİ ve risk seviyesinin anlık değiştiğini göster.
8. **Raporlar:** 4 özet kartı, renkli oran sütununu ve `CSV Dışa Aktar`'ı göster (istersen dosya kaydet).
9. **Tanımlar:** Tarifeler / Vergiler / Kısa Dönem sekmelerinde tablo kolonlarının değiştiğini göster.
10. **Ayarlar:** Hatırlatma gününü değiştir; örnek metnin anlık güncellendiğini göster. (Sunum sırasında demo verisini sıfırlama butonuna basma.)

> İpucu: Demo verisi ilk açılışta otomatik yüklenir; sunum öncesi uygulamayı bir kez açıp kapatmak veritabanının hazır olmasını sağlar.

---

## 10. Sözlük (hiç bilmeyenler için)

| Terim | Basit açıklama |
|---|---|
| **WinForms** | Windows'ta masaüstü programı yapmayı sağlayan .NET arayüz teknolojisi |
| **Form** | Bağımsız bir pencere (örneğin "Yeni Müşteri" penceresi) |
| **UserControl** | Başka bir pencerenin içine yerleştirilebilen ekran parçası (örneğin "Müşteriler" sayfası) |
| **Kontrol (Control)** | Ekrandaki her bir arayüz öğesi: buton, etiket, kutu, tablo... |
| **Label** | Sadece yazı gösteren etiket |
| **TextBox** | Serbest yazı yazılan giriş kutusu |
| **ComboBox** | Açılır listeden seçim yapılan kutu |
| **NumericUpDown** | Sadece sayı girilen, oklu kutu |
| **DateTimePicker** | Takvimden tarih seçilen kutu |
| **CheckBox** | İşaretlenebilen kutu; evet/hayır |
| **DataGridView** | Satır ve sütunlardan oluşan tablo kontrolü (grid) |
| **Olay (Event)** | "Tıklanınca", "yazı değişince", "satır seçilince" gibi tetikleyiciler |
| **DataSource** | Tablo veya listenin veri kaynağı; bağlanınca satırlar otomatik oluşur |
| **Dock** | Kontrolün bulunduğu alanın kenarına yapışmasını ve alanı doldurmasını sağlar |
| **Designer.cs** | Formun görsel yerleşimini tutan dosya (`InitializeComponent`) |
| **GDI+** | Windows'ta özel çizim yapmayı sağlayan grafik kütüphanesi |
| **Async / Await** | Uzun işlemleri arka planda yürütüp arayüzün donmasını engelleyen yapı |
| **Debounce** | Kullanıcı yazmayı bıraktıktan kısa süre sonra işlem yapma tekniği (burada 300 ms) |
| **EF Core / Migration** | Veritabanı tablolarını C# sınıflarıyla yönetme ve güncelleme aracı |
| **SQLite** | Tek dosyalık, kurulum gerektirmeyen yerel veritabanı |
| **DPI ölçekleme** | Farklı ekran çözünürlüklerinde arayüzün orantılı büyümesi |

---

## 11. Kapanış cümlesi

> "SigortaApp arayüzünde her kontrol bir görev üstlenir: **Label** bilgi verir, **TextBox** serbest metin alır, **ComboBox** listeden seçim yaptırır, **NumericUpDown** sayıyı sınırlar, **DateTimePicker** tarihi garanti eder, **CheckBox** evet/hayır sorar, **DataGridView** ise kayıtları okunaklı bir tabloda gösterir. Renk, font ve bileşenler tek bir **Tema** sınıfından geldiği için tüm ekranlar aynı dili konuşur. Sonuç: sakin, ferah, tutarlı ve yoğun veri girişinde kullanıcıyı yormayan bir arayüz."

**Sunucuyu kapatırken söylenebilecek son cümle:**

> "Arayüzde her ekran aynı düzeni izler: bir başlık, bir araç çubuğu ve bir kart içinde tablo. Bir ekranı öğrenen kullanıcı diğerlerini de rahatça kullanır."
