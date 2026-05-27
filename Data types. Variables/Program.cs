namespace Data_types._Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Завдання 1
            Console.WriteLine("It's easy to win forgiveness for being wrong;");
            Console.WriteLine("being right is what gets you into real trouble.");
            Console.WriteLine("Bjarne Stroustrup");
            Console.WriteLine();

            // Завдання 2
            Console.WriteLine("Enter five numbers:");
            int number1 = ReadInt();
            int number2 = ReadInt();
            int number3 = ReadInt();
            int number4 = ReadInt();
            int number5 = ReadInt();

            int sum = number1 + number2 + number3 + number4 + number5;
            int max = Math.Max(number1, Math.Max(number2, Math.Max(number3, Math.Max(number4, number5))));
            int min = Math.Min(number1, Math.Min(number2, Math.Min(number3, Math.Min(number4, number5))));
            int product = number1 * number2 * number3 * number4 * number5;

            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Max: {max}");
            Console.WriteLine($"Min: {min}");
            Console.WriteLine($"Product: {product}");
            Console.WriteLine();

            // Завдання 3
            Console.WriteLine("Enter a six-digit number:");
            int sixDigitNumber = ReadInt();
            int reversedNumber = 0;

            reversedNumber = reversedNumber * 10 + sixDigitNumber % 10;
            sixDigitNumber /= 10;
            reversedNumber = reversedNumber * 10 + sixDigitNumber % 10;
            sixDigitNumber /= 10;
            reversedNumber = reversedNumber * 10 + sixDigitNumber % 10;
            sixDigitNumber /= 10;
            reversedNumber = reversedNumber * 10 + sixDigitNumber % 10;
            sixDigitNumber /= 10;
            reversedNumber = reversedNumber * 10 + sixDigitNumber % 10;
            sixDigitNumber /= 10;
            reversedNumber = reversedNumber * 10 + sixDigitNumber % 10;

            Console.WriteLine($"Reversed number: {reversedNumber}");
            Console.WriteLine();

            // Завдання 4
            Console.WriteLine("Enter the start of the range:");
            int rangeStart = ReadInt();
            Console.WriteLine("Enter the end of the range:");
            int rangeEnd = ReadInt();

            int first = 0;
            int second = 1;

            while (first <= rangeEnd)
            {
                if (first >= rangeStart)
                {
                    Console.Write(first + " ");
                }

                int next = first + second;
                first = second;
                second = next;
            }

            Console.WriteLine();
            Console.WriteLine();

            // Завдання 5
            Console.WriteLine("Enter A:");
            int a = ReadInt();
            Console.WriteLine("Enter B:");
            int b = ReadInt();

            for (int i = a; i <= b; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write(i + " ");
                }

                Console.WriteLine();
            }

            Console.WriteLine();

            // Завдання 6
            Console.WriteLine("Enter line length:");
            int length = ReadInt();
            Console.WriteLine("Enter filler character:");
            char filler = Convert.ToChar(ReadText());
            Console.WriteLine("Enter line direction (horizontal/vertical):");
            string direction = ReadText();

            if (direction == "horizontal")
            {
                for (int i = 0; i < length; i++)
                {
                    Console.Write(filler);
                }
            }
            else if (direction == "vertical")
            {
                for (int i = 0; i < length; i++)
                {
                    Console.WriteLine(filler);
                }
            }
        }

        static int ReadInt()
        {
            return Convert.ToInt32(ReadText());
        }

        static string ReadText()
        {
            return Console.ReadLine()!.TrimStart('\uFEFF');
        }
    }
}
