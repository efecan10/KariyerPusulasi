# Mimari ve veri modeli taslağı

Bu belge hedeftir. Şu an yalnızca Kategori, ekleme/listeleme servisi ve SQLite bağlantısı uygulanmıştır. Diğer modeller, CRUD ve filtreler henüz yazılmadı.

## Katmanlar

```mermaid
flowchart LR
    WinForms --> Application
    WinForms --> Infrastructure
    Infrastructure --> Application
    Infrastructure --> Domain
    Application --> Domain
```

Domain varlıkları ve değişmez kuralları içerir; EF veya UI bilmez. Application kullanım senaryolarını ve depo arayüzlerini tanımlar. Infrastructure EF Core, migration ve SQLite uygulamasını sağlar. WinForms servisleri oluşturur, kullanıcı girdisini alır ve anlaşılır sonuç gösterir. UI kontrolleri iş mantığına taşınmaz; DbContext form ömrü boyunca açık tutulmaz.

## İlişkiler

```mermaid
erDiagram
    Kategori ||--o{ Firsat : siniflandirir
    Ogrenci ||--o{ Favori : kaydeder
    Firsat ||--o{ Favori : secilir
    Ogrenci ||--o{ BasvuruTakibi : basvurur
    Firsat ||--o{ BasvuruTakibi : izlenir
```

| Varlık | Alanlar ve kurallar | İlişki / tekrar engeli |
|---|---|---|
| Öğrenci (plan) | Guid Id, ad soyad (1–100), öğrenci numarası (1–30), isteğe bağlı e-posta (en çok 254; doluysa biçim kontrolü), bölüm (1–100), sınıf (1–6). Numara trim edilir; kurum kapsamı tek üniversite olarak başlangıç varsayımıdır. Gerçek veri testlerde kullanılmaz. | Normalize öğrenci numarasına unique indeks. Çok üniversite desteğinde kurum + numara birlikte benzersiz olmalı. Favoriler ve başvuru kayıtları 1:N. |
| Kategori (örnek hazır) | Guid Id, Ad (trim sonrası 1–50), NormalizeAd. İleride Staj, Burs, İş, Eğitim başlangıç verileri migration ile eklenecek. Şu an otomatik başlangıç verisi yok. Türkçe i/ı/İ/I eşdeğer kabul edilir; diğer aksanlar korunur. | NormalizeAd unique; kategori 1:N fırsat. |
| Fırsat (plan) | Guid Id, KategoriId, başlık (1–150), kurum (1–150), şehir (1–100; uzaktan için açık bir seçenek), açıklama (1–5000), son başvuru tarihi (DateOnly), kaynak bağlantısı (mutlak HTTP/HTTPS, en çok 2048). Yeni kayıtta geçmiş tarih reddedilir; eski kayıtlar tarih geçti diye okunamaz hale getirilmez. Güncellemede tarih değişirse geçmiş tarih kuralı yeniden uygulanır. | Geçerli kategori FK zorunlu. Kaynak URL normalleştirme ve tekrar kuralını birlikte netleştireceğiz: host küçük harf, fragment atma; path/query korunmalı. Aynı kaynağın yeniden eklenmesi unique anahtarla engellenecek. Başlık tek başına benzersiz değildir. |
| Favori (plan) | Guid Id, OgrenciId, FirsatId, eklenme zamanı (UTC). | İki FK zorunlu; (OgrenciId, FirsatId) unique. Ön sorgu kullanıcıya hızlı geri bildirim verir; veritabanı indeksi yarış durumunu engeller. |
| BaşvuruTakibi (plan) | Guid Id, OgrenciId, FirsatId, durum enum'u (Hazırlanıyor, Başvuruldu, Görüşme, Kabul, Ret, GeriÇekildi), isteğe bağlı başvuru tarihi, not (en çok 2000), güncelleme zamanı (UTC). Gelecekteki başvuru tarihi reddedilir; durum geçişlerini öğrenciyle birlikte tanımlayacağız. | (OgrenciId, FirsatId) unique; aynı başvurunun durumu güncellenir. Durum geçmişi gerekirse sonradan ayrı tablo eklenir. |

Kategori silme, bağlı fırsat varsa Restrict ile engellenecek. Öğrenci ve fırsat silme, favori/başvuru bağı varsa ilk sürümde Restrict ile engellenecek; kullanıcıya bağımlılıklar açıklanacak. Kişisel veri silme süreci ileride ayrı, açık bir kullanım senaryosu olarak tasarlanacak. Gizli cascade ile başvuru geçmişi kaybedilmeyecek.

## Doğrulama ve sorgular

UI hızlı geri bildirim verir; Domain zorunlu alan/uzunluk/biçim kurallarını uygular; Application ilişkili kaydın varlığı ve iş akışını denetler. Veritabanı NOT NULL, CHECK, FK ve unique indekslerle son güvenceyi sağlar. SQLite uzunluk sınırını HasMaxLength ile uygulamaz; Kategori için gerçek CHECK eklendi. NormalizeAd uygulama tarafından üretilir; dışarıdan keyfi SQL yazma desteklenen bir kullanım değildir.

Fırsat CRUD kullanım senaryoları ayrı servis metotları olacak. Listelemede kategori, kurum, şehir, son tarih, aktif/süresi geçmiş ve metin araması birlikte uygulanacak; sabit sıralama ve sayfalama kullanılacak. SQLite Türkçe büyük/küçük harf araması sınırlı olduğundan arama normalleştirme alanları ve Türkçe testler birlikte yazılacak. Ekleme/güncelleme tek SaveChanges işlemiyle atomik olacak. Eşzamanlı güncellemelerde kayıp değişiklikleri engellemek için uygulama tarafından üretilen sürüm alanı planlanacak; SQLite rowversion üretmez.

## Örneğin çalışma yolu

`KategoriForm → KategoriServisi → IKategoriDeposu → SqliteKategoriDeposu → KariyerDbContext → SQLite`.

Her işlem yeni DbContext açıp kapatır. Kaydetme sırasında unique ihlali Application'daki TekrarKayitException'a çevrilir. Listeler AsNoTracking ile okunur. Açılışta Migrate uygulanır; EnsureCreated kullanılmaz. Migration kaynak kodu repodadır, gerçek veritabanı değildir. Varsayılan dosya `%LOCALAPPDATA%\KariyerPusulasi\kariyer.db` konumundadır. SQLite dosyası bu örnekte şifrelenmez; Windows hesabı/dosya izinleriyle korunur. Gerçek öğrenci verisi kullanımından önce erişim ve yedekleme tasarımı tamamlanmalı.

## Başvuru kaynakları

- [Microsoft EF Core SQLite sağlayıcısı](https://learn.microsoft.com/en-us/ef/core/providers/sqlite)
- [SQLite sağlayıcı sınırlamaları](https://learn.microsoft.com/en-us/ef/core/providers/sqlite/limitations)
- [.NET global.json ve yerel SDK yolları](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json)
