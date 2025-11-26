namespace ConsoleApp3
{
    internal class Program
    {
        class Counter
        {
            public int min;
            public int max;
            public int current;

            public Counter(int min, int max)
            {
                this.min = min;
                this.max = max;
                this.current = min;
            }
            public void increment()
            {
                if (current > max)
                {
                    current++;
                }
                else
                {
                    current = min;
                }
            }
            public int getCurrent()
            {
                return current;
            }
        }
        class Point
        {
            public int x;
            public int y;
            public Point(int x, int y)
            {
                this.x = x;
                this.y = y;
            }
            public Point()
            {
                x = 0;
                y = 0;
            }
           public void show()
            {
                Console.WriteLine($"({x}, {y})");
            }
        }
        static void Main(string[] args)
        {
           

        }

    }

}
