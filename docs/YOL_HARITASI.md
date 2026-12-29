# 1.0 kapsamı

Kullanıcı önce birlikte aşamalı geliştirme, daha sonra kalan işlerin Codex tarafından tamamlanmasını istedi. Kalan kapsam uygulandı; öğrenci tarafından yazılmış gibi sunulmaz.

| Kapsam | Tamamlanan çıktı |
|---|---|
| Çözüm | Domain, Application, Infrastructure, WinForms ve iki test projesi; .NET 10 sabitlemesi. |
| CRUD | Kategori/Öğrenci/Fırsat; doğrulama, sürüm kontrolü, unique ve FK kuralları. |
| Filtreler | Metin/kategori/kurum/şehir/tarih/aktif/favori; SQL sayfalama ve Türkçe normalleştirme. |
| Favori ve başvuru | Öğrenci/fırsat çiftinde tekrar engeli; listeleme, kaldırma, durum/tarih/not düzenleme ve silme. |
| DevExpress UI | Altı sekme, aktif öğrenci seçimi, düzenleme formları, hata/silme onayları ve ayrı demo modu. |
| ML.NET | İçerik benzerliği ve kural tabanlı referans; açıklamalı puanlar, küçük sentetik benchmark. |
| PDF | Fırsat ve başvuru raporu; Türkçe, uzun metin, tam URL, çoklu sayfa, A4 yatay ve boş sonuç testleri. Deneme filigranı korunur. |
| Belgeler | README, kurulum, mimari, gerçek ER/UML ve AI katkı kaydı. |
| Doğrulama | 41 test başarılı; Release derlemesi, model/migration uyumu ve gerçek ekran kontrolü. |

Olası sonraki işler istenen yerel kapsamın dışındadır: öğrencinin kod incelemesi/kendi katkıları; deneme süresi sonrası lisans; izinli gerçek verilerle öneri kalitesi ölçümü; ihtiyaç olursa login/rol, çok kurum, sunucu senkronizasyonu, otomatik yedekleme ve ayrı başvuru durum geçmişi tablosu. Lisanslı dağıtım paketi veya imzalı yükleyici hazırlanmadı.
