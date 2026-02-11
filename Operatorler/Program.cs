using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operatorler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Aritmatik Operatorler
            // +
            // -
            // *
            // /
            // %
            #region Aritmatik Operatorler Geriye Dönüş Değerleri
            //Aritmatik operatörler,iki sayısal değer üzerinde işlem yapan operatörler oldukları için işlem neticesinde geriye "UYGUN TÜRDE" sonuç dönerler.
            #region İnceleme 1(Aynı Tür)
            int x = 3, y = 5;
            int sonuc = x * y;//operatörün üstüne geldiğinde hangi türde döndürdüğünü yazar.
            #endregion
            //Aynı türde olan sayısal değer üzerinde işlem yaparken sonuç türü aynı olacaktır.iki türde int se int decimal sa decimal döner.
            //Farklı türde olan sayısal değer üzerinde aritmetik işlem neticesinde sonuç büyü olan türde dönecektir inceleme 2 den bak.
            #region İnceleme 2(Farklı Tür)
            int s1 = 10;
            double s2 = 5;
            double sonuc1 = s1 + s2; //double int ten büyük bir tür olduğu için operator bilinçsiz dönüşümle double döner.

            #endregion


            //İSTİSNA!!!! İki byte arasında yapılan aritmetik işlemde sonuç her daim integer dönecektir !!!!!

            #region Matematiksel İşlemler(Öncelik Sırası)          
            #endregion

            #endregion
            #endregion
            #region Karşılaştırma Operatörleri
            //İki sayısal değer arasında büyüklük,küçüklük ve eşitlik durumuna göre karşılaştırma yapan operatörlerdir.
            // < (Küçüklük)
            // > (Büyüklük)
            // <= , >= (Küçük eşit,Büyük eşit)
            // == (Eşitlik)
            #region Karşılaştırma Operatörlerinin Geriye Dönüş Değerleri
            //Karşılaştırma operatörleri geriye her daim bool türde bir değer döndürecektir.
            int i1 = 123;
            int i2 = 321;
            //i1 == i2
            #endregion
            #endregion
            #region Mantıksal Operatörler
            //Tüm şartları değerlendirip, kendisine göre sonuç döndüren operatörlerdir.

            #region Ve &&
            //ve(&&) operatörü tüm şartların yerine getirilmiş olmasını ister.

            #endregion
            #region veya ||
            //veya(||) operatörü, şartlardan en az bir tanesinin gerçekleştirilmesini ister.

            #endregion
            #region ya da ^ 
            //ya da (^) operatörü, şartlardan birini Kesinlikle getirmesi gerekir!

            #endregion
            #region Mantıksal Operatörlerin Kullanım Mantığı 
                //kullanım mantığı her iki türde bool türde olmalıdır mantıksal operatörlerde.
                bool patates = true, kofte = false;

                bool sonuca = patates && kofte;
                bool sonucb = patates || kofte;
                bool sonucc= patates ^ kofte;
            Console.WriteLine(sonuca);//false yazdırır
            Console.WriteLine(sonucb);//true
            Console.WriteLine(sonucc);//true yazdırır.

            //mantıksal operatörler geriye bool/mantıksal sonuçlar dönerler.


            #endregion
            #region Mantıksal Operatörlerin Geriye Dönüş Değerleri
            //ve
            Console.WriteLine(true && true);//true
            Console.WriteLine(true && false);//false
            Console.WriteLine(false && false);//false
            Console.WriteLine(false && true);//false

            //veya
            Console.WriteLine(true || true);//true
            Console.WriteLine(true || false);//true
            Console.WriteLine(false || false);//false
            Console.WriteLine(false || true);//true

            //ya da
            Console.WriteLine(true ^ true);//en az birinin olması lazım False
            Console.WriteLine(true ^ false);//true
            Console.WriteLine(false ^ false);//false
            Console.WriteLine(false ^ true);//true
            #endregion
            #endregion
            #region Arttırma Azaltma Operatörleri
            //++
            //--

            int i = 5;
            //i++
            //++i farkı aşada

            Console.WriteLine(i++);//Çıktı : 5 | bellek : 6
            Console.WriteLine(++i);//Çıktı : 6 | bellek :6 çünkü önce arttırır sonra i yi döndürür.


            #endregion
            #region Üzerine Ekleme Yığma Operatörleri
            // +=
            // -=
            // *=
            // /=
            // %=

            i*= 5;//i = i * 5 demektir
            #endregion
            #region Metinsel İfadelerde Operatörler

            #endregion
            #region ! Operatörü
            //Console.WriteLine(!true); true nun değili demek.
            //int i = 3;
            //int i2 = 5;
            //Console.WriteLine(i != i2);// != eşit değil midir sorusunu sorar ve true sonucu yazdırır.
                                       //(!(i==i2))şeklindede olabilir.




            #endregion
            #region Ternary Operatörü
            //Bir değişkene/metoda/property e değer atarken, eğer ki bu değer şarta göre fark edecekse satır bazlı/tek satırda bu şart kontrolünü yaparak duruma göre değeri döndürmemizi sağlayan operatördür.

            bool medeniHal = true;
            string mesaj = medeniHal == true ? "evlilere kampanya" : "bekarlara kampanya";
            Console.WriteLine(mesaj);

            #region Birden Fazla Condition Uygulamak

            int yas = 25;
            //yaşı; 25'den küçük olanlara A, 25 olanlara B,25'den büyük olanlara C değerini döndüren ternary operatörünü  oluşturalım.

            string sonuc3 = yas < 25 ? "A" : (yas == 25 ? "B" : "C");
            Console.WriteLine(sonuc3);

            #region Örnek 1
            //Kullanıcı tarafından girilen sayının aşağıdaki önergelere göre hesabını gerçekleştiren kodu geliştiriniz.
            // sayı<3                         => sayı * 5
            // sayı > 3 && sayı < 9           => sayı * 3
            // sayı >= 9 && sayı % 2 == 0     => sayı * 10
            // sayı % 2 == 1                  => sayı
            //hiçbiri değilse                 => -1


            int deger = int.Parse(Console.ReadLine()); //ekrandan alınan değer string olarak geliceği için integer a çeviririz.

            int sonuc5 = deger < 3 ? deger * 5 : (deger > 3 && deger < 9 ? deger * 3 : (deger >= 9 && deger % 2 == 0 ? deger * 10 : (deger % 2 == 1 ? deger : -1)));


            #endregion



            #endregion


            #endregion
            #region . (Member Access - Üye Erişimi) Operatörü
            //Member access, elimizdeki bir değerin türüne uygun elemanlarını/fonksiyonlarını/metotlarını/propertylerini/field erişmemizi çalıştırmamızı sağlayan operatördür.
            //Member access kodun devamını getirir.

            //int i = 5;
            Console.WriteLine(i.ToString());




            #endregion
            #region Cast Operatörü
            //1. Boxing->Unboxing
            //object x = 123;
            //int x2 = (int)x;


            //2.Bilinçli tür dönüşümü
            //int a = 5;
            //short b =(short)a;


            //3.Char->int | int->char(ASCII)
            //int ascii = 93
            //char c = (char)ascii;

            //ilerde polimorfizm durumunda base class referansıyla işaretlenen bir nesneyi kendi türünde de elde edebilmemizi sağlamaktadır.


            #endregion
            #region size of operatörü
            //türün bellekte ne kadar yer kapladığını gösterir.
            #endregion
            #region typeof Operatörü
            //typepof operatörü verilen türün/değerin type ını/ türünü getirir.
            //o tür ile ilgili bilgileri edinmek için kullanılan bir operatördür.
            //ileri düzey programlamada reflection dediğimiz bir konuda elimizdeki bir türün reflection ına girmek için kullanıldığını göreceğiz.

            Type t = typeof(int);

            #endregion
            #region default Operatörü
            //belirtilen türün default değerini döndüren operatördür.
            //örnek
            Console.WriteLine(default(decimal));
            #endregion
            #region is Operatörü
            //Boxing e tabi tutulmuş bir değerin ööz türünü öğrenmek/check edebilmek/kontrol edebilmek için kullanılan ooperatördür.
            //is operatörü denetleme neticesinde durumu bool yani true ya da false şeklinde döndürecektir.

            //object x = true;//boxing
            Console.WriteLine(x is bool);//true yazar
            Console.WriteLine(x is int);//false
            Console.WriteLine(x is Program);//false

            //İleride if yapılanmasında vs. çok tercih ettiğimiz bir operatör olacaktır.
            //OOP yapılanmasında polimorfizm is operatörüyle kalıtımsal durumlardaki nesnelerin türlerini de öğrenebileceğiz...


            #endregion
            #region is null Operatörü
            //Bir değişkenin değerinin null olup olmadığını kontrol eden operaatmrdür.
            string a = null;
            Console.WriteLine(a is null);

            //is null operatörünü sadece null olabilen türlerde kullanabiliriz Yani Referans türlü değişkenlerde!!!!!
            //Dipnot : string de bir referans türlü değişkendir.
            
            int b = 123;
            //Console.WriteLine(b is null);//hata verir çünkü int değer türlüdür.

            #endregion
            #region is not null
            //is null un tam tersi özellikleri aynı.
            #endregion
            #region as Operatörü
            //Cast operatörünün unboxing işlemine alternatif olarak üretilmiş bir operatördür.
            //Cast ten farkı castte eğer farklı türde cast edilirse hata verecektir.
            //as de ise tür uygun değilse hata vermeyecek değeri null olarak döndürecektir.
            //Bu durumda program sonlanmadan akışta kontrol edilebilecektir.

            //as operatörü nullable türlerle çalışabilir çünkü boş değerleri null olarak döndürecetir.
            //nullable değerler ise referans türlü değerlerdir.

            object f = "123";
            string n= f as string;
            //şeklinde yazılır.
            #endregion
            #region ?(nullable) Operatörü
            //C# prog. dilinde değer türlü değişkenler normal şartlarda null değer alamazlar(not noullable)
            //Bir değer türlü değişkenin null değer alabilmesi için(nullable olabilmesi için) ? Operatörünün kullanılması gerekir.
            int? a5 = null;
            int? b5 = null;

            Console.WriteLine(a5 is null);

            //değer türlü değişken nullable yapıldıysa eğer ; is null, is not null, as gibi null ile çalışan operatörleri kullanabilriz

            //as örnek
            //object a = 123;
            //int? b = a as int?;



            #endregion
            #region ??(Null-coalescing) Operatörü
            //Elimizdeki değişkenin değerinin null olma durumuna istinaden farklı bir değeri göndermemizi sağlayan operatördür.
            //string a = null;
            //Console.WriteLine(a ?? "Merhaba");//eğer a null sa merhaba değerini yazdırır.
                                              //sol ve sağdaki türler aynı olmalıdır aksi takdirde hata verir.


            #endregion
            #region ??= Operatörü (Null-Coalescing Assignment)(C# 8.0)
            string p = null;
            //Console.WriteLine(p ??= "merhaba");
            ////p değeri null sa merhaba yazdırır ve p değerine merhaba yı atar.
            //// gerçek hayat örnek
            //int? id = null;
            //id ??= 1;//id null ise 1 değerini ata değilse değerini koru.



            #endregion
        }
    }
}   
