# KariyerPusulasi · Öğrenci

**Proje sunumu:** [PowerPoint indir](docs/sunum/KariyerPusulasi-Proje-Sunumu.pptx) · [PDF görüntüle](docs/sunum/KariyerPusulasi-Proje-Sunumu.pdf) · [İçerik ve kullanım](docs/sunum/README.md)

24 slayt: amaç ve kapsam, katmanlar, NTP kavramları, UML/ER diyagramları, öğrenci/yönetim ekranları, yerel AI, PDF raporlama ve doğrulama. Depo kullanıcı isteğiyle herkese açıktır.

C# Windows Forms, DevExpress 26.2, .NET 10, EF Core ve SQLite ile öğrencilerin fırsat keşfettiği masaüstü uygulaması. **1.1 sürümünün varsayılan ekranı öğrenci portalıdır.** Önceki kayıt yönetimi ayrı bir yerel girişe taşınmıştır.

## Öğrenci deneyimi

- **Keşfet:** geniş arama alanı, Staj/Burs/İş/Eğitim kısayolları, fırsat kartları ve açılabilir ayrıntılı filtreler.
- **Fırsat ayrıntısı:** açıklama, kurum, şehir, son tarih, kaynak, kaydetme ve başvuru takibi. Kaynakta başvur tarayıcıyı açar; kuruma form göndermez.
- **Öğrenci hesabı:** kayıt/giriş, parola değiştirme ve çıkış. Açık parola saklanmaz; Microsoft Identity parola özeti kullanılır.
- **Favorilerim / Başvurularım:** oturum sahibine ait kayıtlar, durum/tarih/not düzenleme ve kaldırma.
- **Bana Özel:** bölüm, ilgi alanları ve şehir tercihine göre yerel ML.NET önerileri. Puan kabul olasılığı değildir.
- **Pusula AI — Kariyer Danışmanı:** yerel Ollama ile akış halinde sohbet, model seçimi, durdurma, isteğe bağlı profil ve fırsat bağlamı.
- Fırsat ve başvuru listelerini A4 yatay PDF olarak kaydetme; SQLite'ta kalıcı veri, tekrar/FK/sürüm kontrolleri.



## Çalıştırma

**Baslat.cmd** öğrenci uygulamasını, **Demo.cmd** ayrı veritabanındaki hayali kayıtlarla öğrenci demosunu açar. EXE doğrudan açıldığında misafir olarak keşfetme ekranı gelir. Giriş/kayıt sağ üsttedir. Demo örnek öğrenci oturumuyla açılır; normal veriyi değiştirmez.

**Yonetim.cmd** yerel katalog bakım ekranıdır. Öğrenci arayüzünde başka öğrenci listesi, aktif öğrenci seçici veya fırsat düzenleme düğmesi bulunmaz. Katalogdaki fırsatlar yerel olarak yönetilir; web'den otomatik ilan çekilmez. Demo bağlantıları example.org adresleridir ve gerçek ilan olarak sunulmaz.

Gereksinimler: Windows x64, .NET 10.0.405 SDK, DevExpress 26.2 WinForms kurulumu. Visual Studio'da .NET masaüstü geliştirme iş yükü gerekir; KariyerPusulasi.sln açılıp WinForms projesi başlangıç projesi seçilebilir.

```powershell
# SDK bu makinede projeye özel kuruldu. Başka makinede yoksa:
.\scripts\Install-LocalSdk.ps1
dotnet tool restore
dotnet restore KariyerPusulasi.sln --locked-mode
dotnet build KariyerPusulasi.sln -c Release --no-restore
dotnet test KariyerPusulasi.sln -c Release --no-build
dotnet run --project src/KariyerPusulasi.WinForms -c Release --no-build
# Ayrı hayali verilerle:
dotnet run --project src/KariyerPusulasi.WinForms -c Release --no-build -- --demo
# Yerel katalog bakımı:
dotnet run --project src/KariyerPusulasi.WinForms -c Release --no-build -- --yonetim
```

