using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace String
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region String
            //string; referans türlü olduğu halde programlama dilinde bir keyword barındıran tek değerdir.
            //string in değeri heap te tutulur.


            #endregion
            #region Null-empty Durumları,Farkları
            #region Null
            //Bir değişke herhangi bir alan tahsis etmediği anlamına gelir.
            //Arsa yok
            //Değer türlü değişkenler null olamazlar nullable yapmamız lazım
            // type ın yanına ? koyarak yaparız
            //int? p = null;

            //Null olan bir değer üzerinde işlem yapmaya çalışılıdığında runtime da hata verir lakin empty de vermez
            #endregion
            #region Empty
            //Bir değişken/nullable/referans eger ki null alıyorsa bu durum ilgili değişkenin alan tahsisinde bulunduğu fakat değer yok anlamına gelir.
            //Arsa var ev yok

            //Empty dediğimizde string e "" değerinin verilmesi gelsin yeter!!!
            #endregion
            #endregion
            #region IsNullOrEmpty
            //Elimizdeki string ifadelerin işleme tabi tutulmadan önce kesinlikle kontrol edilmesi lazımdır

            //string u = "";
            //if (string.IsNullOrEmpty(u)){

            //}



            #endregion
            #region IsNullOrWhiteSpace
            //elimizideki string ifadenin null,empty yahut boşluk karakterlerinden ibaret olup olmama durumunu kontrol eder

            // string x = "     " whitespace örneği
            //if(string.IsNullOrWhiteSpace(x)
            #endregion
            //string ler aslında charlardan oluşan dizidir aslında bu yüzden referans türlüdürler.
            //Hatta bunlar char dizileri oldugu icin indexer ile indexlere karsılık gelen char ları bulabiliriz.
            //Ama özünde stringtir dizi olarak düşünmemek lazımdır.
            #region String ifadelerde + Operatörü
            //Birleştirme görevi görür.
            #endregion
            #region String Formatlama
            string isim = "Hakan", soyisim = "guvenc", tcno = "12345678910";
            int yas = 28;
            bool medenihal = true;
            //formatlandırmayı üstteki bilgileri alttaki boşluklara yerleştirmek için kullanırız.
            Console.WriteLine("TC No : ........ olan ..... ...... şahsın bilgileri | Yas : .. | Medeni Hal : ..");
            #region + operatörü ile formatlama
            Console.WriteLine("TC No :" + tcno + "  olan " + isim + "" + soyisim + " şahsın bilgileri | Yas : " + yas + " | Medeni Hal : " + (medenihal ? "Evli" : "bekar"));
            //bu operasyon oldukca maliyetlidir genelde kullanmayız.
            #endregion
            #region string.Format
            string sonuc = string.Format("TC No : {0} olan {1} {2} şahsın bilgileri | Yas : {3} | Medeni Hal : {4}", tcno, isim, soyisim, yas, medenihal ? "evli" : "bekar");
            Console.WriteLine(sonuc);
            #endregion
            #region $(String Interpolation)(c# 6.0) //En iyisi
            //string ifadenin başına $ işareti koyarız ve içine değerleri yerleştiririz
            Console.WriteLine($"TC No : {tcno} olan {isim} {soyisim} şahsın bilgileri | Yas : {yas} | Medeni Hal : {(medenihal ? "evli" : "bekar")}");

            #endregion
            #endregion
            #region String Kacıs(Escape) Karakterleri 

            #endregion
            #region @(Verbatim Strings) Operatörü
            #region 1.Kullanım
            //örneğin void,class gibi metot yapılanma isimlerini illa değişken ismi yapıcam dersen başına @ operatörünü koyabilirsin.

            #endregion
            #region 2.Kullanım
            string metin = "fsfaasafsasa" +
                "sdasdasdasda" +
                "sadsdasdsda" +//normalde alt satıra geçmek istediğimzide böyle kendi + koyar biz bunu tercih etmeyiz!
                "sasdasdasadsda"
                ;
            string metin2 = @"asdasdsasda
                        sdasdasdasadsda
                        sadsdasdasda  
                        sdasdasdasda";//böyle @ operatörünü kullanabiriz!!!
            #endregion
            //string interpolation $ ile beraber kullanılabilir fakat önce @ 
            #endregion
            #region String Fonksiyonları
            string metinf = "laylaylom galiba sana göre sevmeler";
            #region Contains
            //ilgili string değerin içinde istediğimiz değer geçiyormu
            bool sonuc1=metinf.Contains("sana");//true döner fakat baş harfi büyük olsaydı false
            #endregion
            #region StartsWith
            //ilgili metinin verilen değerle başlayıp başlamama durmunu kontrol eder.
            #endregion
            #region EndsWith
            //ilgili metinin verilen değerle sonlanıp sonlanmadığını kontrol eder boolean deger döndürür startswith gibi
            #endregion
            #region Equals
            //elimizdeki metinsel ifade ile herhangi bir ifadenin değersel olarak eşit mi oldugunu kontrol eder bool sonuc dondurur.
            #endregion
            #region Compare
            //metinsel ifadeleri karşılaştırmamızı ve sonuc olarak int turde deger elde etmemzi saglar

            //asagıdaki degerler donerse
            //0 : Her iki deger birbirine esittir
            //1 : Soldaki sagdakinden alfanumerşk olarak buyuktur.
            //-1 : Soldaki sagdakinden alfanumerşk olarak kucuktur.

            Console.WriteLine(string.Compare(metinf,"z"));//-1 doner. z l den alfanumerik oldugu icin
            Console.WriteLine(string.Compare(metinf, "a"));//1 doner
            Console.WriteLine(string.Compare(metinf, metinf));//0 doner
            #endregion
            #region IndexOf (Önemli)
            //verilen değerin string ifade içinde olup olmadığını geriye int döndüren bir fonksiyondur.
            //Geriye int olarak indexNo yu döndürür!

            //IndexOf ilk eşleşen degerin index ini dondurur.

            #endregion
            #region Insert
            //Elimizdeki metinsel ifadeye bir deger dahil etmemizi/eklememizi saglayan bir fonksiyondur.

            //  string eklenmisMetin = metin.Insert(17, "merhaba"); 17. indexe merhaba yı ekler.

            #endregion
            #region Remove
            //Metinsel ifadede indexel olarak verilen deger aralıgını silen fonksiyondur.

            Console.WriteLine(metinf.Remove(5));// 5. indexten sonraki tum degerleri sil
            Console.WriteLine(metinf.Remove(5,10));//5.indexten basla 10 adet sil...

            #endregion
            #region Replace
            //Elimizdeki metinsel ifadede belirtilen degerleri yahut karakterleri,belirtilen diger degerler ya da karakterler ile degistirmemizi saglar

            //Console.WriteLine(metinf.Replace("a", "b"));// bütün a ları b ile degistirir.
            #endregion
            #region Split (Önemli)
            //Metinsel ifadeyi veriğimiz ifadeyi/leri ayraç olarak kullanır ve ve o ayraçları kullanarak hepsini string dizisinin elemanları olarak getirir.

            #endregion
            #region Substring (En Önemlisi)
            //Metinsel ifadenin belirli bir aralıgnı elde etmemizi saglar.
            Console.WriteLine(metinf.Substring(5));//5. indexten sonuna kadar tum degerleri getir.
            Console.WriteLine(metinf.Substring(5,10));//5.indexten başlayacak 10 karakter getir.

            #endregion
            #region ToLower
            //tum karkterlri kucultur
            #endregion
            #region Toupper
            //tum karkterleri buyuk harflere cevirir.
            #endregion
            #region Trim (Önemli)
            //Metinsel ifadelerin varsa solundaki ve sagındaki bosluk karakterlerini temizleyen bir fonksiyondur.

            #endregion
            #region TrimEnd
            //sagındaki boslukları temizler
            #endregion
            #region TrimStart
            //Baslangıctaki boslukları siler
            #endregion


            #region Örnekler
            #region 1.
            //Adınızı ilkten 3.Soyadımızın sondan 5.karakterini getirelim
            string adsoyad = "Hakan Guvenc";
            Console.WriteLine(adsoyad[2]);
            Console.WriteLine(adsoyad[adsoyad.Length - 5]);
            #endregion
            #region 2.
            //Girilen metinin içinde kaç adet "n" karakterinin geçtiğini hesaplayalım
            //Console.WriteLine("Lütfen bir metin giriniz");
            //string metin = Console.ReadLine();
            //int adet = 0;
            //for (int i = 0; i < metin.Length; i++)
            //{
            //    if (metin[i] == 'n')
            //    {
            //        adet++;
            //    }
            //    Console.WriteLine(adet);
            //}
            #endregion
            #region 3.

            ////Girilen metindeki Kelime sayısını hesaplayalım
            //Console.WriteLine("Lütfen bir metin giriniz");
            //string metin = Console.ReadLine();
            //int adet = 0;
            ////1.çözüm
            //string[] kelimeler = metin.Split(' ');
            //Console.WriteLine(kelimeler.Length);
            #endregion
            #endregion
            #endregion
        }
    }
}
