# KariyerPusulasi

C# Windows Forms, .NET 10, EF Core ve SQLite ile adım adım geliştirilen öğrenci kariyer otomasyonu.

## Mevcut durum

Bağımsız çözüm ve proje referansları oluşturuldu. Domain dış bağımlılık taşımaz; Application Domain'e, Infrastructure Application ve Domain'e, WinForms Application ve Infrastructure'a bağlıdır. WinForms bileşim köküdür; iş kuralları forma yazılmaz.

Kategori için ad doğrulaması, ekleme/listeleme, Türkçe harfleri dikkate alan tekrar engeli, EF Core migration ve SQLite dosyasında kalıcı saklama örneği vardır. WinForms ekranı bu bağlantıyı gösterir. Diğer varlıklar, tam CRUD, filtreleme, favoriler, başvuru takibi ve DevExpress ekranları henüz uygulanmadı.

Bu bir öğrenme projesidir; tamamlanmış kariyer ürünü değildir. AI katkısı [AI_KATKISI.md](AI_KATKISI.md) içinde açıkça kayıt altındadır.

## Çalıştırma

Windows x64, Visual Studio'nun .NET masaüstü geliştirme iş yükü veya komut satırı, .NET 10 SDK gereklidir. SDK `global.json` ile 10.0.405'e sabitlenir. Bilgisayarda yoksa PowerShell'de repo klasöründen yerel kurulum yapılabilir:

```powershell
.\scripts\Install-LocalSdk.ps1
dotnet --version
dotnet tool restore
dotnet restore KariyerPusulasi.sln --locked-mode
dotnet build KariyerPusulasi.sln -c Release --no-restore
dotnet test KariyerPusulasi.sln -c Release --no-build
dotnet run --project src/KariyerPusulasi.WinForms -c Release --no-build
```

Yerel kurulum `.sdk` klasörünü kullanır; sistem SDK'larına veya PATH'e dokunmaz. Kurulum betiği Microsoft sürüm listesindeki SHA512 değeriyle paketi doğrular. Arşiv `.local` altında tutulur; ikisi de Git dışındadır. `global.json` yerel SDK yolları için .NET 10+ host kullanır. Visual Studio yerel SDK'yı çözemiyorsa yukarıdaki CLI komutlarıyla çalışın; sistem kurulumunu değiştirmeden önce ayrıca karar verin.

Visual Studio'da `KariyerPusulasi.sln` açılır ve `KariyerPusulasi.WinForms` başlangıç projesi seçilir. Şu an DevExpress bağımlılığı yoktur; bu yüzden ilk örnek için DevExpress lisansı gerekmez.

Uygulama açılışta migration uygular. Veritabanı `%LOCALAPPDATA%\KariyerPusulasi\kariyer.db` dosyasındadır ve Git'e alınmaz. Kategori ekleyip pencereyi kapatıp açarak kalıcılığı deneyebilirsiniz. Staj/Burs/İş/Eğitim otomatik eklenmez; bu sonraki aşamaya bırakılmıştır. Testler ayrı geçici klasörlerde sentetik veriler kullanır ve bu klasörleri temizler.

## Belgeler

- [Mimari, modeller, ilişkiler ve doğrulamalar](docs/MIMARI.md)
- [Birlikte geliştirme ve DevExpress / ML.NET / PDF / ER-UML planı](docs/YOL_HARITASI.md)
- [Kurulum kontrolü](docs/KURULUM.md)
- [Derlemeler, testler ve düzeltmeler](docs/ASAMALAR.md)
- [AI ve öğrenci katkıları](AI_KATKISI.md)

## Güvenlik

Veritabanları, yerel ayarlar, SDK, derleme çıktıları, anahtarlar ve lisanslar Git dışında tutulur. Örneklerde gerçek öğrenci verisi kullanılmaz. DevExpress lisansı veya kimlik bilgileri hiçbir zaman depoya kopyalanmaz. Yeni bir dosyayı eklemeden önce içeriği gözden geçirin; .gitignore tek başına gizli bilgi denetimi değildir.
