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
