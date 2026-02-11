using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Threading;

namespace System.Runtime.CompilerServices
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public sealed class ModuleInitializerAttribute : Attribute { }
}
namespace gncegitim2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Girilen metindeki Kelime sayısını hesaplayalım
            Console.WriteLine("Lütfen bir metin giriniz");
            string metin = Console.ReadLine();
            int adet = 0;
            //1.çözüm
            string[] kelimeler=metin.Split(' ');
            Console.WriteLine(kelimeler.Length);

        }


    }
}