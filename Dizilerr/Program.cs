using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dizilerr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Diziler - Array
            //Tek bir değişken altında birden fazla "aynı türde" değeri toplamamazı sağlayan veri kümelerine dizi denmektedir.

            //Yazılımsal boyutta yazılım adına RAM de birden fazla değeri bir değişken altında bir veri kümesi halinde tutabilirler.

            //Diziler veri kümeleri oldukları için , içlerindeki birden fazla veri üzerinde kümesel işlemler yapmamızı sağlarlar.

            //Diziler, prosedürel programlamanın temel yapıları oldukları icin daha gelişmiş yapilar olan koleksiyonlarında temelini teşkil etmekdeirler ve gelişmesine katkida bulunmaktadirlar.

            //!!Diziler referans türlü değerlerdir.Yani nesnel yapılardır özlerinde class dirlar.!

            //Yapısal olarak RAM de Heap'te tutulur...!

            //Dizi içerisine ister değer ister referans türlü değer konulabilir.

            //Dizilerde eklenen elemanlar index ismini verdiğimiz numaralrla ardisik olarak numaralandırılır.0'dan başlar n-1 e kadar gider.

            /*
              type[] name = new type[elemamların adeti] 

            üstteki new OOPde göreceğimiz bir dizi nesnesi oluşturmamızı sağlar.


            */


            #endregion
            #region Dizi Tanımlama
            //Dizi tanimalama surecinde eleman sayisi mecburi girilmek zorundadır.Yani dizide çalışılacak deger sayısı baştan bildirilmelidir. Bu durum bir sınırlılıktır...!

            //Değişken tarafı yani int[] yaslar tarafı stack de tutulurjen sağ tarafı obje olarak heap te tutulur yani elemanlara objenin içinden ulaşırız içindeki int değerler referans yöntem.OOP de daha detaylı görüceksin

            int[] yaslar = new int[5];//5 elemanlı bir dizi

            /*Bir dizi tanımlaması yapıldığı zaman bellekte o diyi kullansakta kullanmasakta eleman saisi kadar alan ayirir.
             *Diziler tanımlandığı an alan tahsisinde bulunmak bizim için dogru bir durum değildir.
             *Diziler alan tahsisi yapildiginda ilgili typle a göre default deger atarlar
             */



            bool[] x = new bool[7];
            byte[] y = new byte['n'];

            #endregion
            #region Tanımlanmıs Diziye Deger Atama
            //index numarası 0 dan başlar

            int[] z = new int[5];
            z[3] = 1;//dördüncü elemana 1 değerini atar

            #endregion
            #region TAnımlanmış Diziden değer okuma
            int[] a = new int[5];

            a[3] = 2;
            Console.WriteLine(a[3]);// 5 elemanlı a dizisinin 4. elemanını yazdırır.yani ekrana 2 yazar



            #endregion
            #region Tanımlanmış Dizi İçerisinde Döngüyle Dönme
            string[] personeller = new string[3];
            personeller[0] = "Derviş";
            personeller[1] = "Hakan";
            personeller[2] = "Güvenç";

            for (int i = 0; i < personeller.Length; i++)//ileride eleman ekleyip çıkarabiliriz o yüzden length keyword ünü kullanırız dizi tanımlarkenki sayıya göre alır
            {
                Console.WriteLine(personeller[i]);
            }
            //Tek tek yazdırmaktansa döngüyle hepsini yazdırabiliriz.


            #endregion
            #region Dizi Tanımlama varyasyonlar
            /*  1.Varyasyon
             *  
               int[] yaslar=new int[2];
            yaslar[1]=123;

             
                   
             */

            ////////////

            /*2. Varyasyon
             * int[]yaslar={30,12,42,23};
             * 
             * string[]isimler={"hakan","güvenç","kaan"};
             * 
             */

            /////////////

            /*
             3.Varyasyon

              string[]isimler=new string[] {"hakan","güvenç","kaan"};
                              !!!!!    üsteki köşeli paranteze değer girmezsek otomatik kendi alır eğer girersek o eleman sayısı kadar eleman ister

             */

            //////////////

            /*
             4.Varyasyon(ÖNEMLİ)

             var sayilar =new[]{3,5,7};  aynı türde sayılar girilmelidir. genelde yabancılar kullanır

             
             */
            #endregion

            #region Array Sınıfı
            //Dizi olarak tanımlanan değişkenler Array sınıfından türetilmektedirler.
            //Dolayısıyla dizilerde Array sınıfından gelen belirli metotlar ve özeellikler mevcuttur.

            Array yaslar1 = new int[3];
            #region Array Farkı
            int[]a1 =new int[3];
            //Dizi egerki kendi turunde referans ediliyorsa indexer operatoru kullanabilir.
            //bu şekilde calisildiginda ilgili diziye verisel mudahaleler operatifgerçekleştirilir.
            //genellikle bu format algoritmalarda tercih edilir.


            Array a2 = new int[3];
            //Yok eger Array turunde referans ediliyorsa indexer op. kullanılamaz!
            //Bu şekilde ise fonksiyonel cozumler getirmektedir.
            //Genellikle elimizdeki dizinin üzerinde islem yaparken retcih edilen formattir.Dizi hakkinda bilgi edinirken vs.kullanılır.

            #endregion
            #endregion
            #region Array Türünden Dizilere Değer Atama 

            #region 1.Yöntem 
            int[]dizi=new int[2];
            dizi[0]= 1;
            dizi[1]= 2;
            Array dizi2=dizi;
            #endregion

            #region 2.Yöntem
            //hepsi farklı varyasyon
            Array dizia=new int[] {1,2,3};
            Array dizib=new int[3] {1,2,3};
            Array dizic = new[] {2,5,7,9,10};
            #endregion

            #region 3.Yöntem
            Array dizii = new int[3];
            dizii.SetValue(30, 0);//birinci elemana 30 değerini atar.fonksiyonel atamadır.
            dizii.SetValue(31, 1);
            dizii.SetValue(32, 2);

            object value = dizii.GetValue(1);//birinci indexe sahip değeri getir dedik
            Console.WriteLine(value);
            #endregion

            #endregion
            #region Array Sınıfı Metotlar
            #region Clear Metodu
            //Dizi içerisindeki tğm elemanlara, dizinin türüne uygun default değerleri atayan bi fonksiyondur.
            //!!!silmez default değerini atar

            Array isimler = new string[] {"hakan","kaan"};
            Array.Clear(isimler, 0, isimler.Length);//Sıfırıncı indexten başlayarak uzunluğu kadar default değer atar.

            //Üstteki örnekte ekranda bişey yazmaz çünkü string in default değeri null dur!!!!

            #endregion
            #region Copy Metodu
            //Elimizdeki bir dizinin verilerini bir başka diziye kopyalamamızı sağlayan bir fonksiyondur.
            string[] isimler2 = new string[isimler.Length];
            Array.Copy(isimler,isimler2,isimler.Length);//isimler dizisinin verilerini isimler2 dizisine kopyaladık
            Array.Copy(isimler,2,isimler2,0,2);//isimler dizisinin 2 no lu indexinden başlar isimler2 nin birinci elemanına kopyalar ve isimler2 iki elemanlı yapar.

            #endregion
            #region IndexOf Metodu
            //Dizi içerisinde bir elemanın var olup olmadığını sorgulayabildiğimiz fonskiyondur.
            //Arama neticesinde ilgili değer varsa int olarak o değerin index numarasını döndürecektir.
            //Yoksa -1 değerini döndürür.
           int index = Array.IndexOf(isimler,"Rıfkı");
            
            if(index != -1)
            {
                //Demek ki aranan değer ilgili dizide bulunmaktadır..
                Console.WriteLine("var");
            }
            //  Array.IndexOf(isimler,"Rıfkı",0,3) sıfırıncı indexten başla 3tane git arasında ara değer olmadığı için göstermez

            #endregion
            #region Reverse Metodu
            //Elimizdeki dizinin elemanlarını tersine sıralayan fonksiyondur.
            Array.Reverse(isimler);
            //Array.Reverse(isimler,0,3) Sıfırdan başla ilk 3 elemanı tersine çevir demk

            #endregion
            #region Sort Metodu
           //Sıralamaya için kullanılır
            Array.Sort(isimler);
            for(int i = 0; i < isimler.Length; i++)
            {
                Console.WriteLine(isimler.GetValue(i));
            }
            #endregion
            #endregion
            #region Özellikler
            #region IsReadOnly
            //Bir dizinin sadece okunabilir olup olmadığını bool türde bildiren bi özelliktir.
            //Console.WriteLine(isimler.IsReadOnly);

            #endregion
            #region IsFixedSize
            //Bir veri kümesinin eleman sayısının sabit olup olmama durumunu IsFixedSize ile Öğrenebiliriz.
            //Console.WriteLine(isimler.IsFixedSize);
            //Tüm dizilerde eleman sayısı sabit oldugu icin sürekli true dönecektir.Örneğin ArrayList koleksiyonunda false dönmektedir.

            #endregion
            #region Length
            //Bir dizinin elman sayısını verir
            #endregion
            #region Rank
            //Derece özelliğini
            #endregion
            #endregion
            #region (C# 8.0) Range and Indices
            //C# 8.0 ile veri kaynakları üzerinde gerekli manipülasyonu sağlayabilmek ve bunun yanında kaynak içerisindeki tüüm verileri üzerinde yapılan genel sorgulamalar ve algoritmalardan kaçınmak, ynai direkt olarak hedef veriler odaklı çalışmak için yeni tipler ile operatörler geliştirilmiş bulunmaktadır.
            #region System.Index
            ///Dizi ve koleksiyon yapılarındaki index kavramının tip olarak belirlenmiş halidir.
            //  ^  TERSİNE İndex durumları kullanılırken sağdan başlatır yani sondan AMAA 0 dan DEĞİL 1 den başlar.
            #region Örnek
            int[] sayilar={1,2,33,45,57,86,97,88,69 };
            //  index = ^3;

            #endregion
            #endregion
            #region System.Range
            ///Veri kümelerinde hangi değerler ile çalışacağımızı belirlebilmek için index üzerinden aralık vermemizi ve bunu .. operatörü ile yaparız.
            // .. operatörünün solundaki değer index değerini, sağındaki değer ise sıra numarasını ifade etmektedir.
            // 

            #endregion
            #region Kritik
            int[] sayilara = {3, 5, 6, 65, 34, 54,76,98,98,55,12,43 };
            //Range range = 5..10;
            //var sayilara2 = sayilara[range];

            #endregion

            #endregion
            #region Çok boyutlu diziler
            //type[,]->iki boyutlu dizi type[,,,]->4 boyutlu dizi
            //Çok boyutlu dizilerde indexer içerisinde , ile tanımlama yapılır.

            //2 boyutlu dizi tanımlama
            int[,] coksayilar = new int[3, 5];//3 kolon 5 satır gibi düşün x ve y eksenleri
            #region İki boyutludan fazla dizi tanımlaması
            int[,,,] sayii = new int[3, 4, 5, 6];//2 dereceliden olan dizileri imgelemek pek mümkün olmasada programatik olarak inşa edebilmekteyiz.

            #endregion
            #region Çok Boyutlu Diziye Değer Atama
            int[,] satilar = new int[3, 4];
            satilar[1, 2] = 5;//excel tablosu olarak düşün sütunların satırların indexi yine 0 dan başlar ve satır sütünda karşılık gelen numaraları yazarız. 
            satilar[2, 0] = 15;
            #region Varyasyonla Değer Atama
            int[,] sayilarv = {//y 4 hücreli, x 3 hücrelidir.
                {3,5,7 },
                {5,6,7},
                {13,12,23 },
                {66,12,13 }
            };

            #endregion
            #endregion
            //sayılar.Rank diyerek dizinin kaç dereceli olduğunu öğrenebiliriz.
            //ilgili dizinin totaldeki eleman sayisi tum boyutların eleman sayilarının çarpımıyla bulunur.
            //ayrı ayrı eleman sayısını istersek GetLength özelliğini kullanırız.

            #endregion
            #region Düzensiz Diziler
            //Düzensiz diziler;her bir elemanı kendi içerisinde farklı bir dizi barındıran dizilerdir.
            //Çok boyutlu dizilerden tek farkı,çok boyutlu dizilerin sütün sayıları sabit,düzensiz dizilerin ise sütün sayılarının değişken olmasıdır örneğin bir sütun 3 elemanlıyken diğeri9 elemanlı olabilir.
            #region Diziyi tanımlama
            //type[][] type dizisi turunde degerler tutacak bir dizi tanımlamıs oluyoruz
            int[][] sayilarb= new int[3][];//3 elemanlı dizi tanımladık bu üç elemanın içine farklı diziler atayabiliriz.
            sayilarb[0]=new int[3] { 1,2,3};
            sayilarb[1] = new int[6] { 4, 51, 33, 21, 21, 22 };
            sayilarb[2] = new int[1] { 1 };

            //değer okuma
            Console.WriteLine(sayilarb[0][0]);//1 i getirir
            #endregion
            #endregion

        }
    }
}
