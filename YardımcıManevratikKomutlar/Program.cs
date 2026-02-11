using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YardımcıManevratikKomutlar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Yardımcı Manevratik Komutlar
            //manevratik komutlar yapamayacığımız şeyleri yapmamızı saglayan komutlar degildir!Yapabilecegimiz manevraları/kodun yonlendirmesini daha efektif yapmamızı sağlar.

            #endregion
            #region break komutu
            // switch case ve dongulerde kullanılan keywordlerdir.
            //kullanıldığı yapıdan cikis yapmak icin kullanılır.
            //try catch da kullanamayız fakat try catch yapısını bir döngü içerisinde kullanabiliriz.

            /* switch(10)
             {
                 case 5:

                     break;
                 case 10:

                     break;
                 case 15:

                     break;
             }
            */
            #region break Örnek 1
            //Kullanıcıdan alınan sonsuz adet sayı değerlerinden 37 nin katı girildiğinde sonlanan uygulamayı yazınız.
            while (true)
            {
                Console.WriteLine("Lütfen sayı giriniz");
                int sayi = int.Parse(Console.ReadLine());
                if (sayi % 37 == 0)
                {
                    Console.WriteLine("uygulama sonlanmıştır.");
                    break;
                }
            }

            #endregion

            #endregion
            #region continue komutu
            //sadece döngülerde kullanılır case breakte kullanılamaz!!!!
            //Dongude bir sonraki tura geçilmesini sağlar.(devam et)
            //for (int i = 0; i < 10; i++)
            //{
            //    if (i % 2 != 0)//ikiye bölümünden kalan sıfır değilse
            //    {
            //        continue;//devam

            //        Console.WriteLine(i);
            //    }
            //}

            #endregion
            #region return komutu
            //Her yerde(metot içerisinde) kullanılabilir, erişilebilir bir keyworddur.

            //iki işlevi vardır.

            //1.Nerde çagırılıyorsa cagrıllsın bulundugu metottan cikis yapar.Yani metot sonlandırır.
            //2.Metotlar konusunda göreceğimiz geriye değer döndürme sorumluluğunda üstlenen bir keyworddur.
            #region örnek
            //kullanıcı 'c' tuşuna basana kadar sonsuz döngüde dönen uygulamayı yazınız.
            while (true)
            {
                if (Console.ReadKey().KeyChar == 'c')//readkey tıklanan tuş, keychar tıklanan tuşun karakteri.
                {
                    Console.WriteLine("uygulama sona ermiştir.");
                    return;
                }
            }
            #endregion
            #endregion
            #region goto
            //Kodun senkronizasyonunu bozup,akisi ters istikamette almamızı sağlayan bir manevratik komuttur.
            //kodun akış yönünü değiştirmemizi sağlayan komuttur.

            //stich(.....){ case n: break; case m: goto case n; } 

            //geleneksel coder lar taradfından pek sevilmez tavsiye edilmez 
            //teknik olarak programı yavaşlattığı söylenmektedir.

            //goto keyworduyle senkronizasyonu bozup basa dönme durumu bir döngüyle ayni islemi yapmaya nazaran daha maliyetli olacaktir.
            //iyi bir c# programcısı gerekmediği sürece kesinlikle goto keyword u kullanmamalıyız.
            #region örnek 1
            //1 den 100 e kadar sayalım 
            int i = 100;
            x://x e referans verdik.
            Console.WriteLine(i++);
             if (i <= 100) {
                    goto x;
            }
            #endregion
            #endregion
        }
    }
}
