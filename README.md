# KariyerPusulasi

C# Windows Forms, DevExpress 26.2, .NET 10, EF Core ve SQLite ile yerel öğrenci kariyer ve başvuru takibi. İstenen masaüstü kapsamı uygulanmıştır. Bu bir öğrenme projesidir; kurumlara otomatik başvuru göndermez.

## Hazır özellikler

- Kategori, Öğrenci ve Fırsat için ekleme, listeleme, düzenleme ve silme.
- Staj, Burs, İş ve Eğitim başlangıç kategorileri; kurum, şehir, açıklama, son başvuru tarihi ve kaynak bağlantısı.
- Metin, kategori, kurum, şehir, tarih aralığı, aktif/geçmiş ve favori filtreleri; SQL sayfalama.
- Öğrenciye özel favoriler, tekrar kayıt engeli, başvuru durumu/tarihi/notları ve takip kaydı silme.
- Eski ekranın yeni veriyi ezmesini önleyen sürüm kontrolü; bağlı kayıtları koruyan FK Restrict.
- ML.NET içerik önerileri, açıklamalı 0–100 uyum puanı ve seçilebilir kural tabanlı referans yöntem.
- Filtreli fırsatlar ve seçili öğrencinin başvuruları için A4 yatay PDF raporları.
- Ayrı demo veritabanı, gerçek SQLite testleri ve Windows/PDF testleri.

![Fırsat ekranı — yalnızca hayali demo verileri](docs/images/ana-ekran.png)

## Çalıştırma

Bu bilgisayarda **Baslat.cmd** normal uygulamayı, **Demo.cmd** örnek kayıtlı uygulamayı açar. Ana ekrandaki **Demo aç** düğmesi de ayrı demo veritabanını kullanır. İlk normal açılışta öğrenci/fırsat listeleri boştur; dört kategori hazırdır.

Gereksinimler: Windows x64, .NET 10.0.405 SDK ve DevExpress 26.2 WinForms kurulumu. Visual Studio'da .NET masaüstü geliştirme iş yükü gerekir. `KariyerPusulasi.sln` açılır; `KariyerPusulasi.WinForms` başlangıç projesi seçilir.

```powershell
# SDK bu makinede projeye özel kuruldu. Başka makinede yoksa:
.\scripts\Install-LocalSdk.ps1

dotnet --version
dotnet tool restore
dotnet restore KariyerPusulasi.sln --locked-mode
dotnet build KariyerPusulasi.sln -c Release --no-restore
dotnet test KariyerPusulasi.sln -c Release --no-build
dotnet run --project src/KariyerPusulasi.WinForms -c Release --no-build
# Ayrı, hayali verilerle:
dotnet run --project src/KariyerPusulasi.WinForms -c Release --no-build -- --demo
```

SDK `.sdk` klasöründedir. `global.json` yalnızca bu projede 10.0.405'i seçer; sistem PATH'i ve mevcut sistem SDK'sı değiştirilmez. Kurulum betiği Microsoft SHA512 değerini doğrular ve tamamlanan kurulumu geçici klasörden taşır. Aynı makinede yeniden kurmak gerekmez.

DevExpress DLL'leri varsayılan olarak `C:\Program Files\DevExpress 26.2\Components\Bin\NetCore` konumundan referans alınır. Başka konum için `dotnet build -p:DevExpressRoot='D:\yerel\NetCore'` kullanılabilir. DLL ve lisans dosyaları repoda yoktur.

Bu bilgisayarda **DevExpress 26.2.3 deneme sürümü** kullanılır; kullanıcı bu tercihi açıkça kabul etti. Çalışma zamanı bildirimi 24 Ocak 2027 bitişini gösterdi. PDF'de üreticinin değerlendirme filigranı korunur. Süre sonrasında uygun lisans gerekir; lisanslı dağıtım paketi hazırlanmamıştır. Deneme bildirimi Windows testini bekletirse standart Close düğmesiyle kapatılmalıdır. CI için DevExpress kurulumu ayrıca gereklidir; backend test projesi DevExpress olmadan çalışır.

## Kullanım

