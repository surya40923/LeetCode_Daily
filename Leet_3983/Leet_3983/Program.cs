namespace Leet_3983
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter s : ");string s = Console.ReadLine();
            Console.Write("Enter t : ");string t = Console.ReadLine();
            Console.Write("Output : " + CanMakeSubsequence(s,t));
        }

        public static bool CanMakeSubsequence(string s, string t)
        {
            int n = s.Length;
            int a = 0, b = 0;

            foreach (char c in t)
            {
                if (b < n && s[b] == c)
                {
                    b++;
                }

                b = Math.Max(b, Math.Min(a + 1, n));

                if (a < n && s[a] == c)
                {
                    a++;
                }

                if (b == n)
                {
                    return true;
                }
            }

            return false;
        }

    }
}
