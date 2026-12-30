# AI katkısının açıklanması

Bu proje Efecan Ön al ile OpenAI Codex'in aşamalı iş birliğiyle geliştirilmektedir. Hazır bir ürünün öğrenci tarafından tek başına yazıldığı iddia edilmez.

| Aşama | Codex katkısı | Öğrenci katkısı / inceleme durumu |
|---|---|---|
| 1 | Kurulum kontrolü, çözüm iskeleti, katman referansları ve ilk belgeler | Teknoloji, kapsam ve özel repo tercihi kullanıcı tarafından verildi; kod incelemesi henüz yapılmadı |
| 2 | Kategori varlığı, örnek servis/depo, EF Core SQLite migration, WinForms bağlantı ekranı, testler, yerel SDK betiği ve model/yol haritası belgeleri | Kullanıcı yerel .NET 10 SDK kurulumunu ve kendi hesabında özel repo oluşturulmasını seçti. Örnek kod ve testler henüz kullanıcı tarafından incelenmedi; diğer modeller kullanıcı katkısına bırakıldı. |

Kod üretimi, doğrulama ve düzeltmeler gerçek Git commitleriyle izlenir. Yapılmamış test veya öğrenci katkısı yapılmış gibi yazılmaz. Sonraki aşamalarda öğrenci kendi tasarım kararlarını, yazdığı kodu ve test sonuçlarını bu tabloya eklemelidir.

Kullanıcı daha sonra kalan kapsamın Codex tarafından tamamlanmasını istedi. Bu noktadan sonraki uygulama kodu, testler ve teknik belgeler Codex tarafından üretildi; öğrenci tarafından yazılmış gibi sunulmaz. Kullanıcı ürün kapsamını ve tamamlanma talebini sağladı.

| Ek aşama | Codex katkısı | Öğrenci katkısı / inceleme durumu |
|---|---|---|
| 3 — Backend | Beş model, doğrulamalar, CRUD servisleri, filtreleme/sayfalama, favori/başvuru ilişkileri, durum geçişleri, optimistic concurrency, migration ve SQLite entegrasyon testleri | Kalan kapsamı tamamlama talebi kullanıcıya ait; yeni kod henüz kullanıcı tarafından incelenmedi. |
| 4 — Öneriler | ML.NET metin özellikleri/kosinüs benzerliği, kural tabanlı karşılaştırma, açıklamalar ve sentetik testler | Yeni kod kullanıcı tarafından henüz incelenmedi. Gerçek öğrenci başarısı veya kabul tahmini iddiası yok. |
| 5 — UI, PDF ve teslim | DevExpress altı sekmeli ana ekran, düzenleme formları, ayrı demo verisi, PDF raporları, Windows testleri, ekran görüntüsü, ER/UML ve güncel README | Kullanıcı deneme DevExpress sürümünü kullanmayı açıkça kabul etti. Yeni kod henüz öğrenci tarafından incelenmedi; tek başına öğrenci çalışması olarak sunulmaz. |
| 6 — Öğrenci akışı ve yerel AI altyapısı | Öğrenci hesabı/oturum servisleri, oturum sahibine bağlı işlemler, Identity parola doğrulaması, Ollama akış istemcisi ve testler | Kullanıcı mevcut panelin öğrenci odaklı olmadığını belirtti; Windows üzerinde sade ve profesyonel öğrenci arayüzünü ve yerel Ollama kullanımını istedi. |
| 7 — Öğrenci arayüzü | Varsayılan keşfetme ekranı, fırsat kartları/ayrıntıları, öğrenci giriş/kayıt, kişisel sayfalar, yerel Pusula AI ekranı, Windows senaryo testleri ve 1.1 belgeleri | Tasarım yönü ve Ollama tercihi kullanıcıya aittir. Kullanıcı devam edip kalan işleri bitirme/GitHub'a gönderme talimatı verdi; kod incelemesi henüz öğrenci tarafından tamamlanmadı. |

Yönetim paneli aşaması: Kullanıcı ayrı yönetimi acil olarak istedi. Codex mevcut yönetim CRUD ekranına Genel Bakış/sol menü ekledi, ayrı EXE girişini ve ortak SQLite senaryo testini hazırladı. Kullanıcının tek başına yazdığı iddia edilmez.
