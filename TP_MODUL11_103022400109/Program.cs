using System;
using AljabarLibraries;

namespace TP_MODUL11_103022400109
{
    class Program
    {
        static void Main(string[] args)
        {
            double[] koefisienKuadrat = { 1, -3, -10 };
            double[] hasilAkar = Aljabar.AkarPersamaanKuadrat(koefisienKuadrat);

            Console.WriteLine("AkarPersamaanKuadrat({1, -3, -10})");
            Console.WriteLine($"Output: {{{hasilAkar[0]}, {hasilAkar[1]}}}");
            Console.WriteLine();

            double[] koefisienLinear = { 2, -3 };
            double[] hasilPangkat = Aljabar.HasilKuadrat(koefisienLinear);

            Console.WriteLine("HasilKuadrat({2, -3})");
            Console.WriteLine($"Output: {{{hasilPangkat[0]}, {hasilPangkat[1]}, {hasilPangkat[2]}}}");

            Console.ReadLine();
        }
    }
}
