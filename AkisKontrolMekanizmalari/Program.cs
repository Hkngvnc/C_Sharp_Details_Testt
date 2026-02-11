using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace AkisKontrolMekanizmalari
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Akıs kontrol mekanızmaları info
            //Akış kontrol mekanizmaları, kodun akış esnasında belirli şartlara göre farklı yönlendirmeleri yapmamızı ve farklı algoritmaları/kodları/yapılanmları çalıştırmamızı sağlayan mekanizmalardır.
            //Yazılım kodunun akis sürecinde sarta göre yönlendirilmesini sağlamaktadır.
            //Algoritmalarda ciddi manada kullanılan yapılardır.

            //iki çeşit mekanizma türü vardır.//if-else//switch yapıları

            //Akıs kontrol mekanizmalarında if else yahut switch yapılanmaları aynı işi farklı şekilde yapmamızı sağlayan yapılanmalardır.
            //İkisi arasında teknik olarak fark olsada işleyiş açısından bir fark yoktur.
            #endregion
            #region Switch Case
            //Switch case, kodun akışında belirli bir şarta göre yönlendşrme yapmamızı sağlayan yapılanmadır.
            //Switch case yapılanması sadece bir değişkenin sadece eşitlik durumları kontrol ederken kullanılabilir.
            //Sadece eşitlik duruöu check edilecekse o zaman switch kullanılabilir.
            //büyüklük küçüklük durumunu kullanamayız sadece eşitlik.


            string adi = "Hakan";
            switch (adi)
            {//Switch parantezinde kontrol edilen deger bir değişken yahut sabit/statik değer olabilirken case bloklarındaki degerler kesinliklee sabit/statik olmalıdır caselerdeki degerler degiskenlerden alamaz!!!!

                case "Mehmet":
                    Console.WriteLine("Adı Mehmet");
                    break;
                case "Ayşe":
                    Console.WriteLine("adı ayşe");
                    break;
                case "Hilmi":
                    Console.WriteLine("Adı Hilmi");
                        break;
                default: 
                    Console.WriteLine("Hiçbiri değil"); 
                    break;
                    //caselerin sıralaması önemli değil çünkü eşitliğe bakıyoruz zaten.

 
 
            }

            #endregion
            #region when
            int satisTutari = 1000;
            switch(satisTutari)
            {
                case 1000 when (3 == 5)://bura doğrulanmaz çünkü when ve gibi çalışır
                    break;
                case 1000 when (3 == 3)://çalışır
                    break;

            }
            #endregion
            #region goto
            int i = 10;
            switch (i)
            {
                case 5:
                    Console.WriteLine(i*10);
                    break;
                case 6:
                    Console.WriteLine(i/5);
                    break;
                case 7:
                    //Console.WriteLine(i*10);
                    goto case 5;
                    //break yönlendirmeden sonra kalkar.
                case 10:
                    //Console.WriteLine(i*10);
                    goto case 5;

                    //kod tekrarı olduğu durumda goto kullanırız

                    //case7:
                    //case10:
                    //  goto case 5; şeklindede daha pratik şekilde yazabilriz.
            }
            #endregion
            #region Switch Expressions(c# 8.0)
            //int i = 10;
            //string isim = i switch//eğer i 5 e eşitse isim değerine hakan değerini atar.
            //{
            //    5 => "hakan"
            //    7 => "kaan"
            //    10 when 3 == 3 => "ayse"
            //} ;
            #endregion
            #region Tuple patterns
            //int s1 = 10;
            //int s2 = 20;
            //string mesaj = "";
            //switch (s1, s2)
            //{
            //    case (5, 10):
            //        mesaj="a"
            //            break;
            //    case(10,20):
            //        mesaj="b"
            //            break;

            //}
            //    string mesaj=(s1,s2) switch{

            //  (5,10) => "a"
            //  (10,20) => "b" } şeklindede olabilirdi.

            //Console.WriteLine(mesaj);
            #region tupe patterns when şartı

            #endregion
            #endregion
            #region if Yapısı !
            //if yapılanması, eliimizdeki bir değerin eşitlik durumuda dahil tüm karşılaştırmaları yapmamızı sağlayan ve sonuca göre akisi yönlendirmemizi saglayan bir yapılanmaldır.


            bool medeniHal = true;
            if (medeniHal==true)//bool değerde zaten true değeri arayacağı için == true ya gerek yok direk medeniHal yazabiliriz.
            {
                Console.WriteLine("evli");

            }
            //if yapılanması tek başına kullanılıyorsa sadece şarta bağlı çalışacak koda odaklanır yani o şart olmazsa sonuç döndürmez else olmasına gerek yoktur.

            #endregion
            #region if - else Yapısı
            //if blogunda else varsa , şartın false olması durumnda kesinlikle else bloğu tetiklenir.
            //şart true ise if , false ise else

            int i4 = 10;
            if (i4 > 5)
            {
                Console.WriteLine("5 ten büyüktür");
            }
            else
            {
                Console.WriteLine("5 ten küçüktür");
            }
            #endregion
            #region if-else if yapısı
            //birden fazla şartı kontrol etmemizi sağlayan yapıdır.

            int sayi = 30;
            if(sayi > 5 && sayi <= 10)
            {

                Console.WriteLine(sayi * 5);
            }
            else if(sayi >10 && sayi <= 20) 
            {
                Console.WriteLine(sayi*10);
            }
            else if(sayi > 20 && sayi <= 30)
            {
                Console.WriteLine(sayi*20);
            }
            #endregion
            #region if- else if- else
            //hiçbir şart gerçekleşmezse else i çalıştırır.
            #endregion
            #region Senaryo 1
            //Klavyeden iki ürünün fiyatı girildiğinde toplam fiyat 200 tl den fazla ise, 2.üründen %25 indirim yaparak ödenecek tutarı gösteren uygulamayı yapalım.
            Console.Write("Lütfen birinci ürünün fiyatını giriniz : ");//console.write yazmamızın sebebi aynı sıraya yazması için
            int birinciUrunFiyati = int.Parse(Console.ReadLine());
            Console.Write("Lütfen ikinci ürünün fiyatını giriniz");
            int ikinciUrunFiyati = int.Parse(Console.ReadLine());

            if (birinciUrunFiyati + ikinciUrunFiyati > 200)
            {
                int toplamSonTutar = birinciUrunFiyati + (ikinciUrunFiyati * 75 / 100);
                Console.WriteLine(toplamSonTutar);
            }
            else
            {
                Console.WriteLine(birinciUrunFiyati+ikinciUrunFiyati);
            }

            #endregion
            #region Senaryo 2
            //Belirlenen kullanıcı adı ve şifre doğru girildiğinde "Giriş başarılı", yanlış girildiğinde "kullanıcı adı veya şifre hatalı" mesajı veren Console uygulaması yapalım.

            Console.WriteLine("Lütfen Adınızı Giriniz : ");
            string kullanciAdi = Console.ReadLine();
            Console.WriteLine("Lütfen Şifrenizi Giriniz : ");
            string sifre = Console.ReadLine();

            if (kullanciAdi == "hakan" && sifre == "guvenc")
            {
                Console.WriteLine("Giriş Başarılı.");
            }
            else
            {
                Console.WriteLine("Girdiğini kullanıcı adı veya şifre hatalı!!!!");
            }
            #endregion
            #region Senaryo 3
            //Girilen sayının değeri 10 değilse ekrana "sayı yanlış" yazdıralım.
            int sayı=int.Parse(Console.ReadLine());
            #region Kritik 1
            if (sayı == 10)
            {

            }
            else
            {
                Console.WriteLine("sayı yanlış");
            }
            #endregion
            #region Kritik 2 
            if (sayı != 10)
            {
                Console.WriteLine("sayı yanlış");//kritik bire göre kod maliyeti daha az daha efektif
            }

            #endregion
            #region Kritik 3
            Console.WriteLine(sayı == 10 ? "" : "sayı yanlış");//bu da kullanılabilir.
            #endregion
            #endregion
            #region Type Pattern
            //Object içerisindeki bir tipin belirlenmesinde kullanılan is operatörünün desenleştirilmiş halidir.
            object x = "hakan";
            if(x is string a)//yani diyoki x string ise bunu cast operatörüne gerek kalmadan direk a ile veririm.
            {
                //string a = (string)x yani buna gerek yok
                Console.WriteLine(a);

            }
            else if(x is int b6)
            {
            Console.WriteLine(b6);
            }
            /*Console.WriteLine(a);*/// a hata verir çünkü if in dışında null olma ihtimali vardır.
            #endregion
            #region Constant pattern
            //elimizdeki veriyi sabit bir değer ile karşılaştırabilmemizi sağlar.
            object x5 = 123;
            if(x5 is 123)//x5 125 mi diyor
            {

            }
            if(x5 is int)//x5 integer mı
            {

            }
            #endregion
            #region var Pattern
            //eldeki veriyi var değişkeni ile elde etmemizi sağlamaktadır.
            object y = "asdsdadsa";
            if(y is var b)//!!var patterndaki fark burdaki girilen değer runtime da belli olurken normal var keywordü tanımlarken derleme esnasında tanımlanır!!
            {

            }
            #endregion
            #region recursive Pattern

            #endregion
            #region kritik
            object c = "adsdsadasdas";
            if(c is string k)
            {

            }
            if(x is var n)
            {

            }

            bool result = c is string o1;
           /* Console.WriteLine(o1);*///type patternde c değişkeninin degerinin string olmama ihtimalinde o1 in null olma ihtimali soz konusu old için o1 kullanılırken hata verir.

            bool result2 = c is var o2;
            Console.WriteLine(o2);//var patternde ise c degiskeninin degeri ne olursa olsun var ile atanacagından dolayı o2 nin null olma ihtimali yoktur..
            #endregion
        }
    }
}
