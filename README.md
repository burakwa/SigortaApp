# SigortaApp

Sigorta acenteleri için geliştirilen, modern ve minimal arayüzlü bir **sağlık sigortası yönetim masaüstü uygulaması**. Müşteri, poliçe, hasar ve ürün tanımlarını tek bir yerden yönetmeyi amaçlar.

> 🚧 Proje aktif geliştirme aşamasındadır.

## Özellikler

- **Kullanıcı girişi:** rol tabanlı (Yönetici / Personel) oturum açma, parola değiştirme
- **Müşteri yönetimi:** ekleme, düzenleme, silme (soft delete) ve arama
- **Poliçe yönetimi:** teklif → poliçe tanzimi, düzenleme, zeyilname (ara dönem değişiklikleri), iptal (kısa dönem prim ve iade hesabı) ve durum takibi
- **Aile bireyleri / bağımlılar:** poliçe altında tanımlama
- **Tarife ve vergi parametreleri:** yaş/grup bazlı tarife, vergi ve kısa dönem oranları
- **Anlaşmalı kurumlar:** hastane, tıp merkezi, poliklinik, laboratuvar, görüntüleme merkezi ve eczane yönetimi; indirim oranı, sözleşme tarihleri, aktif/pasif durum
- **Provizyon / ön onay:** poliçe ve teminat seçimiyle ön onay talebi; teminat limiti, bekleme süresi ve kurum uygunluğu kontrolü; onaylama, reddetme ve kullanılan limit takibi
- **Sağlık beyanı ve risk değerlendirmesi:** boy, kilo, VKİ hesabı; sigara, kronik hastalık ve aile geçmişine göre risk puanı ve seviyesi
- **Hatırlatmalar:** yaklaşan poliçe yenilemeleri, taksit vadeleri ve provizyon bildirimleri; ayarlanabilir hatırlatma günü ve poliçeye hızlı erişim
- **Teminat bazlı hasar takibi:** hasar kaydı teminata bağlanır; limit, bekleme süresi ve poliçe dönemi kontrol edilir
- **Taksitli ödeme takibi:** poliçe priminden otomatik taksit planı, tahsilat ve tahsilatı geri alma
- **Raporlar:** prim, tahsilat, hasar özet kartları; ürün bazında performans tablosu ve CSV dışa aktarma
- **Kullanıcı yönetimi:** yalnızca yöneticiler kullanıcı ekleyebilir, düzenleyebilir, silebilir
- **Müşteri geçmişi:** müşterinin tüm poliçeleri ve hasarları özet kartlarıyla
- **Ürün ve teminat tanımları:** limit, katılım payı, bekleme süresi, istisnalar
- **Ana sayfa:** özet göstergeler ve yaklaşan yenileme takibi

## Yol haritası

- Gelişmiş arama ve filtreleme
- Rapor grafikleri ve Excel (XLSX) dışa aktarma
- Otomatik yenileme teklifi oluşturma

## Teknolojiler

- C# / .NET 10 (Windows Forms)
- Entity Framework Core 8 (migrations)
- SQLite

## Çalıştırma

```bash
git clone https://github.com/burakwa/SigortaApp
cd SigortaApp
dotnet run
```

Veritabanı ilk açılışta `%LocalAppData%\SigortaApp\sigorta.db` konumunda otomatik oluşturulur ve örnek verilerle doldurulur.

Varsayılan yönetici hesabı: `admin` / `admin123`


## Tasarım

Arayüz, sigorta acentesinin gün boyu açık tuttuğu bir araca yakışacak şekilde **sakin, ferah ve okunaklı** olacak biçimde tasarlandı. Amaç, yoğun veri girişi sırasında göz yormayan, dikkat dağıtmayan bir ekran sunmak.

### İlkeler

- **Minimal:** Gereksiz süs yok. Her ekranda bir başlık, bir araç çubuğu ve bir tablo kartı bulunur.
- **Tutarlı:** Tüm ekranlar aynı yerleşimi ve aynı bileşenleri kullanır, bir ekranı öğrenen diğerlerini de bilir.
- **Ferah:** Geniş satır yüksekliği, yuvarlatılmış köşeler ve bol boşluk.
- **Anlamlı renk:** Renk yalnızca bilgi taşıdığı yerde kullanılır (durum, uyarı, vurgu).

### Renk paleti

| Rol | Renk | Kullanım |
|---|---|---|
| Birincil | `#2563EB` (mavi) | Ana butonlar, aktif menü, vurgular |
| Menü zemini | `#FFFFFF` (beyaz) | Sol menü; aktif öğe `#EEF2FF` |
| Sayfa zemini | `#F5F6F8` | Sayfa arka planı |
| Kart | `#FFFFFF` | Tablolar, özet kartları, formlar |
| Metin | `#111827` / `#64748B` | Ana metin / soluk metin |
| Başarı | `#16A34A` | Aktif, ödendi, onaylandı, geçerli |
| Uyarı | `#D97706` | Beklemede, süresi dolmuş, yaklaşan vade |
| Tehlike | `#DC2626` | İptal, reddedildi, silme |

### Yerleşim

- **Sol menü:** İkonlu, yuvarlatılmış butonlar. Aktif sayfa açık mavi zemin (`#EEF2FF`) ve vurgulu ikonla gösterilir. "Tanımlar" gibi başlıklarla gruplanır.
- **İçerik alanı:** Başlık ve açıklama, arama kutusu ve işlem butonları, ardından yuvarlak köşeli beyaz bir kartın içinde tablo.
- **Formlar:** Sabit boyutlu diyalog pencereleri, alanlar üstte etiketli, doğrulama hatası altta kırmızı yazıyla gösterilir.

### Bileşenler

Windows Forms'un varsayılan görünümü yerine, GDI+ ile çizilen küçük bir bileşen kütüphanesi kullanılır:

- `KartPanel`: yuvarlatılmış köşeli, ince çerçeveli kart
- `YuvarlakButon`: üç stil (birincil, ikincil, tehlike), hover ve basılı durumları
- `AramaKutusu`: büyüteç ikonlu arama alanı
- `MenuButonu`: ikonlu ve aktif durumlu sol menü öğesi
- `OzetKarti`: başlık, büyük değer ve alt not içeren gösterge kartı

Tüm renkler ve fontlar tek bir `Tema` sınıfında toplanmıştır. Tema değişikliği tek dosyadan yapılır.

### Tipografi ve ikonlar

- Yazı tipi **Segoe UI** (başlıklarda Semibold). Windows'ta hazır gelir, ekstra yükleme gerektirmez.
- Menü ikonları Windows'un kendi **Segoe MDL2 Assets** ikon fontundan gelir, görsel dosya kullanılmaz.

### Tablolar

Satır yüksekliği geniş, ızgara çizgileri yalnızca yatay ve çok hafiftir. Başlıklar büyük harfli ve soluk renklidir. Durum sütunları renkle ayrılır ve seçili satır açık mavi (`#EFF6FF`) ile vurgulanır.