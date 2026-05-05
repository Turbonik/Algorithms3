namespace Algorithms3
{
    public static class DataGenerator
    {
        private static Random rnd = new Random();

        public static int[] GenerateRandom(int n)
        {
            int[] arr = new int[n];
            for (int i = 0; i < n; i++)
                arr[i] = rnd.Next(1000, 10000); 
            return arr;
        }

        public static int[] GenerateAscending(int n)
        {
            int[] arr = new int[n];
            int value = 1000;
            for (int i = 0; i < n; i++)
                arr[i] = value++;
            return arr;
        }

        public static int[] GenerateDescending(int n)
        {
            int[] arr = new int[n];
            int value = 1000 + n - 1;
            for (int i = 0; i < n; i++)
                arr[i] = value--;
            return arr;
        }
    }
}
