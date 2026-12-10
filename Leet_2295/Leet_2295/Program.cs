namespace Leet_2295
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter nums : ");string arr = Console.ReadLine();
            int[] nums = arr.Trim('[',']').Split(",").Select(int.Parse).ToArray();
            Console.Write("Enter operations : ");string arr1 = Console.ReadLine();
            int[][] operations = arr1.Trim('[',']').Split("],[")
                .Select(x => x.Trim('[',']').Split(",").Select(int.Parse).ToArray())
                .ToArray();
            int[] res = ArrayChange(nums, operations);
            Console.WriteLine("Output : [" + string.Join(",", res) + "]");
        }

        public static int[] ArrayChange(int[] nums, int[][] operations)
        {
            /*int n = nums.Length;
            int m = operations.Length;

            for(int i = 0;i < m;i++)
            {
                int old_val = operations[i][0];
                int new_val = operations[i][1];

                for(int j = 0;j < n;j++)
                {
                    if (nums[j] == old_val)
                    {
                        nums[j] = new_val;
                        break;
                    }
                }
            }

            return nums;*/

            int n = nums.Length;
            int m = operations.Length;

            var map = new Dictionary<int, int>();

            for(int i = 0; i < n;i++)
            {
                map[nums[i]] = i;
            }

            for(int j = 0;j < m;j++)
            {
                int old_val = operations[j][0];
                int new_val = operations[j][1];

                int i = map[old_val];
                nums[i] = new_val;

                map.Remove(old_val);
                map[new_val] = i;
            }

            return nums;
        }
    }
}
