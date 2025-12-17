namespace _1217_1485
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] data = { 89, 34, 78, 45 }; // 初始化數據
            int j = 0;

            if (data[0] > data[1]) // 如果前一個比後一個大
            {
                int temp = data[0]; // 先把第一個值存入暫存區
                data[0] = data[1];  // 把第二個值賦給第一個
                data[1] = temp;     // 把暫存的值賦給第二個

            }
            static void BubbleSort(int[] data)
            {
                for (int j = 0; j < data.Length - 1; j++)
                {
                    if (data[j] > data[j + 1])
                    {
                        int temp = data[j];
                        data[j] = data[j + 1];
                        data[j + 1] = temp;
                    }
                }
            }
            static void BubbleSort(int[] data)
            {
                for (int j = 0; j < data.Length - 1; j++)
                {
                    if (data[j] > data[j + 1])
                    {
                        int temp = data[j];
                        data[j] = data[j + 1];
                        data[j + 1] = temp;
                    }


                    int temp = data[j];
                    data[j] = data[j + 1];
                    data[j + 1] = temp;
                }
            }

        }
    }
}