SDK .sdk altında tutulur; global.json yalnızca bu projede 10.0.405'i seçer. Sistem PATH'i ve mevcut SDK kurulumu değiştirilmez. Yerel kurulum resmi Microsoft SHA512 değerini doğrular; aynı makinede tekrar kurmak gerekmez.

DevExpress referansları varsayılan olarak `C:\Program Files\DevExpress 26.2\Components\Bin\NetCore` konumundadır. Başka konumda `dotnet build -p:DevExpressRoot='D:\yerel\NetCore'` kullanılabilir. DLL ve lisans dosyaları repoda yoktur. Bu makinede kullanıcının kabul ettiği **26.2.3 deneme sürümü** vardır; bildirimi 24 Ocak 2027 bitişini gösterdi. PDF değerlendirme filigranı korunur. Test sırasında About bildirimi açılırsa standart Close düğmesiyle kapatılır; lisans davranışı değiştirilmez.

## Kullanım

1. Keşfet'te pozisyon, beceri veya kurum ara. Şehir/kurum/tarih alanları Filtreler düğmesinin altındadır. Öğrenci ekranında sayfa başına 12 kart gösterilir.
2. Fırsatı incele ile ayrıntıya ulaş. Kaydet ve Takibe al için hesabınla giriş yap veya hesap oluştur.
3. Başvurularım'da durum, tarih ve notlarını düzenle. Hazırlanıyor → Başvuruldu → Görüşme/Kabul/Ret ve geri çekilme desteklenir. Uygulama kurum sitesindeki başvuruyu göndermez veya iptal etmez.
4. Profilim'de bölüm, ilgi alanı ve şehir tercihlerini güncelle. Eski yönetim sürümündeki öğrenci kaydı otomatik parola hesabına dönüştürülmez; başka bir öğrencinin kimliği sahiplenilmez.
5. Pusula AI'da kariyer planı, özgeçmiş, görüşme hazırlığı veya bir fırsatı değerlendirme hakkında soru sor. Fırsat ayrıntısındaki Pusula AI'a sor o ilanı bağlama ekler.
6. Listeyi PDF kaydet, uygulanan katalog filtresinin tüm sonuçlarını (en çok 10000); Başvurularım PDF düğmesi kendi başvurularını dışa aktarır.

## Pusula AI ve Ollama

Ollama `http://127.0.0.1:11434` adresinde kullanılır. Bu bilgisayarda kurulu `qwen3:4b-instruct-2507-q4_K_M` varsayılandır; `qwen2.5:3b` de seçilebilir. Model indirme veya cloud model çağrısı yapılmaz. Ollama kapalıysa arayüz bunu bildirir; diğer kariyer işlevleri çalışır.

Profilimle kişiselleştir başlangıçta kapalıdır. Açıldığında yalnızca bölüm, sınıf, ilgi alanı ve şehir bağlama girer; ad, öğrenci numarası, e-posta veya parola eklenmez. Sohbet yalnızca bellektedir; yeni sohbet/çıkış/uygulama kapanışıyla temizlenir. Yanıtlar yapay zekâ üretimidir; güncel ilan bilgilerini kaynağından doğrula.



## Veri ve kapsam

Normal veri `%LOCALAPPDATA%\KariyerPusulasi\kariyer.db`, demo ayrı demo.db dosyasındadır. Migration açılışta uygulanır; eski kayıtlar korunur. Yedeklemek için tüm pencereleri kapatıp veritabanını güvenli yerel konuma kopyalayın; geri yüklemeden önce mevcut dosyayı ayrıca saklayın.

