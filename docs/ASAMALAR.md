# Gerçekleşen aşamalar

## 1 — Çözüm iskeleti

Beş proje ve katman referansları oluşturuldu. Release derlemesi .NET 11.0.101 SDK ile net10.0 hedefinde geçti: 0 uyarı, 0 hata. Henüz işlev bulunmadığı için davranış testi yazılmadı; şablondaki boş test kaldırıldı. .NET 10 SDK'nın yerel kurulumu ayrıca sürüyor.

İlk düzeltme: NuGet.config adının büyük/küçük harf duyarsız .gitignore kuralına takıldığı görüldü. Yalnızca herkese açık nuget.org kaynağını içeren proje yapılandırması açıkça izinli hale getirildi. Özel kaynak kimlik bilgisi bu dosyaya yazılmamalıdır.

## 2 — Kategori ve EF Core SQLite örneği

Tamamlananlar: Kategori varlığı ve doğrulaması; servis/depo ayrımı; ekleme/listeleme; NormalizeAd unique indeksi; SQLite uzunluk CHECK kuralları; migration; basit WinForms bağlantı ekranı; projeye özel .NET 10.0.405 SDK kurulumu; model/ilişki ve sonraki aşama belgeleri.

Son doğrulama .NET 10.0.405 SDK ile yapıldı:

- Yerel dotnet-ef 10.0.16 restore başarılı.
- `dotnet restore KariyerPusulasi.sln --locked-mode` başarılı.
- Release derlemesi: 0 hata, 0 uyarı.
- xUnit: 10 başarılı, 0 başarısız, 0 atlanan. Geçersiz/null/uzun ad, ad temizleme, geçersiz değişiklik sonrası durumun korunması, tekrar kayıt, Türkçe harfler, yeni bağlantı ile kalıcılık, tekrarlanabilir migration ve doğrudan SQL'de uzunluk sınırı test edildi. Gerçek geçici SQLite dosyaları kullanıldı.
- `dotnet ef migrations has-pending-model-changes`: model ile migration arasında fark yok.
- Gizli başlatılan uygulamanın pencereleri yalnızca kendi süreç kimliğine göre sayıldı; Kategori bağlantı örneği formu bulundu. Varsayılan SQLite dosyasında beklenen tablolar ve sıfır migration kilidi gözlendi. Test süreci kapatıldı. Ekranda elle kategori ekleme ve klavye/erişilebilirlik testi henüz yapılmadı.
- Git dosya kapsamı ve belirgin token/özel anahtar desenleri kontrol edildi; SDK, veritabanı, lisans ve derleme çıktıları kapsam dışında.

Düzeltmeler ve sınırlar:

1. `Application` katman adı ile WinForms `Application.Run` çakışması derlemede yakalandı; tam `System.Windows.Forms.Application.Run` adı kullanıldı.
2. SQLite HasMaxLength değerini tek başına uygulamadığından gerçek CHECK kuralları eklendi ve doğrudan SQL testiyle doğrulandı.
3. SDK arşivi açılırken başlatılan erken derleme eksik SDK dosyalarına takıldı. Yerinde arşiv açma sırasında çalışan MSBuild süreçleri de dosyaları kilitledi. Yalnızca bu projeye ait yerel SDK süreçleri kapatıldı; yarım SDK proje içindeki `.local/sdk-incomplete` klasörüne taşındı. Betik SHA512 doğrulamasından sonra ayrı geçici klasöre açıp tamamlanan SDK'yı `.sdk` konumuna taşıyacak şekilde düzeltildi. Ardından .NET 10 ile bütün kontroller geçti. Sistem kurulumuna dokunulmadı.
4. Gizli pencerede MainWindowTitle/FindWindow tabanlı smoke denemeleri formu bulamadı; yalnızca uygulamanın süreç kimliğiyle pencere sayımı formun açıldığını doğruladı. Bu, etkileşimli UI testi yerine geçmez.

