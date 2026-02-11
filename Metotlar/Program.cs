using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Metotlar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            X(15, 20);
        }

        private static void X(int v1, int v2)
        {
            throw new NotImplementedException();
        }

        //[Erisimbelirleyicis][[geri donus degeri][metodun adı](......)
        //SOLID prensiplerine göre her metot bir iş yapmalıdır.




        #region Geriye deger dondurmeyen,Parametre Alan Metot


        private void Metott1()
        {

        }






        #endregion
        #region Geriye deger dondurmeyen,Parametre Almayan Metot


        public void Metott2(int a)//public olması farketmez biz oyle koyduk

        {

        }
        public void Metott3(int a, bool b)//public olması farketmez biz oyle koyduk

        {

        }





        #endregion
        #region Geriye deger donduren,Parametre Almayan Metot 
        internal class hakan
        {
            private char Metott4()
            {
                if (DateTime.Now.Month > 5)
                {
                    return 'c';


                }


                else
                {
                    return 'n';
                }
            }
        }



        #endregion
        #region Geriye Değer donduren ,Parametre Alan Metot

        #endregion



        #region metodun geriye deger dondurmesi nedir? 

        #endregion

        #region Opsiyonel parametreler 
        //eger ki metodun parametrelerine zorunlu bir sekilde deger gondermek istemiyorsak ,parametreye degerş istegimize gore olarak gondermek istiyorsak o parametrenşn bu durumu karsılayabilecek ozellikte olması gerekmektedir.iste bu ozellige de opsiyonel parametreler denmektedir

        //bir parametrenşn opsiyonel olması demek o parametrenşn varsayılan defalur degeri olması demektir


        //!!!Birden fazla parametre durumunda opsiyonel olanlar sağ tarafta tanımlanmalıdır!!!!



        class optional2
        {
            static public void X(int a, int b = 0)//B YE DEGER ATAMAK ISTEMİYORSAK İNTEGER IN DEFALUT DEGERİNİ(0) ATARIZ
                                                  //tüm parametreler opsiyonel olabilir
            {

            }
        }





        #endregion


        #region Tanımlanmıs Metodun Kulllanımı
        //Tetiklenme-çağırma-Kullanım
        #endregion
        #region Tanımlanmış Sınıf İçerisinde Kullanımı
        //Bir metot tanımlandığı sınıf içerisindeki farklı bir metot içerisinden çağırılacaksa eğer tek yapılması gereken sadece isminin çağırılmasıdır.

        #endregion



        #region Referans ve NEsne ilişkisinin Temeli
        //Sınıf(Class)= Yeryüzündeki herhangi bir olguyu modellememizi sağlayan yapılanma.
        //Nesne = Class'tan üretilen değer/veri
        //Referans = Class'tan üretilen değeri kullanmamızı sağlayan yapı! 
        #endregion
    }
}


