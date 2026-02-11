using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gncegitim
{
    public class Program
    {
        static void Main(string[] args)
        {
            #region Küsüratlı/ondalıklı türler 
            float f = 3.14f;
            double d = 3.14;// ondalıklı türlerde default olarak double geldiği için d koymayasak  da olur!!!!
            decimal de = 3.14m;
            #endregion



            #region(_a, _b)= (a, b) tuple türüyle değer atama
            //int a =5
            //int b=10 alttaki tuple şeklinde de atayabiliriz

            (int a, int b) c = (5, 10);//tuple şeklinde atama
            (int yas, string adi, bool medeniHal ) kisi = (28, "hakan", true);
            //kisi.yas=5

            (int x, char y) z;

            z=(4, 'h');
            #endregion

            #region Tanımlanmış Değişkenin Değerini Okuma

            int x = 4;

            Console.WriteLine(x);
            int y = x;
            Console.WriteLine(y);//y=4
            #region hakan

            #endregion


        }
    }
}
