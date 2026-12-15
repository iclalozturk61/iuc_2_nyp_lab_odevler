using System;
using System.Collections.Generic;
using System.IO;

abstract class Cihaz
{
    public string Kimlik{get;set;}
    public string Ad{get;set;}

    public bool AcikMi{get; private set;}

    public Cihaz(string k, string a)
    {
        if (string.IsNullOrWhiteSpace(k))
            throw new ArgumentException("kimlik boş olamaz");
        if (string.IsNullOrWhiteSpace(a))
            throw new ArgumentException("ad boş olamaz");
        Kimlik = k;
        Ad = a;
        AcikMi = false;

    }
    
    public void Ac()
    {
        AcikMi = true;
    }
    public void Kapat()
    {
        AcikMi = false;
    }
    public abstract string TurAdi { get; }

    public virtual void BilgileriGoster()
    {
        string durum = AcikMi ? "açık" : "kapalı";
       Console.WriteLine("Kimlik: " + Kimlik + ", Ad: " + Ad + ", Tür: " + TurAdi + ", Durum: " + durum);
    }
    
}

interface IAyarlanabilir
{
    bool Ayarla (int deger);
}

class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik {get; private set;}
    public Lamba(string kimlik, string ad): base(kimlik, ad)
    {
        Parlaklik = 50;
    }
    public bool Ayarla(int deger)
    {
        if(deger>0 && deger <=  100)
        {
            Parlaklik = deger;
            return true;
        } 
        else{
            throw new InvalidOperationException($"Lamba parlaklık değeri yanlış girildi");
        }
    }

    public override string TurAdi => "Lamba";
}

class Klima : Cihaz, IAyarlanabilir
{
    public int HedefSicaklik {get; private set;}
    public Klima(string kimlik, string ad): base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }
    public bool Ayarla(int deger)
    {
        if(deger>=16 && deger <= 30)
        {
            HedefSicaklik = deger;
            return true;
        } 
        else{
            throw new InvalidOperationException($"Klima hedef sicaklik değeri yanlış girildi");
        }
    }

    public override string TurAdi => "Klima";
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string kimlik, string ad): base(kimlik, ad){}

     public override string TurAdi => "Güvenlik Sistemi";
}

interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine("[BİLDİRİM] " + mesaj);
    }
}

interface IKayitServisi
{
    void Kaydet(string mesaj);
    List<string> GecmisiOku();
}

class DosyaKayitServisi : IKayitServisi
{
    private readonly string dosyaYolu;

    public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
    {
        this.dosyaYolu = dosyaYolu;
    }

    public void Kaydet(string mesaj)
    {
        string satir = "[" + DateTime.Now.ToString("yyy-MM-dd HH:mm:ss") + "]" + mesaj;
        File.AppendAllText(dosyaYolu, satir + Environment.NewLine);
    }

    public List<string> GecmisiOku()
    {
        if(!File.Exists(dosyaYolu))
            return new List<string>();
        return new List<string>(File.ReadAllLines(dosyaYolu));
    }
}

interface ISenaryo
{
    string Ad {get;}
    void Uygula(IEnumerable<Cihaz> cihazlar); //üzerinde gezinebileceğini ifade ediyor, böylelikle ekleme de yapılamaz.
}

class EvdenCikisSenaryosu : ISenaryo
{
    public string Ad => "Evden Çıkış";

    public void Uygula(IEnumerable<Cihaz> cihazlar)
        {
            foreach (Cihaz c in cihazlar)
            {
                if (c is Lamba || c is Klima)
                    c.Kapat();
                else if (c is GuvenlikSistemi)
                    c.Ac();
            }
    }
    
}

class GeceSenaryosu : ISenaryo
{
    public string Ad => "Gece";
    public void Uygula(IEnumerable<Cihaz> cihazlar)
    {
        foreach (Cihaz c in cihazlar)
            {
                if (c is Lamba)
                    c.Kapat();
                else if (c is Klima klima)
                {
                    klima.Ac();
                    klima.Ayarla(22);
                }
                else if (c is GuvenlikSistemi)
                    c.Ac();
            }
    }
}


