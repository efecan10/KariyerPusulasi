# Uygulanan mimari ve veri modeli

Domain varlık ve değişmez kuralları içerir. Application servisleri, DTO'ları ve oturum/öneri arayüzlerini tanımlar. Infrastructure EF Core, SQLite ve ML.NET uygulamasıdır. WinForms bileşim kökü, DevExpress ekranları ve PDF sunumudur. Domain EF/UI bilmez.

```mermaid
flowchart LR
    WinForms --> Application
    WinForms --> Infrastructure
    Application --> Domain
    Infrastructure --> Application
    Infrastructure --> Domain
```

IKariyerOturumuFabrikasi her kullanım senaryosuna yeni oturum/DbContext verir. Düzenlenecek kayıtlar izlenir; listeler AsNoTracking kullanır. Domain metodu ardından tek KaydetAsync çağrılır, sonra context kapanır. İlk örnekteki dar Kategori deposu bu yapıyla değiştirilmiştir.

## Alanlar ve ilişkiler

Altı ayrı tablo vardır; TPH kullanılmaz. İlk beş iş modeline OgrenciHesaplari eklendi. Her varlık Kayit tabanından Guid Id ve Guid Surum alır. UI'nın gönderdiği sürüm önce servis tarafından, okuma-yazma arasındaki yarış da EF concurrency token koşuluyla denetlenir.

| Varlık | Alanlar ve doğrulamalar | İlişki / benzersizlik |
|---|---|---|
| Kategori | Ad 1–50, NormalizeAd; trim, Unicode FormC. Türkçe i/ı/İ/I aynı kabul edilir; diğer aksanlar korunur. | NormalizeAd unique. Kategori 1:N Fırsat. Staj/Burs/İş/Eğitim migration'da yoksa eklenir. |
| Öğrenci | OgrenciNo 1–30; AdSoyad/Bolum 1–100; Sinif 1–6; isteğe bağlı Eposta en çok 254 ve biçim kontrolü; IlgiAlanlari en çok 1000; TercihSehir en çok 100. | NormalizeOgrenciNo unique; tek kurum varsayımı. Öğrenci 1:N Favori/BaşvuruTakibi. |
| Fırsat | KategoriId zorunlu; Baslik/Kurum 1–150; Sehir 1–100; Aciklama 1–5000; SonBasvuruTarihi DateOnly; KaynakBaglantisi 1–2048, mutlak HTTP/HTTPS, kullanıcı adı/parola içermez. | Kategori FK Restrict. Normalleştirilmiş URL unique. Host küçük harf, varsayılan port/fragment normalleştirilir; path/query harfleri korunur. |
| Favori | OgrenciId, FirsatId ve UTC eklenme zamanı. Hedef değiştirmek yerine kaldırılıp yeniden eklenir. | İki FK Restrict; (OgrenciId,FirsatId) unique. |
| BaşvuruTakibi | OgrenciId, FirsatId, Durum enum'u, nullable DateOnly BasvuruTarihi, Notlar en çok 2000, UTC güncellenme zamanı. | İki FK Restrict; (OgrenciId,FirsatId) unique. Aynı başvuru güncellenir. |

Yeni fırsatta geçmiş son tarih reddedilir. Süresi geçmiş kayıtlar okunur ve aynı tarihle düzenlenebilir; tarih değiştirilirse yeni tarih geçmiş olamaz. Süresi geçmiş fırsata yeni başvuru takibi başlatılamaz.

Başvuru Hazırlanıyor olarak başlar. Geçişler: Hazırlanıyor → Başvuruldu/GeriÇekildi; Başvuruldu → Görüşme/Kabul/Ret/GeriÇekildi; Görüşme → Kabul/Ret/GeriÇekildi. Son durumlarda yalnızca aynı durumda tarih/not düzenlenebilir. Başvuruldu/Görüşme/Kabul/Ret için tarih zorunlu; gelecekteki tarih reddedilir.

Domain güncelleme metotları tüm yeni değerleri doğruladıktan sonra alanları değiştirir. Hatalı giriş nesneyi yarım güncellemez. Set alanları private/protected'tır.

