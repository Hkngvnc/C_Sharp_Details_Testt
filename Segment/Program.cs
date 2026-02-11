using Microsoft.Extensions.Primitives;
using System;
using System.Reflection;
using System.Text;
namespace Segment
{
    
    internal class Program
    {
        static void Main(string[] args)
        {
            #region ArraySegment Nedir?
            //Bir dizinin bütününden ziyade belirli bir kısmına yahut parçasına ihtiyaç dahilinde ilgili kopyalamak yerine bağımsız bir referans ile erişmemizi ve boylece salt bir sekilde temsil etmemizi saglayan yapıdır.

            #endregion
            #region ArraySegment ile Dizinin Belli Bir Alanını Referans Etmek
            int[] sayilars = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };

            ArraySegment<int> segment1 = new ArraySegment<int>(sayilars);//Dizinin tum elemanlarını temsil eder.
            ArraySegment<int> segment2 = new ArraySegment<int>(sayilars, 2, 5);//30 ile 50 aralıgını alır.

            #endregion
            #region ArraySegment Slicing(Dilimleme)
            //Bir dizi üzerinde birden fazla parcada calısacaksan eger herbir parcayı ayrı bir ArraySegment olarak tanımlayabiliriz.

            ArraySegment<int> segment3 = new ArraySegment<int>(sayilars);
            #endregion

            #region StringSegment
            //StringSegment,ArraySegment in string degerler nezdindeki bir muadilidir.
            //Esasıdnda metinsel degelerdeki bircok analitik operasyonlardan bizleri kurtarmakta ve ssubstring vs. gibi fonksiyonlar yerine string degerde hedef kesit uzerinde islem yapmamızı saglayan bir turdur.

            #endregion
            #region StringSegment ile Dizinin Belli Bir Alanını Referans Etmek 
            string text = "hakan guvenc StringSegment";
            //StringSegment türünü kullanabilmek için uygulamaya Mİcrosoft.Extensions.Primitives paketinin yüklnemsei gerekmektedir.(Ben references->manage nuget packages dan yaptım)
            StringSegment segment =new StringSegment(text);//Direk stringi referans eder
            StringSegment segments=new StringSegment(text,2,5);//2 no lu index ve 5 eleman daha alır .
            Console.WriteLine(segments);
            #endregion
            #region StringBuilder 
            //StringBuilder string birleştirme operasyonlarında + operatörüne nazaran yüksek maliyeti absorbe edebilmek için arkaplanda stringstegment algoritmasını kullanan ve en az maliyetle birleştiriop döndüren bir sınıftır.

            //StringBuilder sb = new StringBuilder();
            //sb.Append(string1);
            //sb.Append(string2);
            //Console.WriteLine(sb.ToString());

            
            #endregion

        }
    }
}
