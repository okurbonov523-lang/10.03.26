// Task-1
// int Factroial(int n)
// {
//     if (n <= 1)
//     {
//         return 1;
//     }
//     else
//     {
//         return n*Factroial(n-1);
//     }
// }
// int n = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(Factroial(5));

// Task-2
// int Fibonacci(int a)
// {
//     if (a <= 1)
//     {
//         return a;
//     }
//     else
//     {
//         return Fibonacci(a - 1) + Fibonacci(a - 2);
//     }
// }
// int a = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(Fibonacci(a));


// Task-3

// int DoubleFac


// int DoubleFactorial(int n)
// {
//     if (n <= 1)
//     {
//         return 1;
//     }
//     else
//     {
//         return n*DoubleFactorial(n-2);
//     }
// }
// System.Console.WriteLine(DoubleFactorial(9));

// HomeTask
// T-1


// void Nums(int a)
// {
//  if(a<=0) return;

//  Nums(a-1);
//  System.Console.WriteLine(a);

// }
// Nums(10);

// Task-2

// void Nums(int a)
// {
//     if(a<=0) return;
//     System.Console.Write(a+" ");
//     Nums(a-1);
// }
// Nums(10);

// Task-3

// int Sum(int n)
// {
//     if (n <= 1)
//     {
//         return 1;
//     }
//     else
//     {
//         return n+Sum(n-1);
//     }
// }

// System.Console.WriteLine(Sum(10));

// Task-4
// void Digits(int a)
// {
//     if (a <= 0)
//     {
//         return;
//     }
//     Digits(a/10);
//     System.Console.Write(a%10+" ");  
// }
// Digits(1234);

// Task-5
// int Sum(int a)
// {
//     int count=0;
//     if (a <= 1)
//     {
//         return 1;
//     }
// return 1+Sum(a/10);
// }
// System.Console.WriteLine(Sum(1234));

// Task-6
// void Even(int a, int b)
// {
//     if (a > b)
//     {
//         return;
//     }
//     if(a%2==0)
//     {
//          System.Console.Write(a+" ");
//     }
//     Even(a+1,b);
// }
// void Odd(int a, int b)
// {
//     if (a > b)
//     {
//         return;
//     }
//     if(a%2!=0)
//     {
//          System.Console.Write(a+" ");
//     }
//     Odd(a+1,b);
// }
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine("All even numbers from 1 to 20 are :");
// Even(a,b);
// System.Console.WriteLine();
// System.Console.WriteLine("All odd numbers from 1 to 20 are :");
// Odd(a,b);
