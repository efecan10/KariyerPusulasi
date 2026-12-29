using KariyerPusulasi.Application;

namespace KariyerPusulasi.WinForms;

internal static class DemoVerisi
{
    public static async Task HazirlaAsync(UygulamaServisleri servis)
    {
        // Yalnızca --demo ile açılan ayrı demo.db dosyasında çağrılır.
        if ((await servis.Firsatlar.AraAsync(new(Gorunum: FirsatGorunumu.Tum, SayfaBoyutu: 1))).Toplam > 0) return;
        var ogrenciler = await servis.Ogrenciler.ListeleAsync();
        var ogrenci = ogrenciler.FirstOrDefault(x => x.OgrenciNo == "DEMO-001") ??
            await servis.Ogrenciler.EkleAsync(new("DEMO-001", "Örnek Öğrenci", "Bilgisayar Mühendisliği", 2,
                IlgiAlanlari: "C# csharp .NET SQLite yazılım veri analizi", TercihSehir: "Elazığ"));
        if (!ogrenciler.Any(x => x.OgrenciNo == "DEMO-002"))
            await servis.Ogrenciler.EkleAsync(new("DEMO-002", "Deneme Öğrenci", "Grafik Tasarım", 3,
                IlgiAlanlari: "grafik tipografi illüstrasyon", TercihSehir: "Uzaktan"));
        var kayitlar = await FirsatlariEkleAsync(servis);
        await servis.Etkilesimler.FavoriEkleAsync(ogrenci.Id, kayitlar[0].Id);
        await servis.Etkilesimler.BasvuruEkleAsync(ogrenci.Id, kayitlar[7].Id);
    }

    // Normal kataloğa da açık kullanıcı isteğiyle eklenebilir; öğrenci/hesap oluşturmaz.
    public static async Task<IReadOnlyList<KariyerPusulasi.Domain.Firsat>> FirsatlariEkleAsync(UygulamaServisleri servis)
    {
        var kategoriler = (await servis.Kategoriler.ListeleAsync()).ToDictionary(x => x.Ad, x => x.Id);
        var ornekler = new[]
        {
            ("Staj", "C# ve SQLite yazılım stajı", "Örnek Teknoloji Kurumu", "Elazığ", "C# csharp .NET SQLite yazılım geliştirme ve ekip çalışması.", 30),
            ("Staj", "Veri analizi stajı", "Örnek Araştırma Merkezi", "Uzaktan", "Veri analizi, raporlama ve Python ile sentetik veri üzerinde çalışma.", 45),
            ("Burs", "Mühendislik öğrencileri bursu", "Örnek Eğitim Vakfı", "Elazığ", "Bilgisayar mühendisliği ve yazılım öğrencileri için örnek eğitim desteği.", 20),
            ("Burs", "Sanat ve tasarım eğitim desteği", "Örnek Sanat Vakfı", "İstanbul", "Grafik tasarım ve illüstrasyon öğrencileri için örnek burs duyurusu.", 35),
            ("İş", "Junior .NET geliştirici", "Örnek Yazılım Ekibi", "Uzaktan", "C# csharp .NET ve SQLite bilgisiyle yazılım geliştirme fırsatı.", 50),
            ("İş", "Grafik tasarım asistanı", "Örnek Tasarım Atölyesi", "Ankara", "Grafik tipografi illüstrasyon ve görsel iletişim çalışmaları.", 40),
            ("Eğitim", "C# uygulama geliştirme atölyesi", "Örnek Öğrenme Merkezi", "Uzaktan", "C# csharp SQLite yazılım geliştirme ve proje hazırlama eğitimi.", 15),
            ("Eğitim", "Özgeçmiş ve görüşme hazırlığı", "Örnek Kariyer Merkezi", "Elazığ", "Özgeçmiş hazırlama, iş görüşmesi ve kariyer planlama atölyesi.", 10)
        };
        var kayitlar = new List<KariyerPusulasi.Domain.Firsat>();
        for (var i = 0; i < ornekler.Length; i++)
        {
            var x = ornekler[i];
            var baglanti = $"https://example.org/kariyer-demo/{i + 1}";
            await using var oturum = servis.Fabrika.Ac();
            if (await oturum.IlkAsync<KariyerPusulasi.Domain.Firsat>(f => f.KaynakBaglantisi == baglanti) is not null) continue;
            kayitlar.Add(await servis.Firsatlar.EkleAsync(new(kategoriler[x.Item1], x.Item2, x.Item3, x.Item4,
                "ÖRNEK KAYIT — Gerçek ilan değildir; başvuru kabul edilmez. " + x.Item5,
                DateOnly.FromDateTime(DateTime.Today).AddDays(x.Item6), $"https://example.org/kariyer-demo/{i + 1}")));
        }
        return kayitlar;
    }
}
