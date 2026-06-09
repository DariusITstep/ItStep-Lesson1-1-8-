using System.Diagnostics.CodeAnalysis;

namespace Lesson1_Base
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TASK 1
            Console.WriteLine("TASK 1");
            Console.Write("It's easy to win forgiveness for being wrong;\n " +
                "\tbeing right is what gets you into real trouble.\n" +
                "Bjarne Stroustrup\n\n");

            // TASK 2
            Console.WriteLine("TASK 2");

            int sumNumbers = 0;
            int mulNumbers = 1;
            int maxNumber = 0;
            int minNumber = 0;
            string numsStr = "";

            int i = 1;
            while (i <= 5)
            {
                Console.Write($"Enter {i} number(int): ");
                if (int.TryParse(Console.ReadLine(), out int curNumber))
                {
                    sumNumbers += curNumber;
                    mulNumbers *= curNumber;

                    if (i == 1)
                    {
                        maxNumber = curNumber;
                        minNumber = curNumber;
                    }
                    if (curNumber < minNumber) minNumber = curNumber;
                    if (curNumber > maxNumber) maxNumber = curNumber;

                    numsStr += Convert.ToString(curNumber) + (i < 5 ? ", " : "");
                    i++;
                }
                else
                {
                    Console.WriteLine($"Number {i} is invalid input. Try again!");
                    continue;
                }

            }
            Console.WriteLine($"Current numbers: {numsStr}");
            Console.WriteLine($"Sum: {sumNumbers}, Mul: {mulNumbers}, Max: {maxNumber}, Min: {minNumber}");

            // TASK 3
            Console.WriteLine("\nTASK 3");

            string resNum = "";
            while (true)
            {
                Console.Write("Enter 6-th digits number: ");
                string numStr = Console.ReadLine();

                if (int.TryParse(numStr, out int number) && numStr.Length == 6)
                {
                    numStr = Convert.ToString(number);
                    for (int j = numStr.Length - 1; j >= 0; j--)
                    {
                        resNum += numStr[j];
                    }
                    break;
                }
                else
                {
                    Console.WriteLine($"You input {numStr} is invalid. Try again!");
                    continue;
                }
            }
            Console.WriteLine($"Revers number: {resNum}");

            // TASK 4
            Console.WriteLine("\nTASK 4");

            int start;
            int end;

            while (true)
            {
                Console.Write("Enter start range (0+): ");
                string inputStart = Console.ReadLine();

                if (!int.TryParse(inputStart, out start) || start < 0)
                {
                    Console.WriteLine($"{inputStart} - invalid input. Try again!");
                    continue;
                }
                Console.Write("Enter end range (0+): ");
                string inputEnd = Console.ReadLine();

                if (!int.TryParse(inputEnd, out end) || end < 0)
                {
                    Console.WriteLine($"{inputEnd} - invalid input. Try again!");
                    continue;
                }

                if (start == end)
                {
                    Console.WriteLine($"Error: {start} = {end} - range is disable");
                    continue;
                }
                if (start > end) { (start, end) = (end, start); }

                string fibStr = "";
                int a = 0;
                int b = 1;

                while (a <= end)
                {
                    if (a >= start)
                    {
                        fibStr += a + " ";
                    }

                    int next = a + b;
                    a = b;
                    b = next;
                }
                Console.WriteLine($"Fibanachi list-range: {fibStr}");
                break;
            }

            // TASK 5
            Console.WriteLine("\nTASK 5");
            int A;
            int B;

            while (true)
            {
                Console.Write("Enter A: ");
                string inputA = Console.ReadLine();

                if (!int.TryParse(inputA, out A))
                {
                    Console.WriteLine($"{inputA} - invalid input. Try again!");
                    continue;
                }
                Console.Write("Enter B: ");
                string inputB = Console.ReadLine();

                if (!int.TryParse(inputB, out B))
                {
                    Console.WriteLine($"{inputB} - invalid input. Try again!");
                    continue;
                }

                if (A >= B)
                {
                    Console.WriteLine("A must be small then B! Try again!");
                    continue;
                }

                for (int k = A; k <= B; k++)
                {
                    int count = (k < 0) ? -k : k;
                    for (int countStart = 0; countStart < count; countStart++)
                    {
                        Console.Write(k + " ");
                    }
                    Console.Write("\n");
                }
                break;
            }

            // TASK 6
            Console.WriteLine("\nTASK 6");

            while (true)
            {
                Console.Write("Choice symbol: ");
                string inputSym = Console.ReadLine();

                if (inputSym.Length != 1)
                {
                    Console.WriteLine("Wrong input!");
                    continue;
                }

                char sym = inputSym[0];

                Console.Write("Enter length (1-10): ");
                string inputLen = Console.ReadLine();

                if (!int.TryParse(inputLen, out int len) || len <= 0 || len > 10)
                {
                    Console.WriteLine("Invalid length!");
                    continue;
                }

                Console.Write("Choice direction (V or H): ");
                string inputDir = Console.ReadLine();

                if (inputDir.Length != 1)
                {
                    Console.WriteLine("Wrong choice!");
                    continue;
                }

                char dir = char.ToUpper(inputDir[0]);

                if (dir != 'V' && dir != 'H')
                {
                    Console.WriteLine("Wrong choice!");
                    continue;
                }

                for (int ch = 0; ch < len; ch++)
                {
                    if (dir == 'H')
                    {
                        Console.Write(sym);     
                    }
                    else
                    {
                        Console.WriteLine(sym); 
                    }
                }
                break;
            }

            // TASK 7
            Console.WriteLine("\nTASK 7");

            while (true)
            {
                Console.Write("Emter number: ");
                if (!int.TryParse(Console.ReadLine(), out int num) || num < 1)
                {
                    Console.WriteLine($"Wrong input, try again!");
                    continue;
                }

                string strNums = "";
                for (int n = 1; n <= num; ++n)
                {
                    int temp = n;
                    int rev = 0;

                    while (temp > 0)
                    {
                        rev = rev * 10 + temp % 10;
                        temp /= 10;
                    }

                    if (rev == n)
                    {
                        strNums += n + " ";
                    }
                }
                Console.WriteLine($"Pool polindroms: {strNums}");
                break;
            }

            // TASK 8
            Console.WriteLine("\nTASK 8");

            while(true)
            {
                Console.Write("Emter number of heigth: ");
                if (!int.TryParse(Console.ReadLine(), out int num) || num <= 1)
                {
                    Console.WriteLine($"Wrong input, try again!");
                    continue;
                }

                for (int h = 1; h <= num; ++h)
                {
                    for (int j = 1; j <= h; ++j)
                    {
                        Console.Write(j + " ");
                    }
                    Console.WriteLine();
                }                
                break;
            }
        }       
    }
}
