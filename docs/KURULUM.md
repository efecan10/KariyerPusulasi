# Başlangıç kurulum kontrolü

Kontrol tarihi: 29 Aralık 2026. Mevcut proje klasörleri değiştirilmedi; yeni çözüm ayrı KariyerPusulasi klasöründedir.

| Bileşen | Gözlenen durum |
|---|---|
| Visual Studio | Community 2026, 18.14.12504.191 Insiders; vswhere `-prerelease` ile bulundu; başlatılabilir ve kurulum tamamlanmış olarak bildirildi. |
| Masaüstü iş yükü | `Microsoft.VisualStudio.Workload.ManagedDesktop` vswhere sorgusuyla bulundu. IDE üzerinde tasarımcı kullanımı henüz test edilmedi. |
| .NET başlangıç durumu | Sistem SDK'sı 11.0.101; .NET 10.0.16 ve WindowsDesktop runtime mevcut; sistemde .NET 10 SDK yoktu. |
| Yerel .NET 10 | Kullanıcı tercihiyle proje altındaki `.sdk` klasörüne 10.0.405 kuruldu; SHA512 doğrulaması, SDK sürüm kontrolü ve Release derlemesi geçti. Sonuçlar ASAMALAR.md içinde tutulur. Sistem PATH'i veya mevcut SDK kurulumu değiştirilmez. |
| Git | 2.56.0.windows.1. Bu proje kendi `.git` klasörüne ve main dalına sahip. Commit kimliği yalnızca bu repoda GitHub kullanıcı adı ve GitHub noreply adresi kullanır; global Git ayarları değiştirilmedi. |
| GitHub | Bağlayıcı farklı hesaba bağlı olduğundan bilgisayarda zaten yetkilendirilmiş GitHub CLI üzerinden efecan10 kullanılır. Kullanıcı efecan10/KariyerPusulasi adlı yeni özel repo oluşturulmasını istedi. Kimlik bilgileri mevcut anahtar kasasından kullanılır ve repoya yazılmaz. |
| DevExpress | 26.2.3 WinForms/Printing yerel DLL referanslarıyla derlendi ve çalıştırıldı. About bildirimi deneme sürümü ve 24 Ocak 2027 bitişini gösterdi. Kullanıcı deneme sürümünü kabul etti. PDF'de değerlendirme filigranı vardır; lisans/bildirim davranışı değiştirilmedi, lisans dosyaları okunmadı/kopyalanmadı. |
| EF Core | Microsoft.EntityFrameworkCore.Sqlite ve Design 10.0.16; dotnet-ef 10.0.16 yerel araç bildiriminde sabitlenmiştir. Paket lock dosyaları sürüm kontrolündedir. |
| ML.NET | Microsoft.ML 6.0.0; yerel metin özellikleri ve kosinüs benzerliği. |
| Testler | 45 backend/öneri/hesap/Ollama + 8 Windows/PDF testi geçti. Windows test projesinde DevExpress yerel DLL'leri ve yalnızca test için PdfPig 0.1.16 gerekir. Backend projesi DevExpress bağımlılığı taşımaz. |

Yerel SDK edinme ve yol çözümlemesi için [Microsoft kurulum belgesi](https://learn.microsoft.com/en-us/dotnet/core/install/windows) ve [global.json belgesi](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json) esas alınmıştır. İlk SDK komutunda .NET'in standart ilk çalıştırma adımları (geliştirme sertifikası/telemetri bildirimi) görülebilir; proje ASP.NET kullanmaz. Makine/genel SDK ayarlarına elle değişiklik yapılmadı.

Ollama yerel 127.0.0.1:11434 adresinde kullanılır. Kurulu Qwen3 ve Qwen2.5 modelleri listelenir; otomatik model indirilmez. Microsoft.Extensions.Identity.Core 10.0.16 parola özeti için kullanılır.
