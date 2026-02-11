using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace turdonusumleri
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Metinsel İfadelerin Farklı Türe Dönüştürülmesi
            #region Parse metodu
            //parse metodu sadece string dataları hedef türüne dönüştürürken kullanılır.
            string x = "123";

            short x2 = short.Parse(x);
            Console.WriteLine(x2*5);

            #endregion
            #region Convert Fonksiyonu
            //sadece stringi dönüştürmez hepsini dönüştürür.
           //örnek 1
            string a = "25";
            int a2 = Convert.ToInt32(a); 
            Console.WriteLine(a2);
            //örnek 2
            string b = "3,14";
            double b2 = Convert.ToDouble(b);
            Console.WriteLine(b2);



            #endregion
            #region ToString Fonksiyonu 
            //Diğer ifadelerin metinsel ifadelere dönüştürülmesi.
            float f = 35;
            string f2= f.ToString();
            #endregion
            #region Bilinçsiz Tür Dönüşümü 
            //Bir sayısal türün kendisinden daha geniş aralıktaki bir başka sayısal türe atanması bilinçsiz yani complier ın kabul ettiği durumdur.
            //örnek 1
            int z = 3000;
            float z2 = z;
            //örnek 2 
            short c = 123;
            long y = c;
            #region Checked
            //veri kaybı ihtimalinin olduğu dönüşümleri bunun içine yazarız ki runtime esnasında veri kaybı olursa bize bildirsin.
            //örnek

            checked
            {
                //int a = 500;
                //byte b = (byte)a;
                Console.WriteLine(b);//burayı çalıştırdığımızda bize nerde veri kaybı olduğu hatasını verir.


            }
            //unchecked tam tersidir yazmaya gerek yok default olarak unchecked gelir.



            #endregion


            #endregion
            #region Bilinçli Tür Dönüşümü
            //complier der ki daha küçük bir veri türüne geçiyosun veri kaybı olabilir sorumluluk sende o yüzden bilinçli denir.
            int v = 30000;//eğer burayı 60k yaparsak short karşılayamadığı için veri kaybı olur.
            short v2 = (short)v;//burda cast operatörünü kullanırız.



            #endregion
            #region bool Türünün Sayısal Türed Dönüştürülmesi
            //elimizdeki mantıksal değeri hrhangi bir sayısal değere convert ederek ilgili değrein mantıksal karşılığını elde edebiliriz.
            //bool b= false;
            decimal i = Convert.ToDecimal(b);
            Console.WriteLine(i);
            #endregion
            #region Sayısal Türlerin bool Türüne Dönüştürülmesi
            //0 ın dışında tüm değerler true dur istisnadır.
            //int i = 0;
            //bool b = Convert.ToBoolean(i);
            Console.WriteLine(b);//false değeri yazdırır ekrana

            #endregion
            #region char türünün dönüşümü
            //char a ='a'
            //int _a = (int)a;
            //Console.WriteLine(_a);//ascıı metoduna göre ekrana 97 yazdırır.
            //Console.WriteLine((int)a);//şeklindede yazılabilir herhalde
            #endregion
            #endregion

        }
    }
}