Tam CRUD, öğrenci/fırsat/favori/başvuru modelleri, filtreleme ve DevExpress entegrasyonu bu aşamada uygulanmadı. Kullanıcının katkısıyla sonraki aşamalara bırakıldı.

## 3 — Kullanıcının kalan kapsamı tamamlama talebi sonrası backend

Öğrenci, Fırsat, Favori ve BaşvuruTakibi; Kategori/Öğrenci/Fırsat CRUD; birleşik SQL filtreleri ve sayfalama; favori ekleme/kaldırma; başvuru durum geçişleri ve CRUD uygulandı. Her kullanım senaryosu bir oturum açıp tek SaveChanges işlemiyle tamamlanır. GUID sürüm alanı stale ekran ve eşzamanlı yazma kontrolü sağlar. FK Restrict ve unique indeksler gerçek SQLite dosyalarında doğrulandı.

Yeni migration ilk sürümün kategorilerini korur; Staj/Burs/İş/Eğitim yalnızca mevcut değilse eklenir. Kullanıcının önceden eklediği Staj aynı kimlikle korunur. Geriye dönük upgrade testi eklendi.

İlk test derlemesindeki xUnit2031 uyarısı, Assert.Single'ın koşul alan sürümü kullanılarak düzeltildi. Uzunluk testi yeni zorunlu Surum alanını da gönderir ve özellikle SQLite CHECK hata kodu 275'i doğrular. Böylece yanlış sebeple geçen bir test oluşmaz.

Backend testleri: 31 başarılı, 0 başarısız. Release ve model/migration kontrolü commit öncesi çalıştırılır. DevExpress UI ve öneri motoru bu aşamanın kapsamı değildir.

## 4 — ML.NET ve kural tabanlı öneriler

İçerik benzerliği, şehir tercihi, aktif/henüz başvurulmamış aday filtreleri ve açıklanabilir puanlar uygulandı. Küçük sentetik benchmark ONERILER.md içinde sınırlamalarıyla kayıtlıdır. Yeniden kullanılan VBuffer tamponlarından kaynaklanan sıralama hatası testlerde yakalanıp kopyalama ile düzeltildi. Test sonucu: 36 başarılı, 0 başarısız. dotnet-ef kontrolündeki ilk `-c Release` kullanımı context adı anlamına geldiğinden `--configuration Release` olarak düzeltildi; şema/model uyumu geçti.

## 5 — DevExpress UI, PDF ve tamamlanan belgeler

Altı sekmeli DevExpress ana ekran, öğrenci/kategori/fırsat düzenleme formları, seçili öğrenciye bağlı favori ve başvuru ekranları, öneri yöntem seçimi ve PDF raporları uygulandı. Normal veri ile ayrı demo.db kullanılır. Baslat.cmd / Demo.cmd girişleri, güncel README ve gerçek ER/UML diyagramları eklendi. Demo ekranında öneriler hesaplanıp grafik tasarım profiline uygun sonuçların üstte olduğu gözlendi. PDF kaydetme akışı gerçek ekran üzerinden çalıştırıldı.

Windows testleri ayrı STA mesaj döngüsüyle çalışır. Kontroller: boş veritabanıyla açılış, demo verisi/altı sekme/grid bağlama, gerçek Kaydet düğmesinin servise ulaşıp kategori kaydetmesi, PDF Türkçe/uzun metin/tam URL/A4 yatay/çoklu sayfa ve boş sonuç/yanlış uzantı. Toplam sonuç **41 başarılı, 0 başarısız**: 36 backend/öneri ve 5 Windows/PDF.

Düzeltmeler:

