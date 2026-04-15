using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassAndObject_6537
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Mahasiswa saya = new Mahasiswa();
            Mahasiswa kamu = new Mahasiswa();

            saya.Nim = "25.11.6537";
            saya.Nama = "Afrizal Pratama";
            saya.Ipk = 3.80f;

            kamu.Nim = "12346";
            kamu.Nama = "Paijo";
            kamu.Ipk = 3.70f;

            saya.Registrasi();
            saya.Isikrs();

            kamu.Registrasi();
            kamu.Isikrs();

            Console.ReadKey();
        }
    }
}
