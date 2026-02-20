// See https://aka.ms/new-console-template for more information

int num1 = -1;
int num2 = 2;
int num3 = 3;

string sign = "";
if (num1 < 0 || num2 < 0 || num3 < 0)
{
    sign += "-";
    Console.WriteLine(sign);
} else
{
    sign += "+";
    Console.WriteLine(sign);
};