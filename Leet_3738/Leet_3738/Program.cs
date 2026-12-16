namespace Leet_3738
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Nums : ");string s = Console.ReadLine();
            int[] nums = s.Trim('[', ']').Split(",").Select(int.Parse).ToArray();
            Console.Write("Output : " + LongestSubarray(nums));
        }

        public static int LongestSubarray(int[] nums)
        {
            int n = nums.Length;
            int ans = 0; int pre = 0;

            int l = 0;

            while (l < n)
            {
                int r = l;
                while (r + 1 < n && nums[r] <= nums[r + 1])
                {
                    ++r;
                }
                int len = r - l + 1;
                ans = Math.Max(ans, Math.Min(n, len + 1));

                if (l > 0 && (pre == 1 || len == 1 || nums[l - 2] <= nums[l] || nums[l - 1] <= nums[l + 1]))
                {
                    ans = Math.Max(ans, pre + len);
                }

                pre = len;
                l = r + 1;
            }
            return ans;
        }
    }
}