- Windows test projesi net10.0-windows ve UseWindowsForms ile hedeflendi; başlangıçtaki framework uyuşmazlığı giderildi.
- PDF'nin görünmeyen grid'inde BindingContext eksikliği, yalnızca bir sayfa/eksik veri üretti. BindingContext ve gerçek DataRowCount doğrulaması eklendi.
- PDF görsel incelemesinde uzun fırsat başlıkları ve URL'ler kesiliyordu. MemoEdit ve satır sarma eklendi; tam metin testi eklendi ve geçti. A4 için DevExpress DXPaperKind türü kullanıldı.
- Ürün PDF okuyucusu eklenmedi; bağımsız doğrulama için yalnızca Windows test projesinde PdfPig kullanıldı.
- İlk Windows çalıştırması DevExpress About deneme bildirimi nedeniyle zaman aşımına uğradı. Standart Close düğmesiyle kapatıldı; deneme davranışı değiştirilmedi. Son çalıştırmada beş Windows testi geçti.
- Computer Use aracının sahipli düzenleme penceresinde tıklama/odak sınırlaması nedeniyle elle kategori kaydetme kontrolü tamamlanmış sayılmadı. Aynı formun Kaydet düğmesi otomatik STA testinde gerçek servise/SQLite'a bağlanarak doğrulandı. Bu sınır gizlenmedi.

Yerel DevExpress 26.2.3 deneme sürümünün bildirimi 24 Ocak 2027 bitişini gösterdi. Kullanıcı deneme sürümünü kabul etti. PDF'de üreticinin değerlendirme filigranı korunmuştur; kaldırılmadı. Örnek PDF yalnızca sentetik test verileridir ve repo dışındadır. Son PDF Poppler ile görsele çevrilip ilk/son sayfa kontrol edildi; metin kesilmesi giderildi. Ekran görüntüsü yalnızca hayali demo verisidir.

## 6 — Öğrenci odaklı ürün düzeltmesinin altyapısı

Kullanıcı önceki ekranın yönetim paneli olduğunu ve öğrencilerin fırsat arayacağı bir Windows uygulaması istediğini açıkladı. Varsayılan öğrenci arayüzü için hesap/oturum ve kendi verilerine erişim servisleri eklendi. Microsoft Identity PasswordHasher kullanılır; açık parola saklanmaz. Beş hatalı giriş 15 dakikalık kilit oluşturur. Kayıt işlemi öğrenci ve hesap kaydını tek transaction'da yazar. Başka öğrencinin favori/başvurusuna erişim reddedilir.

Pusula AI — Kariyer Danışmanı için yerel Ollama istemcisi eklendi: model listesi, akış halinde yanıt, iptal, hata mesajları, yalnızca loopback adresi ve kimlik/parola içermeyen isteğe bağlı profil bağlamı. Hiç model indirilmedi. Kurulu qwen3:4b-instruct-2507-q4_K_M ve qwen2.5:3b bulundu; Qwen3'e yalnızca genel bir staj sorusu gönderilip Türkçe yanıt alındı. Gerçek kullanıcı profili veya hesap bilgisi gönderilmedi.

Backend testi: 44 başarılı, 0 başarısız. Yeni testler kayıt/giriş/özet, tekrar kayıtta atomiklik, geçici kilit, parola değiştirme, oturum kapanışı/sahiplik ve Ollama akış/hata/rol/yerel model kurallarını kapsar. Bu aşama öğrenci arayüzü tamamlandı iddiası taşımaz; arayüz takip eden aşamadadır.

## 7 — Öğrenci portalı, Pusula AI ve 1.1 teslimi

Kullanıcının öğrenci odaklı Windows uygulaması isteği doğrultusunda yeni varsayılan portal tamamlandı: Keşfet/kartlar/filtreler, fırsat detayı, kayıt/giriş, kendi favori ve başvuruları, profil, ML.NET önerileri, PDF ve yerel Ollama kullanan Pusula AI. Eski yönetim ekranı --yonetim ile korunur. Kaynakta başvur yalnızca bağlantıyı açar; otomatik kurum başvurusu veya canlı ilan akışı yoktur.

