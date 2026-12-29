# Öneri motoru ve ölçüm

İki motor uygulanmıştır: ML.NET 6.0.0 içerik benzerliği ve karşılaştırma için sözcük kesişimine dayalı kural motoru. UI'da yöntem seçilebilir.

ML.NET FeaturizeText, bölüm + ilgi alanları ile kategori + başlık + açıklamayı ortak bir özellik uzayına dönüştürür. Kosinüs benzerliği %85, tercih edilen şehir veya Uzaktan uyumu %15 ağırlığındadır. Puan 0–100 içerik uyum puanıdır; kabul edilme olasılığı değildir. Eşit puanlarda son başvuru tarihi, sonra kimlik sıralanır. İlgi alanı boşsa bölüm kullanılır. Eşleşme zayıfsa puan da düşük kalır; sistem kişisel başarı iddiası üretmez.

Yalnızca süresi geçmemiş ve seçili öğrencinin henüz başvuru takibine almadığı fırsatlar adaydır. Yerel uygulamanın yanıt süresini sınırlamak için son tarihe göre ilk 1000 aday değerlendirilir. Veriler internet servisine gönderilmez. Model her istekte mevcut aday metinlerinden yeniden kurulur; kişisel profil veya model dosyası repoya yazılmaz.

Bu yöntem etiketli kabul/ret verisiyle eğitilen bir tahmin modeli değildir. Bu nedenle eğitim/test bölmesi ve gerçek dünya başarı oranı iddiası yoktur. İleride yeterli izinli etkileşim verisi oluşursa ayrı öğrenci gruplarıyla eğitim/doğrulama/test ayrımı, zaman temelli ayrım ve Precision@k ölçümü yapılmalıdır.

## Tekrarlanabilir küçük kontrol

`OneriTests.Sentetik_uc_senaryoda_ilgili_firsat_ilk_sirada` üç sentetik profil kullanır: yazılım, grafik tasarım, muhasebe. Her senaryoda açıkça ilgili bir fırsat ve iki ilgisiz fırsat vardır. Hem ML.NET hem kural motoru ilgili fırsatı ilk sıraya koydu: bu küçük kurgu için Precision@1 = 3/3. Bu, gerçek öğrenci/fırsat verileri üzerindeki kalite ölçümü değildir.

Diğer testler: boş aday listesi, ilgi alanı boş profil, puan sınırları ve süresi geçmiş/başvurulmuş kayıtların dışlanması. İlk testte ML.NET satır imlecinin VBuffer tamponlarını yeniden kullanması nedeniyle sıralama hatası bulundu; her vektör bağımsız kopyalanarak düzeltildi.

Kaynaklar: [Microsoft FeaturizeText API](https://learn.microsoft.com/en-us/dotnet/api/microsoft.ml.textcatalog.featurizetext), [Microsoft.ML paketi](https://www.nuget.org/packages/Microsoft.ML/6.0.0).
