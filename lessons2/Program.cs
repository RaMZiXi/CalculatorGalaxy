using System;


namespace Som
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("введите действие");

            switch (Console.ReadLine())
            {
                case "+":
                    CalculatePlus();
                    break;
                case "-":
                    CalculateMinus();
                    break;
                case "*":
                    CalculateMultiply();
                    break;
                case "/":
                    CalculateDivide();
                    break;
                default:
                    Console.WriteLine("такого оператора не существует");
                    break;
            }

            static void CalculatePlus()
            {
                Console.WriteLine("введите первое число");
                int first = int.Parse(Console.ReadLine());
                Console.WriteLine("введите второе число");
                int second = int.Parse(Console.ReadLine());
                Console.WriteLine(second + first);
            }

            static void CalculateMinus()
            {
                Console.WriteLine("введите первое число");
                int first = int.Parse(Console.ReadLine());
                Console.WriteLine("введите второе число");
                int second = int.Parse(Console.ReadLine());
                Console.WriteLine(first - second);
            }

            static void CalculateMultiply()
            {
                Console.WriteLine("введите первое число");
                int first = int.Parse(Console.ReadLine());
                Console.WriteLine("введите второе число");
                int second = int.Parse(Console.ReadLine());
                Console.WriteLine(second * first);
            }
            static void CalculateDivide()
            {
                Console.WriteLine("введите первое число");
                int first = int.Parse(Console.ReadLine());
                Console.WriteLine("введите второе число");
                int second = int.Parse(Console.ReadLine());

                if (second == 0)
                {
                    Console.WriteLine("на ноль не дели");
                }
                else
                {
                    Console.WriteLine(first / second);
                }
            }
        }
    }
}



/* тип byte 0 - 255
sbyte ( -128 - 127
short (int 16) -12768 - 32767
ushort 0 - 65535
int -2147483648 - 2147483647
uint long ulong - дохрена

float double decimal - используется для хранение десятичных чисел

string - для букв, максимума нет
char - (пробел) - макс ? (предназначен для символов)

bool Min - False, Max - True

object - может хранить любое число (и целое, и дробное число, и строку, и букв)
dynamic - тоже самое, что и object, но может меняться на ходу
*/