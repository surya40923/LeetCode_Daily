namespace Leet_3947
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        public static int MaximumSaleItems(int[][] items, int budget)
        {
            Array.Sort(items, (a, b) => a[1].CompareTo(b[1]));

            int mx = 0;

            foreach (int[] item in items)
                mx = Math.Max(mx, item[0]);

            int[] freq = new int[mx + 1];

            foreach (int[] item in items)
                freq[item[0]]++;

            for (int i = 1; i <= mx; i++)
            {
                if (freq[i] > 0)
                {
                    for (int j = i * 2; j <= mx; j += i)
                    {
                        freq[i] += freq[j];
                    }
                }
            }

            int mn = items[0][1];

            long ans = 0;
            long currBudget = budget;

            foreach (int[] item in items)
            {
                int factor = item[0];
                int price = item[1];

                if (price > mn * 2)
                    break;

                int cnt = freq[factor] - 1;

                if (cnt > 0)
                {
                    long take = Math.Min((long)cnt, currBudget / price);

                    ans += take * 2;
                    currBudget -= take * price;
                }
            }

            ans += currBudget / mn;

            return (int)ans;
        }
    }
}
