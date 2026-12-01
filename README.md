# İÜC NYP Lab Ödevleri

Nesne Yönelimli Programlama dersi lab oturumlarında verilen ödevler (C#).

## Akıllı Ev Simülatörü

4 haftalık bir proje. Her hafta bir önceki haftanın üzerine yeni özellikler ekleniyor.

| Hafta | Konu | Durum |
|-------|------|-------|
| 1 | Evdeki cihazları yönetme (listeleme, ekleme, açma/kapatma) | ✅ Tamamlandı |
| 2 | Cihaza özel ayarlar (abstract sınıf, kalıtım, interface) | 🔄 Devam ediyor |
| 3 | — | ⏳ |
| 4 | — | ⏳ |

### Güncelleme Notları

**01.12.2026 – 12:09**
Lab dersinin sonunda 2. haftanın ilk 7 maddesi (sınıf yapısı) tamamlandı. Main güncellemesi bekleniyor.

## Tasarım Kararları (2. Hafta)

### Cihaz sınıfı neden abstract yapıldı?
1. haftada lamba, klima ve güvenlik sistemi aynı şekilde davranıyordu. Bu yüzden tek bir `Cihaz` sınıfı yeterliydi.
2. haftada her cihazın kendine özel özellikleri oldu. Bu nedenle `Cihaz` sınıfı, tüm cihazların ortak bilgilerini (Kimlik, Ad, AcikMi) ve ortak davranışlarını (Ac, Kapat) tutan bir temel sınıfa dönüştü.
Tek başına bir "cihaz" nesnesi gerçek bir şeyi temsil etmediği için bu sınıfı `abstract` yaptık. Böylece ondan doğrudan nesne oluşturulamıyor, yalnızca alt sınıflar oluşturulabiliyor.

### Lamba, Klima ve GuvenlikSistemi neden ayrı sınıflar?
Her birinin kendine özel özellikleri ve kuralları var:
- **Lamba:** `Parlaklik` (1–100, başlangıç %50)
- **Klima:** `HedefSicaklik` (16–30 °C, başlangıç 24 °C)
- **GuvenlikSistemi:** Yalnızca açılıp kapatılabiliyor

Ortak kod `Cihaz` sınıfında kalıyor, farklılıklar her alt sınıfın içinde tanımlanıyor.

### IAyarlanabilir neden sadece Lamba ve Klima'da kullanıldı?
Ayarlanabilir bir değeri olan cihazlar yalnızca lamba ve klima. Güvenlik sisteminin ayarlanacak bir değeri yok, sadece açık/kapalı durumu var.
Interface'i yalnızca gerçekten ayarlanabilen cihazlara uygulamak, Main'de `cihaz is IAyarlanabilir` kontrolüyle hangi cihazın ayarlanabildiğini kolayca ayırt etmemizi sağlıyor.