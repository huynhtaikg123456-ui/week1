using System;

class LinearEquation   // Phương trình bậc 1: ax + b = 0
{
    protected double a, b;

    public LinearEquation(double a, double b)
    {
        this.a = a;
        this.b = b;
    }

    public virtual void Solve()
    {
        if (a == 0)
        {
            if (b == 0)
                Console.WriteLine("Phuong trinh vo so nghiem.");
            else
                Console.WriteLine("Phuong trinh vo nghiem.");
        }
        else
        {
            double x = -b / a;
            Console.WriteLine($"Nghiem: x = {x}");
        }
    }
}

class QuadraticEquation : LinearEquation   // Phương trình bậc 2: ax² + bx + c = 0
{
    private double c;

    public QuadraticEquation(double a, double b, double c) : base(a, b)
    {
        this.c = c;
    }

    public override void Solve()
    {
        if (a == 0)     // Nếu a = 0 → trở thành PT bậc 1, dùng luôn logic lớp cha
        {
            Console.WriteLine("Phuong trinh tro thanh bac 1:");
            base.Solve();
            return;
        }

        double delta = b * b - 4 * a * c;

        if (delta < 0)
        {
            Console.WriteLine("Phuong trinh vo nghiem.");
        }
        else if (delta == 0)
        {
            double x = -b / (2 * a);
            Console.WriteLine($"Phuong trinh có nghiem kep: x = {x}");
        }
        else
        {
            double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
            double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
            Console.WriteLine($"x1 = {x1}, x2 = {x2}");
        }
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Nhap a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Nhap b: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Nhap c: ");
        double c = double.Parse(Console.ReadLine());

        QuadraticEquation eq = new QuadraticEquation(a, b, c);
        eq.Solve();
    }
}