class CihazYoneticisi
{
    private List<Cihaz> cihazlar = new List<Cihaz>();
    private IBildirimServisi bildirimServisi;
    private IKayitServisi kayitServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi, IKayitServisi kayitServisi)
    {
        this.bildirimServisi = bildirimServisi;
        this.kayitServisi = kayitServisi;
    }

    public Cihaz Bul(string kimlik)
    {
        foreach (Cihaz c in cihazlar)
        {
            if (c.Kimlik == kimlik)
                return c;
        }
        return null;
    }

    private Cihaz BulYoksaHata(string kimlik)
    {
        Cihaz cihaz = Bul(kimlik);
        if(cihaz == null)
            throw new InvalidOperationException("Bu kimliğe sahip bir cihaz bulunamadı");
        return cihaz;
    }

    public void Ekle(Cihaz cihaz)
    {
        if(Bul(cihaz.Kimlik) != null)
            throw new InvalidOperationException("Bu kimliğe sahip bir cihaz zaten var");

        cihazlar.Add(cihaz);
        string mesaj = cihaz.Ad + " (" + cihaz.TurAdi + ") eklendi.";
        bildirimServisi.BildirimGonder(mesaj);
        kayitServisi.Kaydet(mesaj); 
   }

    public void Listele()
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Kayıtlı cihaz yok.");
            return;
        }

        foreach (Cihaz c in cihazlar)
        {
            c.BilgileriGoster();

            if (c is Lamba lamba)
                Console.WriteLine("     Parlaklık: %"+ lamba.Parlaklik);
            else if (c is Klima klima)
                Console.WriteLine("     Hedef sıcaklık: "+ klima.HedefSicaklik + " C");
        }
    }

    public void Ac(string kimlik)
    {
        Cihaz cihaz = BulYoksaHata(kimlik);
        cihaz.Ac();
        string mesaj = cihaz.Ad + " açıldı.";
        bildirimServisi.BildirimGonder(mesaj);
        kayitServisi.Kaydet(mesaj); 
    }

    public void Kapat(string kimlik)
    {
        Cihaz cihaz = BulYoksaHata(kimlik);
        cihaz.Kapat();
        string mesaj = cihaz.Ad + " kapatıldı.";
        bildirimServisi.BildirimGonder(mesaj);
        kayitServisi.Kaydet(mesaj);
    }

    public void Ayarla(string kimlik, int deger)
    {
        Cihaz cihaz = BulYoksaHata(kimlik);

        if(!(cihaz is IAyarlanabilir ayarlanabilir))
            throw new InvalidOperationException(cihaz.Ad + " ayarlanabilir bir cihaz değil");

        if(!cihaz.AcikMi)
            throw new InvalidOperationException(cihaz.Ad + " kapalı, önce açın");
            
        ayarlanabilir.Ayarla(deger);

        string mesaj;
        if (cihaz is Lamba)
            mesaj = cihaz.Ad + " parlaklığı %" + deger + " olarak ayarlandı.";
        else
            mesaj = cihaz.Ad + " " + deger + " °C'ye ayarlandı.";

        bildirimServisi.BildirimGonder(mesaj);
        kayitServisi.Kaydet(mesaj);
    }

    public void SenaryoCalistir(ISenaryo senaryo)
    {
        senaryo.Uygula(cihazlar);
        string mesaj = senaryo.Ad + " senaryosu çalıştırıldı";
        bildirimServisi.BildirimGonder(mesaj);
        kayitServisi.Kaydet(mesaj);
    }

    public void GecmisiGoster()
    {
        List<string> kayitlar = kayitServisi.GecmisiOku();
        if (kayitlar.Count == 0)
        {
            Console.WriteLine("Henuz kayıt bulunmamaktadır.");
            return;
        }
        Console.WriteLine("--- geçmiş ---");
        foreach(string satir in kayitlar)
            Console.WriteLine(satir);
    }

    
}