## SQLite ve sorgular

NOT NULL, uzunluk/sınıf/durum CHECK, FK ve unique indeksler migration kaynaklarındadır. SQLite HasMaxLength'i tek başına uygulamadığından CHECK eklenmiştir. Türkçe arama alanları uygulama tarafından üretilir; keyfi dış SQL yazımı desteklenmez.

Bağlı fırsatı olan kategori; bağlı favori/başvurusu olan öğrenci veya fırsat silinemez. Gizli cascade yoktur. Silme sürüm kontrolünden geçer. Unique ihlali TekrarKayitException, FK/Restrict ihlali BagliKayitException, eşzamanlı yazma EszamanlilikException olarak uygulamaya çevrilir.

Fırsat filtreleri SQL'de birlikte uygulanır; Count ve Skip/Take kullanılır. Sıralama son tarih, başlık ve Id'dir. Sayfa boyutu 1–200, UI'da 50'dir. Projeksiyon kategori adını ve seçili öğrencinin favori/başvuru bayraklarını içerir. ML.NET/kural motoru aktif ve henüz takibe alınmamış ilk 1000 adayı değerlendirir; hesaplama UI iş parçacığı dışında yapılır.

PDF, özel rapor DTO'larını DevExpress PrintingSystem ile aktarır. Teknik kimlikler, öğrenci numarası ve e-posta dışa verilmez; başvuru notları dahil olabilir. Boş sonuç/yanlış uzantı/yazma hatası bildirilir. Önce geçici dosya üretilir ve PDF imzası doğrulanır, sonra hedefe taşınır.

Normal dosya `%LOCALAPPDATA%\KariyerPusulasi\kariyer.db`, demo ayrı `demo.db` dosyasıdır. Migrate kullanılır; EnsureCreated kullanılmaz. Eski Kategori örneğinden yükseltme mevcut kayıtları korur. SQLite şifrelenmez; tek Windows hesabında yerel kullanım hedeflenir.

## Öğrenci oturumu ve Pusula AI

OgrenciHesabi: unique/FK OgrenciId, Identity ParolaOzeti, HataliGirisSayisi, nullable KilitBitisUtc ve Surum alanlarını içerir. Öğrenci ile 1:0..1 ilişkilidir. Kayıtta öğrenci/hesap tek transaction'da eklenir; beş yanlış giriş 15 dakika kilit oluşturur. Açık parola saklanmaz.

Program varsayılan olarak OgrenciAnaForm'u açar. Keşfet misafire açıktır; favori, başvuru ve profil işlemleri OgrenciHesapServisi'nin ürettiği OgrenciOturumu ile OgrenciPortalServisi üzerinden yürür. Öğrenci kimliği ekrandaki seçiciden alınmaz. Düzenleme/silmede kayıt sahibi doğrulanır. Eski AnaForm yalnızca --yonetim ile yerel katalog bakımı içindir; bu giriş sunucu yetkilendirmesi değildir ve Windows dosya izinlerinin yerini tutmaz.

IKariyerAsistani, OllamaKariyerAsistani tarafından uygulanır. Yalnızca loopback HTTP kullanılır; /api/tags modelleri listeler, /api/chat NDJSON yanıtını akıtır. Yalnızca message.content gösterilir; thinking alanı gösterilmez. Sohbet bellektedir; iptal ve sayfa değişiminde istek durdurulur. Profil bağlamı isteğe bağlıdır ve ad/numara/e-posta/parola içermez. Cloud modelleri elenir, otomatik model indirme yapılmaz. Pusula AI sohbeti ve ML.NET içerik sıralaması ayrı işlevlerdir.

Kaynaklar: [EF Core SQLite](https://learn.microsoft.com/en-us/ef/core/providers/sqlite), [SQLite sınırlamaları](https://learn.microsoft.com/en-us/ef/core/providers/sqlite/limitations), [DevExpress PDF](https://docs.devexpress.com/WindowsForms/DevExpress.XtraGrid.GridControl.ExportToPdf(System.String)).
