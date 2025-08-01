namespace mssa_week3challenge2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(SumDigitsInString("1q2w3e"));         // Output: 6
            Console.WriteLine(SumDigitsInString("L0r3m.1p5um"));   // Output: 9
            Console.WriteLine(SumDigitsInString(""));              // Output: 0
        }

        static int SumDigitsInString(string input)
        {
            return input.Where(char.IsDigit)
                        .Select(c => int.Parse(c.ToString()))
                        .Sum();
        }
    }
}