class Program
{
    static void Main()
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        IKayitServisi kayitServisi = new DosyaKayitServisi();
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi, kayitServisi);

        List<ISenaryo> senaryolar = new List<ISenaryo>
        {
            new EvdenCikisSenaryosu(),
            new GeceSenaryosu()
        };
        yonetici.Ekle(new Lamba("1", "Salon Lambası"));
        yonetici.Ekle(new Klima("2", "Salon Kliması"));
        yonetici.Ekle(new GuvenlikSistemi("3", "Güvenlik Sistemi"));

        bool devam = true;
        while (devam)
        {
            Console.WriteLine();
            Console.WriteLine("--- AKILLI EV ---");
            Console.WriteLine("1 - Cihazları listele");
            Console.WriteLine("2 - Yeni cihaz ekle");
            Console.WriteLine("3 - Cihaz aç");
            Console.WriteLine("4 - Cihaz kapat");
            Console.WriteLine("5 - Cihaz ayarla");
            Console.WriteLine("6 - Senaryo çalıştır");
            Console.WriteLine("7 - İşlem geçmişini göster");
            Console.WriteLine("0 - Çıkış");
            Console.Write("Seçiminiz: ");
            string secim = Console.ReadLine();

            try
            {
                switch (secim)
                {
                    case "1":
                        yonetici.Listele();
                        break;
                    case "2":
                        CihazEkleMenu(yonetici);
                        break;
                    case "3":
                        Console.Write("Cihaz kimliği: ");
                        yonetici.Ac(Console.ReadLine());
                        break;
                    case "4":
                        Console.Write("Cihaz kimliği: ");
                        yonetici.Kapat(Console.ReadLine());
                        break;
                    case "5":
                        CihazAyarlaMenu(yonetici);
                        break;
                    case "6":
                        SenaryoMenu(yonetici, senaryolar);
                        break;
                    case "7":
                        yonetici.GecmisiGoster();
                        break;
                    case "0":
                        devam = false;
                        Console.WriteLine("Çıkış yapıldı.");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim!");
                        break;
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Hata: " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Hata: " + ex.Message);
            }
        }
    }

    static void CihazEkleMenu(CihazYoneticisi yonetici)
    {
        Console.Write("Kimlik: ");
        string kimlik = Console.ReadLine();
        Console.Write("Ad: ");
        string ad = Console.ReadLine();
        Console.WriteLine("Tür seçin: 0 - Lamba, 1 - Klima, 2 - Güvenlik Sistemi");
        Console.Write("Tür: ");
        string tur = Console.ReadLine();

        Cihaz yeni;
        switch (tur)
        {
            case "0": yeni = new Lamba(kimlik, ad); break;
            case "1": yeni = new Klima(kimlik, ad); break;
            case "2": yeni = new GuvenlikSistemi(kimlik, ad); break;
            default:
                Console.WriteLine("Hata: Geçersiz tür!");
                return;
        }

        yonetici.Ekle(yeni);
    }

    static void CihazAyarlaMenu(CihazYoneticisi yonetici)
    {
        Console.Write("Cihaz kimliği: ");
        string kimlik = Console.ReadLine();

        // Sadece doğru soruyu sormak için cihazın türüne bakıyoruz
        Cihaz cihaz = yonetici.Bul(kimlik);

        if (cihaz == null)
        {
            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı");
            return;
        }
        if (!(cihaz is IAyarlanabilir))
        {
            Console.WriteLine("Hata: " + cihaz.Ad + " ayarlanabilir bir cihaz değil");
            return;
        }

        if (cihaz is Lamba)
            Console.Write("Yeni parlaklık (1-100): ");
        else
            Console.Write("Yeni hedef sıcaklık (16-30): ");
            
        int deger;
        if (!int.TryParse(Console.ReadLine(), out deger))
        {
            Console.WriteLine("Hata: Sayı girmelisiniz. Mevcut değer korundu.");
            return;
        }

        // Bulunamama, ayarlanamama, kapalı olma ve geçersiz değer kontrollerini yönetici yapar
        yonetici.Ayarla(kimlik, deger);
    }

    static void SenaryoMenu(CihazYoneticisi yonetici, List<ISenaryo> senaryolar)
    {
        Console.WriteLine("Senaryolar");
        for (int i = 0; i <senaryolar.Count; i++)
            Console.WriteLine((i+1) + "-" +  senaryolar[i].Ad);
        
        Console.WriteLine("Seçiminiz");
        int secim;
        if(!int.TryParse(Console.ReadLine(), out secim) || secim < 1 || secim > senaryolar.Count)
        {
            Console.WriteLine("Hata: Geçersiz senaryo seçimi!");
            return;
        }

        yonetici.SenaryoCalistir(senaryolar[secim - 1]);
    }
}

