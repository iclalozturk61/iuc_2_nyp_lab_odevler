
using System.Dynamic;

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

    public virtual void BilgileriGoster()
    {
        Console.Write("Cihaz kimliği:" + Kimlik + ", cihaz adı:" + Ad + ", cihaz durumu: ");
        if (AcikMi){
            Console.WriteLine("açık");
            return;
        }
        Console.WriteLine("kapalı");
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
        if(deger>=0 && deger <=  100)
        {
            Parlaklik = deger;
            return true;
        } 
        else{
            throw new InvalidOperationException($"Lamba parlaklık değeri yanlış girildi");
        }
    }

    public override void BilgileriGoster()
    {
        Console.Write("Cihaz kimliği:" + Kimlik + ", cihaz adı:" + Ad + "Cihaz Türü: Lamba" + " cihaz durumu: ");
        if (AcikMi){
            Console.WriteLine("açık");
            return;
        }
        Console.WriteLine("kapalı");   
    }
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

    public override void BilgileriGoster()
    {
        Console.Write("Cihaz kimliği:" + Kimlik + ", cihaz adı:" + Ad + "Cihaz Türü: Klima" + " cihaz durumu: ");
        if (AcikMi){
            Console.WriteLine("açık");
            return;
        }
        Console.WriteLine("kapalı");   
    }
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string kimlik, string ad): base(kimlik, ad){}

    public override void BilgileriGoster()
    {
        Console.Write("Cihaz kimliği:" + Kimlik + ", cihaz adı:" + Ad + "Cihaz Türü: Guvenlik Sistemi" + " cihaz durumu: ");
        if (AcikMi){
            Console.WriteLine("açık");
            return;
        }
        Console.WriteLine("kapalı");   
    }
}

class Program
{
    static void Main()
    {
        // Başlangıçta sistemde birkaç cihaz var (hepsi kapalı başlar - madde 4)
        List<Cihaz> cihazlar = new List<Cihaz>();
        cihazlar.Add(new Lamba("1", "Salon Lambası"));
        cihazlar.Add(new Klima("2", "Yatak Odası Kliması"));
        cihazlar.Add(new GuvenlikSistemi("3", "Ev Alarmı"));

        bool devam = true;
        while (devam)
        {
            Console.WriteLine();
            Console.WriteLine("--- AKILLI EV ---");
            Console.WriteLine("1 - Cihazları listele");
            Console.WriteLine("2 - Yeni cihaz ekle");
            Console.WriteLine("3 - Cihaz aç");
            Console.WriteLine("4 - Cihaz kapat");
            Console.WriteLine("5 - Cihaz ayarla");   // madde 8
            Console.WriteLine("0 - Çıkış");
            Console.Write("Seçiminiz: ");
            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    Listele(cihazlar);
                    break;
                case "2":
                    CihazEkle(cihazlar);
                    break;
                case "3":
                    CihazAcKapat(cihazlar, true);
                    break;
                case "4":
                    CihazAcKapat(cihazlar, false);
                    break;
                case "5":
                    CihazAyarla(cihazlar);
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
    }

    // Kimliğe göre cihaz bulur, yoksa null döner
    static Cihaz Bul(List<Cihaz> cihazlar, string kimlik)
    {
        foreach (Cihaz c in cihazlar)
        {
            if (c.Kimlik == kimlik)
                return c;
        }
        return null;
    }

    // Madde 11: lamba için parlaklık, klima için sıcaklık, güvenlik için durum
    static void Listele(List<Cihaz> cihazlar)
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
                Console.WriteLine("   Parlaklık: %" + lamba.Parlaklik);
            else if (c is Klima klima)
                Console.WriteLine("   Hedef sıcaklık: " + klima.HedefSicaklik + " °C");
        }
    }

    static void CihazEkle(List<Cihaz> cihazlar)
    {
        Console.Write("Kimlik: ");
        string kimlik = Console.ReadLine();

        if (Bul(cihazlar, kimlik) != null)
        {
            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten var!");
            return;
        }

        Console.Write("Ad: ");
        string ad = Console.ReadLine();

        Console.WriteLine("Tür seçin: 0 - Lamba, 1 - Klima, 2 - Güvenlik Sistemi");
        Console.Write("Tür: ");
        string tur = Console.ReadLine();

        try
        {
            Cihaz yeni;
            switch (tur)
            {
                case "0":
                    yeni = new Lamba(kimlik, ad);
                    break;
                case "1":
                    yeni = new Klima(kimlik, ad);
                    break;
                case "2":
                    yeni = new GuvenlikSistemi(kimlik, ad);
                    break;
                default:
                    Console.WriteLine("Hata: Geçersiz tür!");
                    return;
            }

            cihazlar.Add(yeni);
            Console.WriteLine("Cihaz eklendi.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Hata: " + ex.Message);
        }
    }

    static void CihazAcKapat(List<Cihaz> cihazlar, bool ac)
    {
        Console.Write("Cihaz kimliği: ");
        string kimlik = Console.ReadLine();

        Cihaz cihaz = Bul(cihazlar, kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı!");
            return;
        }

        // Madde 12: Ac/Kapat parlaklık ve sıcaklığa dokunmadığı için ayar korunur
        if (ac)
        {
            cihaz.Ac();
            Console.WriteLine(cihaz.Ad + " açıldı.");
        }
        else
        {
            cihaz.Kapat();
            Console.WriteLine(cihaz.Ad + " kapatıldı.");
        }
    }

    // Madde 9 ve 10
    static void CihazAyarla(List<Cihaz> cihazlar)
    {
        // Önce cihaz kimliği alınır
        Console.Write("Cihaz kimliği: ");
        string kimlik = Console.ReadLine();

        // Cihaz bulunamazsa kullanıcı bilgilendirilir
        Cihaz cihaz = Bul(cihazlar, kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı!");
            return;
        }

        // Güvenlik sistemi ayarlanabilir değil
        if (!(cihaz is IAyarlanabilir ayarlanabilir))
        {
            Console.WriteLine("Hata: " + cihaz.Ad + " ayarlanabilir bir cihaz değil!");
            return;
        }

        // Kapalı lamba veya klima ayarlanamaz
        if (!cihaz.AcikMi)
        {
            Console.WriteLine("Hata: Cihaz kapalı. Ayarlamak için önce açınız.");
            return;
        }

        // Lamba ise parlaklık, klima ise hedef sıcaklık istenir
        if (cihaz is Lamba)
            Console.Write("Yeni parlaklık (1-100): ");
        else
            Console.Write("Yeni hedef sıcaklık (16-30): ");

        string girdi = Console.ReadLine();
        int deger;
        if (!int.TryParse(girdi, out deger))
        {
            Console.WriteLine("Hata: Sayı girmelisiniz. Mevcut değer korundu.");
            return;
        }

        // Madde 10: geçersiz değerde Ayarla exception fırlatır, mevcut değer değişmez
        try
        {
            ayarlanabilir.Ayarla(deger);
            Console.WriteLine(cihaz.Ad + " ayarlandı.");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine("Hata: " + ex.Message + ". Mevcut değer korundu.");
        }
    }
}