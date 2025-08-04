namespace Assignment_5._1._2
{
    //Calculates the sum of the individual digits of an integer.
    //Status: Complete
    internal class Program
    {
        static void Main(string[] args)
        {
            uint value = GetInteger();
            Console.WriteLine($"The sum of the digits {value} is {AddIndividualDigits(value)}.");
            
        }
        static uint GetInteger()
        {
            uint value = 0;
            Console.WriteLine("Please enter a positive integer:");
            while (!UInt32.TryParse(Console.ReadLine(), out value))
            {
                Console.WriteLine("Invalid entry, please enter a positive integer.");

            }
            return value;
        }
        static uint AddIndividualDigits(uint num)
        {
            uint sum = 0;
            while (num > 0)
            {
                sum += num % 10;
                num = num / 10;
            }
            return sum;
        }
    }
}
