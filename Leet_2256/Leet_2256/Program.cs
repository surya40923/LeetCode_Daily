namespace Leet_2256
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Array : ");
            string input = Console.ReadLine();
            int[] nums = input.Trim('[',']').Split(",").Select(int.Parse).ToArray();
            Console.WriteLine("Output : " + MinimumAverageDifference(nums));
        }

        public static int MinimumAverageDifference(int[] nums)
        {
            int n = nums.Length;
            long total = 0;
            foreach(int num in nums)
            {
                total += num;
            }

            int current = 0;
            int min_avg = int.MaxValue;
            int ans = -1;

            for(int i = 0;i < n; i++)
            {
                current += nums[i];
                long left_avg = current / (i + 1);
                long right_avg = (i != n - 1) ? (total - current) / (n - i - 1) : 0;

                int diff = (int)Math.Abs(left_avg - right_avg);
                if(diff < min_avg)
                {
                    min_avg = diff;
                    ans = i;
                }
            }

            return ans;
        }
    }
}
