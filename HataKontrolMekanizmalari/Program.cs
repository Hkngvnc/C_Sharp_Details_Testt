using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HataKontrolMekanizmalari
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Hata Kontrol Mekanizmaları
            //syntax(söz dizimi) hataları program dili kurallarına aykırı olan hatalardır.
            //runtime hataları yazılım ayaktayken ortaya çıkan bir takım aykırı durumlardan dolayı programın işletim sistemi tarafından kesilmesi/sonlandırılmasıyla sonuçlanır.
            #region try-catch Yapılanması
            //runtime da verilen hataları istediğimiz gibi manipüle etmemizi sağlayan yaplanmadır.
            //amacı 1.kullanıcıya alınan hatayı hissettirmemek 2.Alınan hatanın nedenine dair kullanıcıyı bilgilendrmek.
            //3.işletim sistemi aykırı durum yaşadığında uygulamayı sonlandırmak isterler ve sonlandırırlar.

            //olası hata verebilecek kodları try ın içine yazarız.
            //try içerisinde olası hata söz konnusuysa kodun akısı orda kesilecek ve akis catch blogundan devam edecek.
            #region Örnek
            try
            {
                Console.WriteLine("Lütfen birinci sayıyı giriniz");
                int sayi1=int.Parse(Console.ReadLine());//bunu try catch blogu olmadan yazsak ve harf girsek hata verirdi.
                Console.WriteLine("Lütfen ikinci sayıyı giriniz");
                int sayi2=int.Parse(Console.ReadLine());

                Console.WriteLine("toplam :" + (sayi1 + sayi2));
            }
            catch 
            {
                Console.WriteLine("Lütfen doğru bir ifade giriniz");//böylece olurda sayı harici bir değer girilirse bunu yazdıracaktır.

            }
            //try catch maliyetli bi yapıdır olabildiğince içine kod yazmamalıyız.
            #endregion
            #region try-catch Yapılanması -- Hata parametreleri
            //çalışma zamanında alınan hataya dair bizlere bilgi veren/taşıyan parametrelerdir.
            //verilen hatanın üstüne gelerek hatanın türünü öğrenebiliriz.

            try
            {
                int s1 = 0, s2 = 10;
                int a = s2 / s1;//hata verir sayılar 0 a bölünemez
            }
            catch (Exception ex)//exception(bunun yerine hata türlerini de yazabilriz) fırlatılan hatayla ilgili tüm bilgileri getirecek bir üst türdür. burdaki ex yerine istediğimizi yazailiriz bu parametre uzerinden bizler alınan hataya dair bilgiler edinebilmekte ve gerekli loglama vs gibi operasyonları yapabilmekteyiz.
            {

                Console.WriteLine("Mesaj :" + ex.Message);//hatanın bilgisini alırız.

            }

            #endregion
            #region Birden Çok Catch Durumu
            try
            {

            }
            catch (DivideByZeroException ex)//exception her hatayı karşılayabildiği için her hatada aynı davranısı sergileyecektir.Dolayısıyla hata durumlarında bu şekilde bi fark yaratamayız.Bu yüzden bu hata türünde bunu yap diyebilmek için hata türünü yazarız.
            {

                
            }
            catch(FormatException ex)
            {

            }
            catch(Exception ex)//eğer birden fazla catch blogu tanımlanacaksa Exception en sona yazılmalıdır!!! Çünkü exception her hatayı karşıladığı için üstteki örneklerin hiçbir anlamı kalmaz 
            {

            }
            #endregion
            #region finally Bloğu
            //finally bloğu, try cath ta hata alınsada aalınmasada iki durumda da çalışmasını istediğimiz kodlar buraya en sona yazılır şuan çok kullanılan bir blok değildir
            try
            {

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {

            }
            #endregion
            #region when ile hata filtreleme
            //try
            //{

            //}
            //catch (Exception) when()//when in içine şart yazarak şartlarımızı çoğaltabilriz.
            //{

            //    throw;
            //}
            #endregion
            #endregion
            #endregion
        }
    }
}
