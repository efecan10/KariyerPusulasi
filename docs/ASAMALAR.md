# Gerçekleşen aşamalar

## 1 — Çözüm iskeleti

Beş proje ve katman referansları oluşturuldu. Release derlemesi .NET 11.0.101 SDK ile net10.0 hedefinde geçti: 0 uyarı, 0 hata. Henüz işlev bulunmadığı için davranış testi yazılmadı; şablondaki boş test kaldırıldı. .NET 10 SDK'nın yerel kurulumu ayrıca sürüyor.

İlk düzeltme: NuGet.config adının büyük/küçük harf duyarsız .gitignore kuralına takıldığı görüldü. Yalnızca herkese açık nuget.org kaynağını içeren proje yapılandırması açıkça izinli hale getirildi. Özel kaynak kimlik bilgisi bu dosyaya yazılmamalıdır.
