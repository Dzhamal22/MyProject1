using System.Runtime.InteropServices;

System.Console.WriteLine("введите первое значение");
int a = Convert.ToInt32(Console.ReadLine());
System.Console.WriteLine("ввкдите второе значение");
int b = Convert.ToInt32(Console.ReadLine());

System.Console.WriteLine("выбери операцию: - + /");

char c = Console.ToChar(Console.ReadLine()!);
double res = c == '+' ? a + b : c == '-' ? a - b : c == '*' ? a * b : c == '/' ? a / b :


System.Console.WriteLine($"Результат:{a} {c} {b} = {res}");