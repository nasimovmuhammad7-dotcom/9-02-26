class Program
{
    static int EvenCount(int n)
    {
        int cnt = 0;
        while (n > 0)
        {
            int a = n % 10;
            if (a % 2 == 0)
                cnt++;
            n /= 10;
        }
        return cnt;
    }
    static int OddCount(int n)
    {
        int cnt = 0;
        while (n > 0)
        {
            int a = n % 10;
            if (a % 2 != 0)
                cnt++;
            n /= 10;
        }
        return cnt;
    }
    static int DigitCount(int n)
    {
        int cnt = 0;
        while (n > 0)
        {
            cnt++;
            n /= 10;
        }
        return cnt;
    }
    static int SumDigit(int n)
    {
        int sum = 0;
        while (n > 0)
        {
            sum += n % 10;
            n /= 10;
        }
        return sum;
    }
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine("EvenCount :" + EvenCount(n));
        Console.WriteLine("OddCount :" + OddCount(n));
        Console.WriteLine("DigitCount :" + DigitCount(n));
        Console.WriteLine("SumDigit :" + SumDigit(n));
    }
}

2
int Add(int a, int b)
{
   return a+b;
}
int a=Convert.ToInt32(Console.ReadLine());
int b=Convert.ToInt32(Console.ReadLine());
Console.WriteLine(Add(a,b));

int Add(int a, int b)
{
   return a-b;
}
int a=Convert.ToInt32(Console.ReadLine());
int b=Convert.ToInt32(Console.ReadLine());
Console.WriteLine(Add(a,b));

int Add(int a, int b)
{
   return a/b;
}
int a=Convert.ToInt32(Console.ReadLine());
int b=Convert.ToInt32(Console.ReadLine());
Console.WriteLine(Add(a,b));

int Add(int a, int b)
{
   return a*b;
}
int a=Convert.ToInt32(Console.ReadLine());
int b=Convert.ToInt32(Console.ReadLine());
Console.WriteLine(Add(a,b));


TASK 3
int MinDigit (int n)
{
   int min=MinDigit 
   if(;;)
   Convert.ToInt32(System.Console.ReadLine())
    if (n>min) min=n
    {
        
    }
   
}