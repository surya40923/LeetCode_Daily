
namespace Leet_2301
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter string : ");
            string s = Console.ReadLine();
            Console.Write("Enter sub : ");
            string sub = Console.ReadLine();
            Console.Write("Enter mapping : ");
            string map = Console.ReadLine();
            char[][] mapping = map.Trim('[',']').Split("],[")
                .Select(x => x.Trim('[',']').Split(",")
                .Select(c => c.Trim()[0]).ToArray())
                .ToArray();
            Console.Write("Output : " + MatchReplacement(s,sub,mapping));
        }

        public static bool MatchReplacement(string s, string sub, char[][] mappings)
        {
            Dictionary<char, HashSet<char>> map = new Dictionary<char, HashSet<char>>();

            foreach (char[] c in mappings)
            {
                if (!map.TryGetValue(c[0],out HashSet<char> set))
                {
                    set = new HashSet<char>();
                    map[c[0]] = set;
                }
                set.Add(c[1]);
            }

            int n = s.Length;
            int m = sub.Length;

            for(int i = 0;i <= n - m;i++)
            {
                bool match = true;
                for (int j = 0; j < m; j++)
                {
                    char cS = s[i + j];
                    char cSub = sub[j];
                    if (cS != cSub && (!map.TryGetValue(cSub, out HashSet<char> allowed) || !allowed.Contains(cS)))
                    {
                        match = false;
                        break;
                    }
                }
                if (match) return true;
            }
            return false;
        }
    }
}
