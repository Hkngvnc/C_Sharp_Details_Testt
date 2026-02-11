using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Donguler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Tekrar etmesi gereken kodları döngüler sayesinde hızlıca yaparız.

            //Hangi döngü nerede kullanılır değil hangi döngü nereye daha çok yakışır bakış açımız bu olmalı.

            #region for Döngüsü
            //Genellikle ardisik islemlerde kullanılan bir döngü yapılanmasıdır daha cok yakısır yoksa digerlerinde de yapabilirsin.
            //for (int i = 1; i < 10; i++)
            //{
            //    Console.WriteLine("hakan");
            //}
            #region for Örnek 1
            //1 den 10 a kadar olan sayıları alt alta yazdıralım

            //for (int i = 1; i <=10; i++)
            //{

            //    Console.WriteLine(i);

            //}


            #endregion
            #region Örnek 2
            //1 ile 40 arasındaki çift sayıları toplarak sonucu ekranda gösterelim.
            int toplamSonuc = 0;
            //for (int i = 1; i <=40 ; i++)
            //{
            //    if (i%2==0)
            //    {

            //        toplamSonuc += i;
            //    }
            //}

            #endregion
            #region Örnek 3
            //Klavyeden girilen sayının faktöriyelini bulan program.
            
            int sayi=int.Parse(Console.ReadLine());
            int faktoriyel = 1;
            //for (int i = 1; i <= sayi; i++)
            //{
            //    faktoriyel *= i;
            //}
            #region 2.çözüm
            //for (int i = sayi; i>0 ; i--)
            //{
            //    faktoriyel *= i;
            //}
            Console.WriteLine(faktoriyel);
            #endregion
            #endregion
            #region Varyasyonlar
            //for (int i = 0; i <10; i++)
            //{

            //}
            #region Varyasyon 2
            int i = 0;
            for (;  i< 10; i++)
            {
                //i yi dışarı tanımlama durumlarında
                //arttırmayı içerdede yaptığımız bir varyasyon vardır.
            }

            #endregion
            #region Varyasyon 3
            //şart kısmı illaki başlangıç değerine bağlı olmak zorunda değildir.

            //string adi = "hakan";
            //for (int i = 0; adi=="kaan"; i++)
            //{

            //}
            #endregion
            #region Varyasyon 4
            for (;  ; )
            {
                Console.WriteLine("abc");//sonsuz döndügür.
            }
            #endregion
            #region Varyasyon 5
            //for (int i = 0,i2=0; i < 10 && i2<5; i++,i2++)
            //{
            //    //birden fazla değişken atama ve arttırma
            //}
            #endregion
            #endregion
            #endregion
            #region While Döngüsü
            //for a göre daha sade ve ilkel bir döngüdür
            //sonsuza giden algoritmalarda while daha uygundur.

            /*
             while(Şart) şart doğrulandıkça tetiklenir.
            {

             
             
            } 
             */
            #region while - for döngüsü kıyaslama
            //for (int i = 0; i < 10; i++)
            //{

            //}
            
            //while döngüsünde for gibi çalışabilmek için kombinasyonu kendimiz oluşturmalıyız.
            int _i = 0;
            while (_i<10)
            {
                _i++;
            }
            //üstteki iki örnektede 10 kere yazdırır.
            #endregion
            #region While Örnek
            //Klavyeden girilen sayıdan geriye doğru 0'a kadar sayan bir sayaç hazırlayalım

            int sayi9 = int.Parse(Console.ReadLine());

            while (sayi9 > 0)
            {
                Console.WriteLine(sayi9);
                sayi9--;
            }
            #endregion
            #region While Örnek 2
            //0 ile 100 arasındaki tek sayıları toplayarak sonucu ekranda gösteren program
            int i6 = 0, toplam = 0;
            while (i6 <= 100)
            {
                if (i6 % 2 == 1)
                {
                    toplam += i6;
                }
                i++;
            }
            #endregion
            #region While Örnek 3
            while (true)
            {
                if (DateTime.Now.Second % 5 == 0)
                {
                    Console.WriteLine(DateTime.Now);
                }
            }
            #endregion

            #endregion
            #region Do While Döngüsü
            //while döngüsü önce şarta bakar sonra koddu çalıştırır do while da ise tam tersi
            //do while dongusu sart true da olsa false da olsa en az bir kere tetiklenecektir!!!!
            /*
             do
            {
             
             
            }while(Şart) 
             */

            #endregion
            #region Sonsuz döngüler
            #region for sonsuz döngü
            for (;true ;)//bu bir sonsuz döngüdür
            {

            }
            //ileride bu donguden bir şekilde çıkmamız gerekirseaşağıdaki gibi yaparız.
            bool dongu = true;
            for (;dongu ; )
            {
                if (true)
                {
                    dongu = !dongu;//şeklinde yaparız
                }
            }
            #endregion
            #region while sonsuz döngü
            while (true)
            {
                
            }
            #endregion
            #region do while sonsuz döngü
            do
            {
                //sonsuz döngü
            }while(true);
            #endregion
            #endregion
            #region İç İçe Donguler
            //for (int i = 0; i < 10; i++)
            //{
            //    for (int i = 0; i < 5; i++)
            //    {
            //        while (true)
            //        {

            //        }
            //    }
            //}
            #endregion
        
        }
    }
}
