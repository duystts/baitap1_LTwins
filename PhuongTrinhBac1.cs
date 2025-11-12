using System;

public class PhuongTrinhBac1
{
    protected double a, b;

    public PhuongTrinhBac1(double a, double b)
    {
        this.a = a;
        this.b = b;
    }

    public virtual void GiaiPhuongTrinh()
    {
        if (a == 0)
        {
            if (b == 0)
                Console.WriteLine("Phương trình có vô số nghiệm");
            else
                Console.WriteLine("Phương trình vô nghiệm");
        }
        else
        {
            double x = -b / a;
            Console.WriteLine($"Nghiệm của phương trình: x = {x}");
        }
    }
}