using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Regular_Expressions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region ^ operatörü
            //Satır başının istenilen ifadeyle başlamasını sağlar

            string text = "91283182231812adsdasdasdas";
            Regex regex = new Regex("^9");
            Match match = regex.Match(text);//eşleşiyo mu

            Console.WriteLine(match.Success);//success bool döndürür metin 9 la basladıgı icin true döner
            #endregion
            #region \ operatörü
            // \ operatörü belirli karakter gr*uplarını içermesini istiyorsak.
            //YAnında harflerle kullanılır.

            #endregion
            #region + operatörü
            //Belirtilen gruptaki karakterlerden bir ya da daha fazlasının olmasını istiyorsak kullanılan operatördür.

            #endregion
            #region |(veya) operatörü
            //Birden fazla karakter grubundan bir ya da birkaçının ilgili terde olabileceğini belirtmek istiyorsak mantıksal veya operatörü kullanılır

            //BAş harfi a ya da b ya da c olan metinsel ifade dersek ^ operatöünden sonra kullanılır 

            #endregion
            #region {0} operatörü
            //Sabit sayıda karakterin olması isteniyorsa {adet} şeklinde belirtilmeli 

            //\d\d\d-\d\d\d\d\d\d şeklinde değil de 
            //\d{3}-\d{6} şeklinde kullanmalıyız programcı olarak.


            #endregion
            #region ? operatörü
            //bu karakterin önüne gelen karakter en fazla bir az sıfır defa olabilmektedir.

            #endregion
            #region . operatörü

            #endregion
            #region \b \B operatörleri
            //\B: Bu ifade kelimenin başında ya da sonunda olmaması gereken karakterler bildirilir.
            //\b: BU ifade ilgili kelimein belirtilen karakter dizsi ile sonlanmasını sağlar.
            #endregion
            #region [n] operatörü

            #endregion
            //Match sınıfını öğren 
        }
    }
}
