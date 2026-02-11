using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //const(değişmezler)

            const double pi = 3.14;
            //pi = 123; yapsanda değerini değiştiremezsin!!!!!!

            Console.WriteLine(pi);

            //TUPLE
            //tek bir syntax üzerinde birden fazla değişken tanımlamayı sağlayan nesne
            //(int a, int b,  int c, int d, int e,)z;//örnek

            #region object
            #region Boxing
            //object türündeki bir değişkene herhangi bir türdeki değeri göndermek Boxing olarak nirelendirilmektedir.

            int yas = 28;
            object _yas = 28;//Boxing
            #region casting
            /*int yas = (int)_yas;*///UnBoxing
            Console.WriteLine(yas*5);
            #endregion
            #endregion
            #region Cast Operator 

            #endregion
            #endregion
        }
    }
}
