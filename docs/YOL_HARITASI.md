# Birlikte geliştirme planı

Tamamlanan başlangıç: bağımsız çözüm, katman referansları ve Kategori ekleme/listeleme–SQLite örneği. Sonraki satırlar plan; tamamlanmış özellik değildir.

| Aşama | Kullanıcının katkısı ve karar noktası | Birlikte tamamlanacak çıktı ve kabul ölçütü |
|---|---|---|
| 3 — Kategori ve Öğrenci | Önce Kategori.AdDegistir ve örnek testleri incele; kategori güncelleme/silme ve Öğrenci alanlarını kendi denemenle yaz. Numara/e-posta zorunluluğunu seç. | Kategori CRUD, Öğrenci varlığı/servisi, unique numara, migration; geçersiz/tekrar kayıt testleri ve Release derlemesi. |
| 4 — Fırsat | Staj/burs/iş/eğitim için hayali birer kayıt ve filtre beklentilerini hazırla; kurum/şehir/URL tekrar kuralını seç. | Fırsat CRUD, FK, tarih ve URL doğrulaması, birleşik filtreler, sayfalama; gerçek SQLite testleri. |
| 5 — Favori ve BaşvuruTakibi | Aynı fırsatın tekrar favoriye alınmasında ve başvuru durumu değişiminde beklediğin davranışı tarif et. | İki ilişki modeli, composite unique indeksler, silme politikası ve durum geçişleri; tekrar kayıt/ilişki/kalıcılık testleri. |
| 6 — DevExpress UI | Ekran taslağını çiz; renk, tablo kolonları ve gezinmeyi belirle. | Lisanslı yerel DevExpress kurulumu doğrulanarak GridControl filtreleri, editör doğrulaması, ana ekran ve form servis bağlantıları; klavye/erişilebilirlik ve kapat-aç kalıcılık kontrolü. DLL veya lisans depoya kopyalanmaz. |
| 7 — ML.NET önerileri | Kullanılabilecek izinli/sentetik özellikleri ve öneriden beklenen açıklamayı seç. | Önce kurala dayalı öneri referansı; sonra yeterli veri varsa ML.NET sıralama denemesi. Eğitim/test ayrımı, precision@k ve cold start davranışı ölçülür. Yeterli veri olmadan başarı iddiası yapılmaz. Öğrenci kişisel verisi repoya alınmaz. |
| 8 — PDF raporu | Rapor kolonlarını ve kişisel bilgi kapsamını belirle. | DevExpress Reporting veya seçilecek PDF kütüphanesiyle filtrelenmiş fırsat/başvuru raporu; Türkçe font, sayfalama, boş sonuç ve dosya yazma hatası kontrolleri. Gerçek raporlar Git dışında tutulur. |
| 9 — ER/UML ve README | Tasarımla gerçek kodun farklarını incele; kendi kararlarını ve öğrendiklerini yaz. | Gerçek migration'dan ER, sınıf ve kullanım senaryosu UML; README'ye ekran görüntüleri, kurulum, testler, sınırlamalar, sürümler ve AI/öğrenci katkı tablosu. |

Her aşamada: önce küçük bir kullanıcı denemesi → birlikte kod inceleme → gerekli düzeltme → derleme ve anlamlı testler → sonuçların ASAMALAR.md ve AI_KATKISI.md'ye eklenmesi → yalnızca tamamlanan değişikliklere anlamlı commit. Tarihler veya katkılar uydurulmaz; bitmemiş özellikler tamamlandı diye işaretlenmez.
