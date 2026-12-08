// task1
{
int maxx=int.MinValue;
for (;;)
{
int a= Convert.ToInt32(Console.ReadLine());
    if (a==0)break;
if (maxx < a)
{
    maxx=a;
}   
}
Console.WriteLine($"{maxx} ");
}


// task2-1

{double a= double.Parse(Console.ReadLine());
int n=int.Parse(Console.ReadLine());

double sum=1;

for(double i = 1; i <= n; i++)
{
    sum=sum+Math.Pow(a,i);
}
Console.WriteLine(sum);}


// task2-2
{double a=double.Parse(Console.ReadLine());
int n=int.Parse(Console.ReadLine());

double sum=1;
double pow=1;

for (int i = 1; i <= n; i++)
{
    pow=pow*a; 
    sum=sum+pow;  
}
Console.WriteLine(sum);
}

// task3
{int cnt = 0;
int sum = 0;
for (;;)
{
    int a = int.Parse(Console.ReadLine());
    if (a == 0)
    {
        cnt++;
        if (cnt == 2)
        {
            break;
        }
    }
    else
    {
        cnt = 0;
        sum += a;
    }
}
Console.WriteLine(sum);}

// task4
{int n =int.Parse(Console.ReadLine());
int[] arr =new int [n];
for (int i = 0; i < n; i++)
{
    arr[i]=int.Parse(Console.ReadLine());
}
int found=0;
for (int i = 0; i < n-1; i++)
{
    if((arr[i]>0 && arr[i+1]>0) ||(arr[i]<0 && arr[i + 1] < 0))
    {
        found=1;
        break;
    }
}
if (found == 1)
{
    System.Console.WriteLine("YES");
}
else
{
    System.Console.WriteLine("NO");
}}

// task5
{int a=int.Parse(Console.ReadLine());
int cnt=0;
int[] arr=new int[a];

for (int i = 0; i < a; i++)
{
 arr[i]=int.Parse(Console.ReadLine());   
}
for(int i = 0; i < a; i++)
{
    cnt=0;
    for(int j = 0; j < a; j++)
    {
        if(arr[i]==arr[j]){
        cnt++;
        }
    }
    if (cnt >= 2)
    {
        System.Console.Write(arr[i]+" ");
    }
}}


// task6
{int min=int.MaxValue;
    int a=int.Parse(Console.ReadLine());
int[] arr=new int[a];
for (int i=0;i<a;i++)
{
    arr[i]=int.Parse(Console.ReadLine());
}
for(int i = 0; i < a; i++)
{
    if (arr[i] < min)
    {
        min=arr[i];
    }
}
System.Console.WriteLine($"Min: {min}");
}
// task7
{int sum=0;
int cnt=0;
for (; ; )
{
    System.Console.WriteLine($"Give a number: ");
    int a=int.Parse(Console.ReadLine()!);
    if (a==0)break;
    if (a > 0 || a<0)
    {
        cnt++;
        sum+=a;
    }
}
    System.Console.WriteLine($"Sum of numbers: {sum}");
    System.Console.WriteLine($"Count of numbers: {cnt}");
}

// task8
{int sum = 0;
int pow = 1;

int a = int.Parse(Console.ReadLine()!);
string sumExpr = "";
string powExpr = "";

for (; ; )
{
    if (a == 0) break;
    int digit = a % 10;
    a = a / 10;
    sum += digit;
    pow *= digit;
    if (sumExpr == "")
    {
        sumExpr = digit.ToString();
        powExpr = digit.ToString();
    }
    else
    {
        sumExpr = digit + "+" + sumExpr;
        powExpr = digit + "*" + powExpr;
    }
}
Console.WriteLine($"{sumExpr}={sum}");
Console.WriteLine($"{powExpr}={pow}");
}
// task9-1
{int a=int.Parse(Console.ReadLine()!);
int a1=a%10;
int a2=a/10%10;
int a3=a/100%10;
int a4=a/1000%10;
int a5=a/10000%10;
System.Console.WriteLine($"{a1}{a2}{a3}{a4}{a5}");
}

// task9-2
{int a = int.Parse(Console.ReadLine()!);
int rev = 0;

for (int i=a; i > 0; i /= 10)
{
    int digit = i % 10;
    rev = rev * 10 + digit;
}

Console.WriteLine(rev);}

// task9-3
{string s=Console.ReadLine()!;

for (int i=s.Length - 1; i >= 0; i--)
{
    Console.Write(s[i]);
}
System.Console.WriteLine();
}

// task10
{int n=int.Parse(Console.ReadLine()!);
int[] arr=new int [n];

for(int i = 0; i < n; i++)
{
    arr[i]=int.Parse(Console.ReadLine()!);
}
for(int i = 0; i < n; i++)
{
    int deliteli=0;
    for (int j = 1; j <= arr[i]; j++)
    {
        if (arr[i] % j == 0)
        {
            deliteli++;
        }
    }
    if (deliteli != 2)
    {
        Console.Write($"{arr[i]} ");
    }
}}