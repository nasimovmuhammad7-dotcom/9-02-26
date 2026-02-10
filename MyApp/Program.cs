void PrintFromNumberToOne(int a)
{
    for(int i=a; i>0; i--)
    {
        System.Console.Write(i+" ");
    }

}
int a=Convert.ToInt32(Console.ReadLine());
PrintFromNumberToOne(a);


2
int Sum(int a, int b, int c, int d)
{
    return a+b+c+d;
}
int a=Convert.ToInt32(System.Console.ReadLine());
int b=Convert.ToInt32(System.Console.ReadLine());
int c=Convert.ToInt32(System.Console.ReadLine());
int d=Convert.ToInt32(System.Console.ReadLine());
System.Console.WriteLine(Sum(a,b,c,d));

3
int rev (int n)
{
    int rev=0;
    for(int i=n; i>0;i/=10)
    {
        rev=rev*10+i%10;
    }
    return rev;

}
int n=Convert.ToInt32(System.Console.ReadLine());
System.Console.WriteLine(rev(n));

4
void PrintSrars(int n)
{
    for(int i=0; i<=n; i++)
    {
        System.Console.Write('*');
    }
}
int n=Convert.ToInt32(System.Console.ReadLine());
PrintSrars(n);

s2
void PrintSquare(int n)
{
    for(int i=1;i<=n;i++)
    {
        for (int j=1; j<=n;j++)
        {
            System.Console.Write('*');
        }
        System.Console.WriteLine(" ");
    }
}
int n=Convert.ToInt32(System.Console.ReadLine());
PrintSquare (n);

s3
void PrintRectangle(int a, int b)
{
    for(int i=1; i<=b; i++)
    {
        for(int j=1;j<=a; j++)
        {
            System.Console.Write('*');
        }
        System.Console.WriteLine(" ");
    }
}
int a=Convert.ToInt32(System.Console.ReadLine());
int b=Convert.ToInt32(System.Console.ReadLine());
PrintRectangle(a,b);

s4
void PrintStars(int a)
{
    for(int i = 1; i <= a; i++)
    {
        for(int j = 1; j <= i; j++)
        {
            Console.Write("*");
        }
        Console.WriteLine();
    }
}

int a = Convert.ToInt32(Console.ReadLine());
PrintStars(a);

T5 s1
???????

sec 2
void PrintStars(int a)
{
    for(int i   =1; i<=a; i++)
    {
        for(int j=1; j<=a-i; j++)
        {
            Console.Write(" ");
        }
        for(int l=1; l<=i; l++)
        {
            Console.Write("*");
        }
        Console.WriteLine();
    }
}

int a=Convert.ToInt32(Console.ReadLine());
PrintStars(a);

sec3
void PrintStars(int a)
{
    for(int i   =1; i<=a; i++)
    {
        for(int j=1; j<=a-i; j++)
        {
            Console.Write(" ");
        }
        for(int l=0; l<=2*i; l++)
        {
            Console.Write("*");
        }
        Console.WriteLine();
    }
}

int a=Convert.ToInt32(Console.ReadLine());
PrintStars(a);