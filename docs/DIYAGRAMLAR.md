# Gerçek kodun ER ve UML diyagramları

Altı ayrı EF tablosu vardır. Her Surum alanı uygulama tarafından yenilenen Guid concurrency token'dır. FK silme davranışları Restrict'tir.

## ER

```mermaid
erDiagram
    Kategoriler ||--o{ Firsatlar : KategoriId
    Ogrenciler ||--o{ Favoriler : OgrenciId
    Firsatlar ||--o{ Favoriler : FirsatId
    Ogrenciler ||--o{ Basvurular : OgrenciId
    Ogrenciler ||--o| OgrenciHesaplari : OgrenciId
    Firsatlar ||--o{ Basvurular : FirsatId
    OgrenciHesaplari {
        Guid Id PK
        Guid Surum
        Guid OgrenciId FK
        string ParolaOzeti
        int HataliGirisSayisi
        DateTime KilitBitisUtc
    }
    Kategoriler {
        Guid Id PK
        Guid Surum
        string Ad
        string NormalizeAd UK
    }
    Ogrenciler {
        Guid Id PK
        Guid Surum
        string OgrenciNo
        string NormalizeOgrenciNo UK
        string AdSoyad
        string Bolum
        int Sinif
        string Eposta
        string IlgiAlanlari
        string TercihSehir
    }
    Firsatlar {
        Guid Id PK
        Guid Surum
        Guid KategoriId FK
        string Baslik
        string Kurum
        string Sehir
        string Aciklama
        DateOnly SonBasvuruTarihi
        string KaynakBaglantisi UK
        string AramaMetni
        string NormalizeKurum
        string NormalizeSehir
    }
    Favoriler {
        Guid Id PK
        Guid Surum
        Guid OgrenciId FK
        Guid FirsatId FK
        DateTime EklenmeZamaniUtc
    }
    Basvurular {
        Guid Id PK
        Guid Surum
        Guid OgrenciId FK
        Guid FirsatId FK
        int Durum
        DateOnly BasvuruTarihi
        string Notlar
        DateTime GuncellenmeZamaniUtc
    }
```

Favoriler ve Basvurular için (OgrenciId,FirsatId) bileşik unique indeks vardır. BasvuruTarihi nullable'dır; Durum 1/2/3/4 olduğunda CHECK ile zorunlu olur. Diğer uzunluk/sınıf CHECK kuralları migration kaynaklarındadır.

## Sınıf UML

```mermaid
classDiagram
    Kayit <|-- Kategori
    Kayit <|-- Ogrenci
    Kayit <|-- Firsat
    Kayit <|-- Favori
    Kayit <|-- BasvuruTakibi
    Kayit <|-- OgrenciHesabi
    OgrenciAnaForm --> OgrenciPortalServisi
    OgrenciAnaForm --> OgrenciHesapServisi
    OgrenciAnaForm --> IKariyerAsistani
    OgrenciPortalServisi --> OgrenciOturumu
    OgrenciHesapServisi --> IParolaDogrulayici
    IParolaDogrulayici <|.. IdentityParolaDogrulayici
    IKariyerAsistani <|.. OllamaKariyerAsistani
    OllamaKariyerAsistani --> HttpClient
    class Kayit {
        +Guid Id
        +Guid Surum
        #Degisti()
    }
    class Kategori {
        +AdDegistir(string ad)
    }
    class Ogrenci {
        +Guncelle()
    }
    class Firsat {
        +Guncelle()
    }
    class BasvuruTakibi {
        +Guncelle()
    }
    IKariyerOturumuFabrikasi <|.. SqliteKariyerOturumuFabrikasi
    IKariyerOturumu <|.. SqliteKariyerOturumu
    SqliteKariyerOturumu --> KariyerDbContext
    SqliteKariyerOturumuFabrikasi --> SqliteKariyerOturumu : olusturur
    KategoriServisi --> IKariyerOturumuFabrikasi
    OgrenciServisi --> IKariyerOturumuFabrikasi
    FirsatServisi --> IKariyerOturumuFabrikasi
    EtkilesimServisi --> IKariyerOturumuFabrikasi
    OneriServisi --> IKariyerOturumuFabrikasi
    OneriServisi --> IOneriMotoru
    IOneriMotoru <|.. MlNetOneriMotoru
    IOneriMotoru <|.. KuralTabanliOneriMotoru
    AnaForm --> KategoriServisi
    AnaForm --> OgrenciServisi
    AnaForm --> FirsatServisi
    AnaForm --> EtkilesimServisi
    AnaForm --> OneriServisi
    AnaForm --> PdfRaporu
```

## Güncelleme sıra diyagramı

```mermaid
sequenceDiagram
    actor Kullanici
    participant UI as AnaForm / DuzenlemeFormu
    participant Servis as FirsatServisi
    participant Oturum as SqliteKariyerOturumu
    participant Domain as Firsat
    participant DB as SQLite
    Kullanici->>UI: Alanları düzenle, Kaydet
    UI->>Servis: GuncelleAsync(Id, Surum, girdi)
    Servis->>Oturum: Kaydı ve kategoriyi getir
    Oturum->>DB: SELECT
    DB-->>Oturum: Mevcut kayıt
    Oturum-->>Servis: Varlık
    Servis->>Servis: Beklenen Surum kontrolü
    Servis->>Domain: Guncelle(...)
    Domain->>Domain: Doğrula ve Surum yenile
    Servis->>Oturum: KaydetAsync
    Oturum->>DB: UPDATE WHERE Id AND eski Surum
    DB-->>Oturum: Sonuç veya kısıt ihlali
    Oturum-->>Servis: Başarı veya uygulama hatası
    Servis-->>UI: Başarı veya anlaşılır hata
    UI-->>Kullanici: Listeyi yenile veya hata göster
```

## Başvuru durum UML

```mermaid
stateDiagram-v2
    [*] --> Hazirlaniyor
    Hazirlaniyor --> Basvuruldu
    Hazirlaniyor --> GeriCekildi
    Basvuruldu --> Gorusme
    Basvuruldu --> Kabul
    Basvuruldu --> Ret
    Basvuruldu --> GeriCekildi
    Gorusme --> Kabul
    Gorusme --> Ret
    Gorusme --> GeriCekildi
    Kabul --> [*]
    Ret --> [*]
    GeriCekildi --> [*]
```

Son durumlarda aynı durum korunarak tarih/not düzenlenebilir. Son düğüm kaydın veritabanından silinmesi anlamına gelmez.
