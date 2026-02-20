// See https://aka.ms/new-console-template for more information
int a = 8;
int b = 7;
int c = 6;

if (a > b)
{
    if (a > c)
    {
        Console.WriteLine("A is the greatest");
    }
     else
    {
        Console.WriteLine("C is the greatest");
    }
} 
else
{
     if (b > c)
    {
        Console.WriteLine("B is the greatest");
    } else
    {
        Console.WriteLine("C is the greatest");
    }
}
