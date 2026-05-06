class Item
{
    public string judul;
    public int tahun;

    public Item(string judul, int tahun)
    {
        this.judul = judul;
        this.tahun = tahun;
    }

    public virtual void Deskripsi()
    {
        Console.WriteLine($"Item berjudul {judul} diterbitkan pada tahun {tahun}");
    }

    public void InfoItem()
    {
        Console.WriteLine($"=== INFO ITEM ===\nJudul : {judul}\nTahun terbit: {tahun}");
    }

}

class Buku : Item
{
    public string penulis;

    public Buku(string penulis, string judul, int tahun) : base(judul, tahun)
    {
        this.penulis = penulis;
    }

    public void CekPenulis()
    {
        Console.WriteLine($"{penulis} adalah seorang penulis buku yang berjudul {judul}");
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"Buku berjudul {judul} diterbitkan tahun {tahun} ditulis oleh {penulis}");
    }
}

class Majalah : Item
{
    public string edisi;

    public Majalah(string edisi, string judul, int tahun) : base(judul, tahun)
    {
        this.edisi = edisi;
    }

    public void InfoEdisi()
    {
        Console.WriteLine($"Edisi : {edisi}");
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"Majalah dengan judul {judul} edisi ke {edisi} diterbitkan pada tahun {tahun}");
    }
}

class Novel : Buku
{
    public Novel(string penulis, string judul, int tahun) : base(penulis, judul, tahun)
    {
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"Novel {judul} karangan {penulis} terbitan tahun {tahun}");
    }

    public void BacaSinopsis()
    {
        Console.WriteLine($"Sinopsis dari Novel berjudul {judul} adalah....");
    }

    public void TampilkanIlustrasi()
    {
        Console.WriteLine($"Cerita novel {judul} dapat di ilustrasikan dengan....");
    }
}

class Komik : Buku
{
    public Komik(string penulis, string judul, int tahun) : base(penulis, judul, tahun)
    {
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"Komik {judul} karya {penulis} diterbitkan tahun {tahun}"); ;
    }

    public void BacaSinopsis()
    {
        Console.WriteLine($"{judul} karya {penulis} menceritakan tentang....");
    }

    public void TampilkanIlustrasi()
    {
        Console.WriteLine($"Jalan cerita komik {judul} dapat di ilustrasikan dengan....");
    }
}

class MajalahAnak : Majalah
{
    public MajalahAnak(string edisi, string judul, int tahun) : base(edisi, judul, tahun)
    {
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"Majalah anak {judul} edisi {edisi} rilis pada tahun {tahun}");
    }

    public void KategoriAnak()
    {
        Console.WriteLine($"Majalah {judul} masuk kedalam kategori anak");
    }
}

class MajalahTeknologi : Majalah
{
    public MajalahTeknologi(string edisi, string judul, int tahun) : base(edisi, judul, tahun)
    {
    }

    public override void Deskripsi()
    {
        Console.WriteLine($"Majalah Teknologi berjudul {judul} edisi {edisi} diterbitkan tahun {tahun}"); 
    }

    public void TopikTeknologi()
    {
        Console.WriteLine($"Topik dari majalah teknologi {judul} yaitu tentang...");
    }
}

class Perpustakaan
{
    public List<Item> Koleksi = new List<Item>();

    public void TambahItem(Item item)
    {
        Koleksi.Add(item);
    }

    public void DaftarItem()
    {
        foreach (Item item in Koleksi)
        {
            item.Deskripsi();
        }
    }
}

class Program()
{
    public static void Main(string[] args)
    {
        Perpustakaan koleksi = new Perpustakaan();
        Buku buku1 = new Buku("Andrea Hirata", "Sang Pemimpi", 2006);
        Novel novel1 = new Novel("Tere Liye", "Sepotong Hati yang Baru", 2012);
        Komik komik1 = new Komik("Stan Lee", "The Avengers", 1963);
        Majalah majalah1 = new Majalah("Maret", "Kebunku Penuh Polisi", 2026);
        MajalahAnak majalahanak1 = new MajalahAnak("Spesial", "Kumpulan Dongeng Indah Bobo", 2011);
        MajalahTeknologi majalahteknologi1 = new MajalahTeknologi("April", "Info Komputer", 2026);

        koleksi.TambahItem(buku1);
        koleksi.TambahItem(novel1);
        koleksi.TambahItem(komik1);
        koleksi.TambahItem(majalah1);
        koleksi.TambahItem(majalahanak1);
        koleksi.TambahItem(majalahteknologi1);

        koleksi.DaftarItem();

        //MEMANGGIL METHODE KHUSUS
        novel1.BacaSinopsis();
        komik1.TampilkanIlustrasi();
        majalahanak1.KategoriAnak();
        majalahteknologi1.TopikTeknologi();
    }
}