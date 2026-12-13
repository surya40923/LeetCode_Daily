namespace Leet_1844
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter String : ");string s = Console.ReadLine();
            Console.Write("Output : " + ReplaceDigits(s));
        }

        public static string ReplaceDigits(string s)
        {
            char[] chars = s.ToCharArray();
            for(int i = 1; i < chars.Length;i += 2)
            {
                chars[i] = (char)(chars[i - 1] + chars[i] - '0');
            }
            return new string(chars);
        }
    }
}