Kullanıcının son isteğiyle normal kataloğa 8 hayali fırsat ekleme komutu getirildi. Öğrenci hesabı oluşturulmaz; kaynak bağlantısından tekrar kontrol edilir, mevcut kayıtlar korunur. Örnek olduğu kart ve açıklamada açıkça belirtilir. Ayrı demo.db davranışı da korunmuştur.

Düzeltmeler: soğuk ekran başlangıcında 5 saniyelik test beklemesi yetersiz kaldığından 20 saniyeye yükseltildi. DevExpress deneme About bildirimi bir koşuda AI ekran testini engelledi; standart Close ile kapatılıp testler yeniden çalıştırıldı. Lisans davranışı değiştirilmedi. Görsel incelemede üst hesap düğmesi daralıyordu; yeniden boyutlandırma olayında koordinat vermek yerine sağa yerleşen FlowLayoutPanel kullanıldı ve görünür yükseklik kontrolü eklendi. Kartlarda örnek ilanların “Başvurular açık” şeklinde görünmesi “Örnek fırsat” olarak düzeltildi.

Release derlemesi 0 hata ve 0 uyarı. Son kontrol 45 backend + 8 Windows/PDF olmak üzere 53 testtir. Windows testleri gerçek SQLite/STA döngüsünde kart araması, kendi favorileri, AI akışı ve örneklerin tekrar eklenmemesi/mevcut verilerin korunmasını sınar. AI arayüz testi kontrollü test istemcisini kullanır; kurulu Ollama ile genel bir staj sorusunun Türkçe yanıtı ayrıca önceki aşamada doğrulanmıştır. Gerçek öğrenci verisi modele gönderilmedi. Hesap arayüzüne otomasyonla kimlik bilgisi girilmedi.

1.1.0 çalıştırılabilir dağıtımı kaynak deposunun dışında ayrı outputs klasörüne yayınlanır; DLL'ler EXE'nin yanında tutulmalıdır. DevExpress deneme bildirimi ve PDF değerlendirme filigranı korunur. Kod/test/belge üretiminde AI katkısı AI_KATKISI.md içinde açıkça belirtilir.

Son görsel kontrolde başlık etiketinin hesap düğmesinin üzerine büyüyebildiği görüldü. Başlığın genişliği hesap paneline göre sınırlandı; panel öne alındı. Ekran testine örtüşmeme kontrolü eklendi. Yeni öğrenci ekranı görüntüleri kaydedilmedi; README'de bulunmayan görüntü bağlantıları bırakılmadı.

## 8 — Ayrı yönetim paneli ve EXE

Kullanıcının acil yönetim paneli talebiyle mevcut CRUD ekranı Genel Bakış ve sol menü ile düzenlendi. Toplam/aktif fırsat, öğrenci ve kategori özetleri; yeni kayıt ve idempotent örnek fırsat kısayolları eklendi. Ayrı KariyerPusulasi.Yonetim WinExe projesi ortak WinForms başlangıcını --yonetim ile çağırır. Şema değiştirilmedi. Öğrenci uygulaması varsayılan girişini korur.

İlk gezinme testinde görünmeyen formun düğmesi PerformClick ile işlemiyordu. Test gerçek formu gösterip yüklenmenin bitmesini bekleyecek şekilde düzeltildi. Görsel kontrolde sol menünün içerik üzerine gelmesi Dock sırası düzeltilerek giderildi ve örtüşmeme kontrolü eklendi. SQLite üzerinde yönetimden ekleme/güncellemenin ayrı öğrenci servisine yansıması doğrulandı. Son kontrol 45 backend + 9 Windows/PDF olmak üzere 54 test, Release derlemesi 0 hata/0 uyarı.

Bu, aynı Windows kullanıcısının yerel kataloğunu yöneten bir uygulamadır. Sunucu yönetici yetkisi veya yönetici parola akışı eklenmedi. Veritabanı/kişisel veriler ve dağıtım DLL'leri kaynak deposuna girmez. DevExpress deneme davranışı korunur.
