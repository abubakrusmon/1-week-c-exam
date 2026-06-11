// Task 8

// int x = Convert.ToInt32(Console.ReadLine());
// int y = Convert.ToInt32(Console.ReadLine());
// int n = 1;
// void swap(int x, int y,int n)
// {
//     n = x;
//     x = y;
//     y = n;
//     Console.WriteLine("x = " + x);
//     Console.WriteLine("y = " + y);
// }
// swap(x,y,n);


// Task 4

// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for(int i = 0 ; i<n ; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i = 0 ; i<n ; i++)
// {
//     if(a[i] > 0)
//     {
//         Console.Write(0 + " ");
//     }
//     else
//     {
//         Console.Write(a[i] + " ");
//     }
// }

// Task 5

// using System.Security.Cryptography;

// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];
// int cnt = 0;

// for(int i = 0 ; i<n ; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }
// int b = Convert.ToInt32(Console.ReadLine());
// for(int i = 0 ; i<n ; i++)
// {
//  if(a[i] == b)
//     {
//         cnt++;
//     }   
// }
// Console.WriteLine(cnt);


// Task 9

// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for(int i = 0 ; i< n; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }
// int m = Convert.ToInt32(Console.ReadLine());

// for(int i = 0; i<n ; i++)
// {
//     Console.Write(m+a[i] + " ");
// }

// Task 7

// int n = Convert.ToInt32(Console.ReadLine());
// int sum(int n)
// {
//     int sum = 0;
//     for(int i = n ; i>0; i /= 10)
//     {
//         int m = i%10;
//         sum+=m;
//     }
//     return sum;
// }
// Console.WriteLine(sum(n));

// Task 2

// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];

// for(int i = 0 ; i < n ; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }
// int b = Convert.ToInt32(Console.ReadLine());
// for(int i = 0 ; i< n ; i++)
// {
//     if(i == b)
//     {
//         continue;
//     }
//     Console.Write(a[i] + " ");
// }

// Task 1

// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];
// int cnt = 0;

// for(int i =  0 ; i<n ; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i = 0 ; i<n ; i++)
// {
//    if(a[i] != a[i + 1])
//     {
//         cnt++;
//     } 
// }
// Console.WriteLine(cnt);

// Task 3

// int n = Convert.ToInt32(Console.ReadLine());
// int[] a = new int[n];
// int min = 9999;
// int max = -9999;

// for(int i = 0 ; i<n ; i++)
// {
//     a[i] = Convert.ToInt32(Console.ReadLine());
// }
// for(int i = 0 ; i < n ; i++)
// {
//     if (min > a[i])
//     {
//         min = a[i];
//     }
//     if( max < a[i])
//     {
//         max = a[i];
//     }
// }
// int m = 0;
// for(int i = 0 ;i < n ; i++)
// {
//     if(max > a[i] && min < a[i])
//     {
//        m  = a[i]; 
//     } 
// }
// Console.WriteLine( min , m , max );

// Task 10 

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());

// for(int i = a ; i<=b ; i++)
// {
//     if (i % 2 == 0)
//     {
//         Console.Write(i + " ");
//     }
// }
// Console.WriteLine(" ");
// for(int i = a ; i<=b ; i++)
// {
//     if (i % 2 != 0)
//     {
//         Console.Write(i + " ");
//     }
// }