1. Öğrenciler sekmesinden öğrenci ekleyin; bölüm, ilgi alanları ve şehir tercihini doldurun. Üstten aktif öğrenciyi seçin.
2. Fırsatlar sekmesinde ilan ekleyin. `Uzaktan` şehir değeri önerilerde uzaktan uyumu olarak kullanılır. Demo `example.org` bağlantıları gerçek ilan değildir.
3. Üst filtreleri seçip **Uygula** düğmesine basın. Grid araması ve kolon filtreleri yalnızca yüklenen sayfada çalışır. **Filtreli sonuçları PDF yap**, uygulanan üst filtrelerin tüm sonuçlarını aktarır; grid içi geçici filtreleri kullanmaz. Rapor sınırı 10000 kayıttır.
4. Favoriye ekleyin veya **Başvuru takibi başlat** seçin. Gerçek başvuruyu kaynak sitede ayrıca tamamlayın; uygulama başvuru göndermez veya iptal etmez.
5. Başvurular sekmesinde durum, tarih ve notları düzenleyin. Hazırlanıyor → Başvuruldu → Görüşme/Kabul/Ret ve geri çekilme desteklenir. Son durumlardan geriye geçiş yapılmaz; aynı durumda tarih/not düzeltilebilir.
6. Öneriler sekmesinde yöntem seçip **Önerileri getir** düğmesine basın. Puan kabul olasılığı değildir. [Yöntem ve ölçüm](docs/ONERILER.md).

Silme işlemi onay ister. Bağlı kayıt varsa önce bağlantıları kaldırın; favori ve başvurular sessizce silinmez. Sürüm çakışması mesajında listeyi yenileyin.

## Veri ve kapsam sınırları

- Normal veri `%LOCALAPPDATA%\KariyerPusulasi\kariyer.db`, demo aynı klasörde ayrı `demo.db` dosyasındadır. Migration açılışta uygulanır; eski Kategori örneği korunur.
- SQLite şifrelenmez. Tek Windows hesabında yerel kullanım hedeflenir; login/rol, paylaşımlı sunucu ve bulut senkronizasyonu yoktur. Dosya erişimi Windows hesabı/izinlerine bağlıdır.
- Yedek için tüm uygulama pencerelerini kapatıp veritabanını güvenli bir yerel klasöre kopyalayın. Geri yükleme öncesi mevcut dosyayı ayrıca saklayın.
- Veritabanı, raporlar, anahtar/parola, lisans, yerel SDK ve derleme çıktıları Git dışındadır. Ekran görüntüleri hayali demo verisidir. Başvuru notları PDF'ye dahil olabilir; paylaşmadan önce inceleyin.
- Öneriler yerelde hesaplanır; öğrenci profili dış servise gönderilmez. Web'den otomatik ilan toplama yapılmaz. Kaynak bağlantısı yalnızca kullanıcı **Kaynağı aç** dediğinde tarayıcıda açılır.

## Mimari ve doğrulama

Domain varlık ve kuralları, Application kullanım senaryoları/arayüzleri, Infrastructure EF Core–SQLite ve ML.NET uygulamalarını içerir. WinForms bileşim köküdür. Her kullanım senaryosu ayrı bir oturum açar ve tek SaveChanges işlemiyle kaydeder.

**41 test geçti:** 36 backend/öneri + 5 Windows/PDF. Release derlemesi ve model/migration uyumu doğrulandı. Testler CRUD, tekrar kayıt, FK, durum geçişi, concurrency, Türkçe filtreler, eski sürümden yükseltme, kalıcılık, formun Kaydet düğmesi, uzun metin/tam URL, Türkçe PDF, A4 yatay ve çoklu sayfaları kapsar.

## Belgeler ve katkı

- [Mimari, alanlar ve doğrulamalar](docs/MIMARI.md)
- [ER/UML, sıra ve durum diyagramları](docs/DIYAGRAMLAR.md)
- [Kurulum ve deneme sürümü durumu](docs/KURULUM.md)
- [Tamamlanan kapsam ve olası sonraki işler](docs/YOL_HARITASI.md)
- [Öneri motoru ve sınırlamalar](docs/ONERILER.md)
- [Gerçek aşamalar, testler ve düzeltmeler](docs/ASAMALAR.md)
- [AI ve öğrenci katkıları](AI_KATKISI.md)

Kapsam ve teknoloji kararları kullanıcıya aittir. Kalan kapsamın tamamlanması istendikten sonra uygulama kodu, testler ve belgeler OpenAI Codex tarafından oluşturulmuştur. Projenin öğrenci tarafından tek başına yazıldığı iddia edilmez; öğrenci kod incelemesi henüz tamamlanmamıştır.
