using System.Security.Cryptography.X509Certificates;

namespace Leet_1992
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Land : ");string s = Console.ReadLine();
            int[][] lands = s.Trim('[',']').Split("],[")
                .Select(x => x.Trim('[',']').Split(",").Select(int.Parse)
                .ToArray()).ToArray();
            int[][] res = FindFarmland(lands);
            string output = "[[" + string.Join("],[", 
                res.Select(y => string.Join(",", y))) + "]]";
            Console.Write("Output : " + output);
        }

        public static int[][] FindFarmland(int[][] land)
        {
            int M = land.Length;
            int N = land[0].Length;

            List<int[]> res = new List<int[]>();

            for (int r = 0; r < M; r++)
            {
                for (int c = 0; c < N; c++)
                {
                    if (land[r][c] == 1)
                    {
                        int bottom = r, right = c;

                        while (bottom < M && land[bottom][c] == 1)
                            bottom++;

                        while (right < N && land[r][right] == 1)
                            right++;

                        for (int i = r; i < bottom; i++)
                        {
                            for (int j = c; j < right; j++)
                            {
                                land[i][j] = 0;
                            }
                        }

                        res.Add(new int[] {
                        r, c, bottom - 1, right - 1
                    });
                    }
                }
            }

            return res.ToArray();
        }
    }
}
