using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EkstraBilgi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Döngülerde Boş Scope Kullanmak istemediğimiz Durumlarda " ; " Operatörü ile Temiz Kod Yazımı
            while (true) ;



            for ( ; ;  ) ;

            do;
            while (true) ;

            //içi boş sonsuz döngü yaptık scope kullanmadık
            

            //!!!Bazen asenkron programlamada içi boş sonsuz döngülere ihtiyacımız olucak!!!


            #endregion
        }
    }
}
