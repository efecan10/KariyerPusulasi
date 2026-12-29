# 1.1 öğrenci uygulaması kapsamı

Kullanıcı önce birlikte aşamalı geliştirme, daha sonra kalan işlerin Codex tarafından tamamlanmasını istedi. Kalan kapsam uygulandı; öğrenci tarafından yazılmış gibi sunulmaz.

| Kapsam | Tamamlanan çıktı |
|---|---|
| Çözüm | Domain, Application, Infrastructure, WinForms ve iki test projesi; .NET 10 sabitlemesi. |
| CRUD | Kategori/Öğrenci/Fırsat; doğrulama, sürüm kontrolü, unique ve FK kuralları. |
| Filtreler | Metin/kategori/kurum/şehir/tarih/aktif/favori; SQL sayfalama ve Türkçe normalleştirme. |
| Favori ve başvuru | Öğrenci/fırsat çiftinde tekrar engeli; listeleme, kaldırma, durum/tarih/not düzenleme ve silme. |
| DevExpress UI | Varsayılan öğrenci portalı: Keşfet, Favorilerim, Başvurularım, Bana Özel, Pusula AI ve Profilim. Kartlar, sade arama ve açılabilir filtreler. Eski yönetim ayrı giriştedir. |
| Öğrenci hesabı | Kayıt/giriş, Identity parola özeti, geçici kilit, oturum sahibine bağlı işlemler, profil/parola düzenleme ve çıkış. |
| Pusula AI | Kurulu yerel Ollama/Qwen modelleri, akışlı sohbet, iptal ve isteğe bağlı profil/fırsat bağlamı. Model indirme veya cloud çağrısı yok. |
| ML.NET | İçerik benzerliği ve kural tabanlı referans; açıklamalı puanlar, küçük sentetik benchmark. |
| PDF | Fırsat ve başvuru raporu; Türkçe, uzun metin, tam URL, çoklu sayfa, A4 yatay ve boş sonuç testleri. Deneme filigranı korunur. |
| Belgeler | README, kurulum, mimari, gerçek ER/UML ve AI katkı kaydı. |
| Doğrulama | 53 test başarılı: 45 backend/hesap/Ollama ve 8 Windows/PDF. Release derlemesi, model/migration uyumu, yerel Qwen yanıtı ve ekran kontrolleri. |

Olası sonraki işler: öğrencinin kod incelemesi/kendi katkıları; deneme süresi sonrası lisans; izinli gerçek verilerle öneri kalitesi ölçümü; ihtiyaç olursa sunucu üzerinde yönetici/rol yetkilendirmesi, izinli gerçek ilan kaynağı entegrasyonu, çok kurum, senkronizasyon, otomatik yedekleme ve ayrı başvuru durum geçmişi tablosu. Mevcut katalog yereldir. İmzalı yükleyici veya lisanslı dağıtım paketi hazırlanmadı.
