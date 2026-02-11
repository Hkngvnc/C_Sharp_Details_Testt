using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hazır_Sınıflar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Math Sınıfı

            #region Abs(Mutlak Değer)
            //Mutlak değer işlemi yapar
            //Absolute Value
            //int i = Math.Abs(-5);
            #endregion
            #region Ceiling(Yukarı Yuvarlama)

            #endregion
            #region Floor(Aşağı Yuvarlama

            #endregion
            #region Round(sayıya göre yuvarlama hangisine yakınsa)

            #endregion
            #region Pow(üs alma)
            Console.WriteLine(Math.Pow(2,3));//2 nin 3 ncü kuvveti
            #endregion
            #region Sqrt(Karekökünü Alma)

            #endregion
            #region Truncate
            //Yuvarlama yapmadan tam sayı ondalıklı degerin tam sayı kısmını almak için
            // Console.WriteLine(Math.Truncate(3.12));
            #endregion
            #endregion
            #region DateTime Struct'ı
            #region Now
            //Şimdiki anın tarihini getirir.
            //    Console.WriteLine(DateTime.Now);
            #endregion
            #region Today
            //today sadece gün ay yıl bilgisini getirir Now saniyesine kadar getriri.

            #endregion
            #region Compare
            DateTime tarih1 = new DateTime(2021, 01, 01);
            DateTime tarih2 = new DateTime(2022, 01, 01);
           
            int result=DateTime.Compare(tarih1, tarih2);
            if (result < 0 )
            {
                Console.WriteLine($"{tarih1} Küçüktür {tarih2}");
            }
            else if(result==0)
            {
                Console.WriteLine($"{tarih1} Eşittir {tarih2}");
            }
            else
            {
                Console.WriteLine($"{tarih1} Büyüktür {tarih2}");
            }
            #endregion
            #region AddDays
            //    DateTime.Now.AddYears(1); şu ana 1 yıl ekler
            #endregion

            #endregion
            #region TimeSpan Struct'ı
            //İki tarih arasındaki farkı gösterir .Days .Minutes gibi istediğimiz degerir alabilriz.
            #endregion
            #region Random Sınıfı
            //Random ile işlem yapabilmeki için önce random objesi eklememiz lazım

            Random random = new Random();

            #region Next Fonksiyonu
            //pozitif üretir - deger için -1 ile çarpabilirsin.
            Console.WriteLine(random.Next());//0 dan büyük degerler uretir
            Console.WriteLine(random.Next(100));//0 la 100 arasında deger uretir
            Console.WriteLine(random.Next(50,100));//50 ile yüz arasında bir deger uret.

            #endregion
            #region NextDouble Fonksiyonu
            //Sıfır ile bir arasında deger olusturur.
            #endregion
            #endregion
        }
       
    }
}
