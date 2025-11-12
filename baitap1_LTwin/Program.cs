using System;

namespace GiaiPhuongTrinh
{
    public class GiaiPhuongTrinhBac1
    {
        protected double heSoA;
        protected double heSoB;

        public GiaiPhuongTrinhBac1(double a, double b)
        {
            heSoA = a;
            heSoB = b;
        }

        public virtual string GiaiPT()
        {
            if(heSoA == 0)
            {
                if (heSoB == 0) return "Phuong trinh vo so nghiem";
                else return "Phuong trinh vo nghiem";
            }
            else
            {
                double x = -heSoB / heSoA;
                return $"Phuong trinh co nghiem x = {x}";
            }
        }
    }

    public class GiaiPhuongTrinhBac2 : GiaiPhuongTrinhBac1
    {
        protected double heSoA_bac2;
        public GiaiPhuongTrinhBac2(double a, double b, double c) : base(b, c)
        {
            this.heSoA_bac2 = a;
        }

        public override string GiaiPT()
        {
            double a =  heSoA_bac2;
            double b = base.heSoA;
            double c = base.heSoB;

            if (a == 0)
            {
                return base.GiaiPT();
            }
            else
            {
                double delta = b * b - 4 * a * c;

                if (delta < 0)
                {
                    return "Phuong trinh vo nghiem ";
                }
                else if (delta == 0)
                {
                    double x_kep = -b / (2 * a);
                    return $"Phuong tirnh co nghiem kep: x1 = x2 = {x_kep}";
                }
                else 
                {
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                    return $"Phuong trinh co 2 nghiem phan biet:\nx1 = {x1}\nx2 = {x2}";
                }
            }
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("CHUONG TRINH GIAI PHUONG TRINH BAC 2 (aX^2 + bX + c = 0)");

            double a = NhapHeSo("Nhap he so a: ");
            double b = NhapHeSo("Nhap he so b: ");
            double c = NhapHeSo("Nhap he so c: ");


            GiaiPhuongTrinhBac2 giaiToan = new GiaiPhuongTrinhBac2(a, b, c);

            string ketQua = giaiToan.GiaiPT();

            Console.WriteLine("\nKet qua:");
            Console.WriteLine(ketQua);

            Console.ReadKey();
        }

  
        private static double NhapHeSo(string message)
        {
            double heSo;
            while (true)
            {
                Console.Write(message);
                if (double.TryParse(Console.ReadLine(), out heSo))
                {
                    return heSo;
                }
                else
                {
                    Console.WriteLine("Giá trị nhập không hợp lệ. Vui lòng nhập lại một số.");
                }
            }
        }
    }
}