SQLite şifrelenmez. Öğrenci hesabı parola özetiyle doğrulanır; beş hatalı giriş 15 dakika kilit oluşturur. Öğrenci işlemleri oturum sahibiyle sınırlandırılır. Bu, tek Windows hesabında yerel uygulamadır; dosya erişimi ve Yonetim.cmd işletim sistemi izinlerine bağlıdır. Yönetim girişi bir sunucu yetkilendirmesi değildir; paylaşımlı bilgisayar/internet servisi için ayrı yönetici ve sunucu yetkilendirmesi gerekir.

Veritabanı, raporlar, anahtar/parola, lisans, SDK ve derleme çıktıları Git dışındadır. Ekran görüntüleri hayali demo verisidir. Başvuru notları PDF'ye girebilir; paylaşmadan önce inceleyin. ML.NET ve Ollama bu bilgisayarda çalışır; uygulama üçüncü taraf bir AI servisine profil göndermez.

## Doğrulama ve belgeler

**54 test geçti:** 45 backend/öneri/hesap/Ollama + 9 Windows/PDF. Testler mevcut CRUD/FK/concurrency/migration/PDF kurallarına ek olarak parola/kilit/çıkış, hesap sahipliği, öğrenci kart araması ve favorileri, Pusula AI yanıtının ekranda akmasını kapsar. Kurulu Qwen3 ile gerçek bir genel staj sorusuna Türkçe yanıt da alındı; kullanıcı bilgisi gönderilmedi.

- [Mimari ve doğrulamalar](docs/MIMARI.md)
- [ER/UML ve durum diyagramları](docs/DIYAGRAMLAR.md)
- [Kurulum ve deneme sürümü](docs/KURULUM.md)
- [Kapsam ve sonraki işler](docs/YOL_HARITASI.md)
- [ML.NET öneri yöntemi](docs/ONERILER.md)
- [Gerçek aşamalar, testler ve düzeltmeler](docs/ASAMALAR.md)
- [AI ve öğrenci katkıları](AI_KATKISI.md)

Kapsam, teknoloji ve öğrenci odaklı yön kullanıcı tarafından belirlenmiştir. Uygulama kodu, testler ve belgeler OpenAI Codex katkısıyla üretilmiştir. Öğrencinin tek başına yazdığı iddia edilmez; öğrenci kod incelemesi henüz tamamlanmamıştır.

Normal kataloğa örnek fırsat ekleme: `OrnekleriEkle.cmd` her kategoriden ikişer olmak üzere 8 hayali fırsat ekler. Öğrenci/hesap oluşturmaz ve mevcut kayıtları değiştirmez. Kaynak bağlantısına göre tekrarları atlar. Kartta “Örnek fırsat”, açıklamada “Gerçek ilan değildir” gösterilir. Bu bilgisayarın normal kataloğuna kullanıcı isteğiyle eklendi. Yayınlanmış EXE'de `--ornekleri-ekle`, yalnızca hazırlayıp çıkmak için ayrıca `--hazirla-ve-cik` kullanılabilir.

## Ayrı yönetim uygulaması (1.2)

KariyerPusulasi.Yonetim.exe doğrudan Yönetim Paneli'ni açar. Genel Bakış ekranı toplam/aktif fırsat, öğrenci ve kategori sayılarını gösterir. Sol menüden Fırsatlar, Öğrenciler, Kategoriler, Favoriler, Başvurular ve Öneriler açılır. Yeni fırsat/kategori/öğrenci ve tekrarları atlayan örnek fırsat ekleme kısayolları bulunur. CRUD ve PDF işlemleri mevcut servisleri kullanır. Normal mod öğrenci uygulamasıyla aynı kariyer.db dosyasını, --demo ayrı demo.db dosyasını kullanır. Öğrenci ekranında yeniden keşfetme/yenileme güncel kataloğu okur.

Kaynak üzerinden: `dotnet run --project src/KariyerPusulasi.Yonetim -c Release`.
Yönetim, Windows dosya izinlerine dayanan yerel bakım aracıdır. Ayrı bir yönetici parolası, sunucu rolü veya uzaktan yönetim sistemi eklenmedi.
