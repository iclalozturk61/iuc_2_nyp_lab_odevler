# Akıllı Ev Simülatörü

## Projenin Amacı
Bir evdeki akıllı cihazları (lamba, klima, güvenlik sistemi) konsol üzerinden yöneten bir C# uygulamasıdır. Cihazlar tek tek veya hazır otomasyon senaryolarıyla kontrol edilebilir. Yapılan önemli işlemler bir dosyaya kaydedilir.

## Temel Özellikler
- **Cihaz listeleme:** Kayıtlı tüm cihazların türü, durumu ve ayar değerleri gösterilir.
- **Cihaz ekleme:** Lamba, klima veya güvenlik sistemi eklenebilir. Aynı kimlik iki kez eklenemez.
- **Cihaz açma / kapatma**
- **Cihaz ayarlama:** Lamba parlaklığı (%1–100) ve klima hedef sıcaklığı (16–30 °C) ayarlanabilir. Geçersiz değerde önceki değer korunur.
- **Senaryo çalıştırma:**
  - *Evden Çıkış:* Tüm lambalar ve klimalar kapanır, güvenlik sistemi açılır.
  - *Gece:* Lambalar kapanır, klima açılıp 22 °C'ye ayarlanır, güvenlik sistemi açılır.
- **İşlem geçmişi:** Cihaz ekleme, açma, kapatma, ayarlama ve senaryo çalıştırma işlemleri tarih ve saatle birlikte `islem_gecmisi.txt` dosyasına eklenir. Program yeniden başlatıldığında eski kayıtlar silinmez.
- **Hata yönetimi:** Olmayan kimlik, tekrar eden kimlik, geçersiz değer, kapalı veya ayarlanamayan cihaz, geçersiz menü/senaryo seçimi ve sayı yerine metin girilmesi durumlarında program kapanmaz, kullanıcıya hata mesajı gösterilir.

## Kullanılan OOP Kavramları
- **Kalıtım:** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları `Cihaz` sınıfından türetilmiştir.
- **Soyutlama:** `Cihaz` soyut (abstract) bir sınıftır. `IAyarlanabilir`, `IBildirimServisi`, `IKayitServisi` ve `ISenaryo` interface'leri kullanılmıştır.
- **Kapsülleme:** `AcikMi`, `Parlaklik` ve `HedefSicaklik` özellikleri `private set` ile korunur. Değerler yalnızca kontrollü metotlarla (`Ac`, `Kapat`, `Ayarla`) değiştirilebilir.
- **Polimorfizm:** Her cihaz `TurAdi` özelliğini kendine göre override eder. Senaryolar `ISenaryo` interface'i üzerinden, hangi senaryo olduğu bilinmeden çalıştırılır.

## Kullanılan SOLID Prensipleri
- **S – Tek Sorumluluk:** Dosya işlemleri yalnızca `DosyaKayitServisi`, bildirimler `KonsolBildirimServisi`, cihaz yönetimi `CihazYoneticisi` tarafından yapılır. Cihaz sınıfları dosya işlemi yapmaz.
- **O – Açık/Kapalı:** Yeni bir senaryo eklemek için yalnızca `ISenaryo`'yu uygulayan yeni bir sınıf yazıp listeye eklemek yeterlidir. Menü kodu değişmez.
- **L – Liskov Yerine Geçme:** Her cihaz türü, `Cihaz` beklenen her yerde sorunsuz kullanılabilir.
- **I – Interface Ayrımı:** Ayarlama özelliği ayrı bir `IAyarlanabilir` interface'indedir. `GuvenlikSistemi` kullanmadığı bir `Ayarla` metodunu uygulamak zorunda kalmaz.
- **D – Bağımlılığın Tersine Çevrilmesi:** `CihazYoneticisi`, somut sınıflara değil `IBildirimServisi` ve `IKayitServisi` soyutlamalarına bağlıdır. Bu servisler constructor üzerinden verilir.

## Final Kontrolü (Ekran Görüntüleri)

### 1. Lambayı açınız ve parlaklığı %70 yapınız.
![Lamba parlaklığı %70](ekran_goruntuleri/1_lamba_parlaklik_70.png)

### 2. Klimayı açınız ve sıcaklığı 22 °C yapınız.
![Klima 22 °C](ekran_goruntuleri/2_klima_22_derece.png)

### 3. Klimaya 35 °C girmeyi deneyiniz ve önceki değerin değişmediğini kontrol ediniz.
Hata mesajı gösterildi, program kapanmadı. Listelemede hedef sıcaklık hâlâ 22 °C.

![Klimaya geçersiz değer girilmesi](ekran_goruntuleri/3_klima_gecersiz_deger.png)

### 4. Lambayı kapatıp tekrar açınız ve parlaklığın %70 kaldığını kontrol ediniz.
![Lamba kapatılıp açıldıktan sonra parlaklık %70](ekran_goruntuleri/4_lamba_kapat_ac.png)

### 5. Evden Çıkış senaryosunu çalıştırınız.
![Evden Çıkış senaryosu](ekran_goruntuleri/5_evden_cikis_senaryosu.png)

### 6. Lambaların ve klimaların kapandığını, güvenlik sisteminin açıldığını kontrol ediniz.
![Senaryo sonrası cihaz durumları](ekran_goruntuleri/6_senaryo_sonrasi_durum.png)

### 7. İşlem geçmişini görüntüleyiniz.
![İşlem geçmişi](ekran_goruntuleri/7_islem_gecmisi.png)

### 8. Programı kapatıp tekrar açınız ve önceki kayıtların dosyada bulunduğunu kontrol ediniz.
Program yeniden başlatıldıktan sonra önceki oturumların kayıtları korunmuş, yeni kayıtlar dosyanın sonuna eklenmiştir.

![Yeniden başlatma sonrası işlem geçmişi](ekran_goruntuleri/8_yeniden_baslatma.png)

## Programın Çalıştırılması
.NET SDK yüklü olmalıdır.

```bash
dotnet run hafta4.cs
```

Menü:
```
1 - Cihazları listele
2 - Yeni cihaz ekle
3 - Cihaz aç
4 - Cihaz kapat
5 - Cihaz ayarla
6 - Senaryo çalıştır
7 - İşlem geçmişini göster
0 - Çıkış
```
