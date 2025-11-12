using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== GIẢI PHƯƠNG TRÌNH BẬC 2 ===");
        Console.Write("Nhập hệ số a: ");
        double a = double.Parse(Console.ReadLine());
        
        Console.Write("Nhập hệ số b: ");
        double b = double.Parse(Console.ReadLine());
        
        Console.Write("Nhập hệ số c: ");
        double c = double.Parse(Console.ReadLine());

        PhuongTrinhBac2 pt = new PhuongTrinhBac2(a, b, c);
        pt.GiaiPhuongTrinh();
        
        Console.ReadKey();
    }
}