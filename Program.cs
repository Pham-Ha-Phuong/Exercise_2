using System;

class Program
{
    public static void Bai_1()
    {
        Console.WriteLine("Hello:");
        Console.WriteLine("Pham Ha Phuong");
    }
    public static void Bai_2()
    {
        Console.Write("Nhap so a: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Nhap so b: ");
        int b = int.Parse(Console.ReadLine());

        int sum = a + b;
        Console.WriteLine("Ket qua = " + sum);
    }
    public static void Bai_3()
    {
        Console.Write("Nhap so a: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Nhap so b: ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine("Ket qua = " + (a / b));
    }
    public static void Bai_4()
    {
        Console.WriteLine(-1 + 4 * 6);
        Console.WriteLine((35 + 5) % 7);
        Console.WriteLine(14 + -4 * 6 / 11);
        Console.WriteLine(2 + 15 / 6 * 1 - 7 % 2);
    }
    public static void Bai_5()
    {
        Console.Write("Nhap so a: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Nhap so b: ");
        int b = int.Parse(Console.ReadLine());

        int temp = a;
        a = b;
        b = temp;

        Console.WriteLine("Sau khi doi:");
        Console.WriteLine("a = " + a + ", b = " + b);

        Console.ReadKey();
    }
    public static void Bai_6()
    {
        Console.Write("Nhap so thu 1: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Nhap so thu 2: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Nhap so thu 3: ");
        int c = int.Parse(Console.ReadLine());

        Console.WriteLine($"{a} x {b} x {c} = {a * b * c}");
    }
    public static void Bai_7()
    {
        Console.Write("Nhap a: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Nhap b: ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine($"{a} + {b} = {a + b}");
        Console.WriteLine($"{a} - {b} = {a - b}");
        Console.WriteLine($"{a} * {b} = {a * b}");
        Console.WriteLine($"{a} / {b} = {a / b}");
        Console.WriteLine($"{a} % {b} = {a % b}");
    }
    public static void Bai_8()
    {
        Console.Write("Nhap so: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i <= 10; i++)
        {
            Console.WriteLine($"{n} * {i} = {n * i}");
        }
    }
    public static void Bai_9()
    {
        int a, b, c, d;

        Console.Write("Nhap so 1: ");
        a = int.Parse(Console.ReadLine());

        Console.Write("Nhap so 2: ");
        b = int.Parse(Console.ReadLine());

        Console.Write("Nhap so 3: ");
        c = int.Parse(Console.ReadLine());

        Console.Write("Nhap so 4: ");
        d = int.Parse(Console.ReadLine());

        Console.WriteLine("Trung binh = " + (a + b + c + d) / 4);
    }
    public static void Bai_10()
    {
        Console.Write("Nhap x: ");
        int x = int.Parse(Console.ReadLine());

        Console.Write("Nhap y: ");
        int y = int.Parse(Console.ReadLine());

        Console.Write("Nhap z: ");
        int z = int.Parse(Console.ReadLine());

        Console.WriteLine("(x+y)*z = " + (x + y) * z);
        Console.WriteLine("x*y + y*z = " + (x * y + y * z));
    }
    public static void Bai_11()
    {
        Console.Write("Nhap tuoi: ");
        int tuoi = int.Parse(Console.ReadLine());

        Console.WriteLine("Ban trong gia hon " + tuoi);
    }
    public static void Bai_12()
    {
        Console.Write("Nhap n: ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine($"{n} {n} {n} {n}");
        Console.WriteLine($"{n}{n}{n}{n}");
        Console.WriteLine($"{n} {n} {n} {n}");
        Console.WriteLine($"{n}{n}{n}{n}");
    }
    public static void Bai_13()
    {
        Console.Write("Nhap n: ");
        int n = int.Parse(Console.ReadLine()) ;

        Console.WriteLine($"{n}{n}{n}");
        Console.WriteLine($"{n} {n}");
        Console.WriteLine($"{n} {n}");
        Console.WriteLine($"{n} {n}");
        Console.WriteLine($"{n}{n}{n}");
    }
    public static void Bai_14()
    {
        Console.Write("Nhap do C: ");
        int c = int.Parse(Console.ReadLine());

        Console.WriteLine("Kelvin = " + (c + 273));
        Console.WriteLine("Fahrenheit = " + (c * 18 / 10 + 32));
    }
    public static void Bai_15()
    {
        Console.Write("Nhap chuoi: ");
        string s = Console.ReadLine();

        Console.WriteLine(s.Remove(1, 1));
        Console.WriteLine(s.Remove(9, 1));
        Console.WriteLine(s.Remove(0, 1));
    }
    public static void Bai_16()
    {
        Console.Write("Nhap chuoi: ");
        string s = Console.ReadLine();

        string result = s[s.Length - 1] + s.Substring(1, s.Length - 2) + s[0];
        Console.WriteLine(result);
    }
    public static void Bai_17()
    {
        Console.Write("Nhap chuoi: ");
        string s = Console.ReadLine();

        char first = s[0];

        Console.WriteLine(s + first);
    }
    public static void Bai_18()
    {
        Console.Write("Nhap a: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Nhap b: ");
        int b = int.Parse(Console.ReadLine());

        bool result = (a < 0 && b > 0) || (a > 0 && b < 0);

        Console.WriteLine(result);
    }
    public static void Bai_19()
    {
        Console.Write("Nhap a: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Nhap b: ");
        int b = int.Parse(Console.ReadLine());

        if (a == b)
            Console.WriteLine((a + b) * 3);
        else
            Console.WriteLine(a + b);
    }
    public static void Bai_20()
    {
        Console.Write("Nhap a: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Nhap b: ");
        int b = int.Parse(Console.ReadLine());

        int diff = Math.Abs(a - b);

        if (a > b)
            Console.WriteLine(diff * 2);
        else
            Console.WriteLine(diff);

    }
    public static void Main(string[] args)
    {
        Bai_20();
    }
}
