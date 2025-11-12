using System;

public class PhuongTrinhBac2 : PhuongTrinhBac1
{
    private double c;

    public PhuongTrinhBac2(double a, double b, double c) : base(b, c)
    {
        this.a = a;
        this.c = c;
    }

    public override void GiaiPhuongTrinh()
    {
        if (a == 0)
        {
            Console.WriteLine("Đây là phương trình bậc 1:");
            base.GiaiPhuongTrinh();
        }
        else
        {
            double delta = b * b - 4 * a * c;
            
            if (delta < 0)
                Console.WriteLine("Phương trình vô nghiệm");
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                Console.WriteLine($"Phương trình có nghiệm kép: x = {x}");
            }
            else
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                Console.WriteLine($"Phương trình có 2 nghiệm: x1 = {x1}, x2 = {x2}");
            }
        }
    }
}