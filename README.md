# İÜC NYP Lab Ödevleri

Nesne Yönelimli Programlama dersi lab oturumlarında verilen ödevler (C#).

## Akıllı Ev Simülatörü

4 haftalık bir proje. Her hafta bir önceki haftanın üzerine yeni özellikler ekleniyor.

| Hafta | Konu | Dosya | Durum |
|-------|------|-------|-------|
| 1 | Evdeki cihazları yönetme (listeleme, ekleme, açma/kapatma) | — | ✅ |
| 2 | Cihaza özel ayarlar (abstract sınıf, kalıtım, interface) | — | ✅ |
| 3 | Bildirim sistemi (CihazYoneticisi, dependency injection, SOLID) | `hafta3.cs` | ✅ |
| 4 | — | — | ⏳ |

### Güncelleme Notları

**08.12.2026:** 3. hafta eklendi: CihazYoneticisi ve bildirim servisi.

**01.12.2026:** Lab dersinin sonunda 2. haftanın ilk 7 maddesi (sınıf yapısı) tamamlandı.

---

## Tasarım Kararları: 2. Hafta

### Cihaz sınıfı neden abstract yapıldı?
1. haftada lamba, klima ve güvenlik sistemi aynı şekilde davranıyordu. Bu yüzden tek bir `Cihaz` sınıfı yeterliydi. 2. haftada her cihazın kendine özel özellikleri oldu. Bu nedenle `Cihaz` sınıfı, tüm cihazların ortak bilgilerini (Kimlik, Ad, AcikMi) ve ortak davranışlarını (Ac, Kapat) tutan bir temel sınıfa dönüştü. Tek başına bir "cihaz" nesnesi gerçek bir şeyi temsil etmediği için bu sınıf `abstract` yapıldı.

### Lamba, Klima ve GuvenlikSistemi neden ayrı sınıflar?
Her birinin kendine özel özellikleri ve kuralları var:
- **Lamba:** `Parlaklik` (1–100, başlangıç %50)
- **Klima:** `HedefSicaklik` (16–30 °C, başlangıç 24 °C)
- **GuvenlikSistemi:** Yalnızca açılıp kapatılabiliyor

### IAyarlanabilir neden sadece Lamba ve Klima'da kullanıldı?
Ayarlanabilir bir değeri olan cihazlar yalnızca lamba ve klima. Güvenlik sisteminin ayarlanacak bir değeri yok. Interface yalnızca gerçekten ayarlanabilen cihazlara uygulandığı için, `cihaz is IAyarlanabilir` kontrolüyle hangi cihazın ayarlanabildiği kolayca ayırt ediliyor.

---

## Tasarım Kararları: 3. Hafta

### CihazYoneticisi neden oluşturuldu?
2. haftada `Program` sınıfı hem menüyü yönetiyor hem de cihaz listesini tutuyor, cihaz arıyor, açıyor, kapatıyor ve ayarlıyordu. Bir sınıfın bu kadar çok işten sorumlu olması kodu okumayı ve değiştirmeyi zorlaştırıyordu. Cihazlarla ilgili tüm işlemler `CihazYoneticisi` sınıfına taşındı. Artık `Program` sadece kullanıcıyla iletişim kuruyor, yani menüyü gösteriyor ve girdi alıyor.

### CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?
`CihazYoneticisi` somut bir sınıf olan `KonsolBildirimServisi`'ni değil, `IBildirimServisi` interface'ini kullanıyor. Böylece bildirimin nasıl gönderildiğini bilmiyor, sadece gönderildiğini biliyor. İleride SMS, e-posta gibi yeni bir bildirim yöntemi eklendiğinde `IBildirimServisi`'ni uygulayan yeni bir sınıf yazmak yeterli. `CihazYoneticisi`'nde hiçbir değişiklik yapmak gerekmiyor.

### Bildirim servisi neden constructor üzerinden verilmektedir?
`CihazYoneticisi` kullanacağı servisi kendi içinde `new` ile oluştursaydı o sınıfa sıkı sıkıya bağlı olurdu. Servis dışarıdan, constructor üzerinden verildiğinde hangi servisin kullanılacağına `Main` karar veriyor. Bildirim yöntemini değiştirmek için sadece `Main`'deki tek bir satırı değiştirmek yetiyor. Bu tekniğe **dependency injection** (bağımlılığın dışarıdan verilmesi) denir.

### Kullanılan SOLID prensipleri

| Prensip | Projede nerede? | Amacı |
|---|---|---|
| **S** – Single Responsibility (Tek Sorumluluk) | `Program` sadece menüyü, `CihazYoneticisi` sadece cihaz işlemlerini, `KonsolBildirimServisi` sadece bildirim göndermeyi, cihaz sınıfları sadece kendi durumlarını yönetir. | Her sınıfın değişmek için tek bir sebebi olsun. |
| **O** – Open/Closed (Açık/Kapalı) | Yeni bir bildirim yöntemi, `IBildirimServisi`'ni uygulayan yeni bir sınıfla eklenir. Mevcut kod değiştirilmez. | Sistem yeni özelliklere açık, mevcut kodun değiştirilmesine kapalı olsun. |
| **L** – Liskov Substitution (Yerine Geçme) | `Lamba`, `Klima` ve `GuvenlikSistemi` aynı `List<Cihaz>` içinde tutulur ve hepsi `Cihaz` gibi kullanılabilir (Ac, Kapat, BilgileriGoster). | Alt sınıflar, üst sınıfın beklendiği her yerde sorunsuz kullanılabilsin. |
| **I** – Interface Segregation (Arayüz Ayrımı) | `IAyarlanabilir` sadece ayarlanabilen cihazlara uygulanır. Güvenlik sistemi kullanmayacağı bir metodu uygulamak zorunda kalmaz. | Sınıflar ihtiyaç duymadıkları metotlara zorlanmasın. |
| **D** – Dependency Inversion (Bağımlılığın Tersine Çevrilmesi) | `CihazYoneticisi`, somut `KonsolBildirimServisi`'ne değil, soyut `IBildirimServisi`'ne bağlıdır. Servis constructor üzerinden verilir. | Üst seviye sınıflar alt seviye detaylara değil, soyutlamalara bağlı olsun. |