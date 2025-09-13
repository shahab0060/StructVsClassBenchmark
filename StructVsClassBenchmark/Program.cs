using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

namespace StructVsClassBenchmark
{
    [MemoryDiagnoser]
    public class PerformanceBenchmark
    {
        public class MyClass
        {
            public int X { get; set; }
            public int Y { get; set; }
        }

        public struct MyStruct
        {
            public int X { get; set; }
            public int Y { get; set; }
        }

        private readonly List<MyClass> classList = new List<MyClass>();
        private readonly List<MyStruct> structList = new List<MyStruct>();


        private const int N = 100_000;


        [GlobalSetup]
        public void Setup()
        {
            for (int i = 0; i < N; i++)
            {
                classList.Add(new MyClass { X = i, Y = i });
            }
            for (int i = 0; i < N; i++)
            {
                structList.Add(new MyStruct { X = i, Y = i });
            }
        }

        [Benchmark]
        public void CreateClassObjects()
        {
            var tempList = new List<MyClass>();
            for (int i = 0; i < N; i++)
            {
                tempList.Add(new MyClass { X = i, Y = i });
            }
        }

        [Benchmark]
        public void CreateStructObjects()
        {
            var tempList = new List<MyStruct>();
            for (int i = 0; i < N; i++)
            {
                tempList.Add(new MyStruct { X = i, Y = i });
            }
        }

        [Benchmark]
        public int SumClassProperties()
        {
            int sum = 0;

            foreach (var item in classList)
            {
                sum += item.X + item.Y;
            }
            return sum;
        }

        [Benchmark]
        public int SumStructProperties()
        {
            int sum = 0;
            foreach (var item in structList)
            {
                sum += item.X + item.Y;
            }
            return sum;
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            var summary = BenchmarkRunner.Run<PerformanceBenchmark>();
            //How to use:
            //1:Open a new powershell windows
            //2:Navigate to the project destination by typing : cd StructVsClassBenchmark
            //3:Run the project in release mode by typing : dotnet run -c Release
        }
    }
}
