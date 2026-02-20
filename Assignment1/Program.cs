// See https://aka.ms/new-console-template for more information
using System.Runtime.CompilerServices;

int num1 = 5;
int num2 = 6;

if (num1 > num2)
{
    int temp = num1;
    num1 = num2;
    num2 = temp;
    Console.WriteLine(num1);
    Console.WriteLine(num2);
    Console.WriteLine("Num1 is greater than Num2");
}
else if (num1 == num2)
{
   Console.WriteLine("Num1 is equal to Num2"); 
}
else
{
    Console.WriteLine(num1);
    Console.WriteLine(num2);
    Console.WriteLine("Num1 is less than Num2");
}