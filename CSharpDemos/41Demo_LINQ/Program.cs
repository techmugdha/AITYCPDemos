namespace _41Demo_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 1,2,3,4,5,6,7,8,9,10};

            var EvenResult = arr.MySelect().MyWhere(x => x % 2 == 0);

            var OddResult = arr.MySelect().MyWhere(x => x % 2 != 0);
            foreach (var n in EvenResult)
            {
                Console.WriteLine(n);
            }
            foreach (var n in OddResult)
            {
                Console.WriteLine(n);
            }

            //List<int> lstNumbers = arr.MySelect();

            //Func<int, bool> even = n => n % 2 == 0;
            //Func<int, bool> odd = n => n % 2 != 0;

            //var evenNums = lstNumbers.MyWhere(even);
            //foreach (var n in evenNums)
            //{
            //    Console.WriteLine(n);
            //}
            //var oddNums = lstNumbers.MyWhere(odd);
            //foreach (var n in oddNums)
            //{
            //    Console.WriteLine(n);
            //}

            //var evenNums2 = lstNumbers.MyWhere(n => n % 2 == 0);
            //foreach (var n in evenNums2)
            //{
            //    Console.WriteLine(n);
            //}
            //var oddNums2 = lstNumbers.MyWhere((n => n % 2 != 0));
            //foreach (var n in oddNums2)
            //{
            //    Console.WriteLine(n);
            //}

        }
    }
    public static class MyClass
    {
        public static List<T> MySelect<T>(this IEnumerable<T> source)
        {
            var list = new List<T>();
            foreach (var item in source)
            {
                list.Add(item);
            }
            return list;
        }

        public static IEnumerable<int> MyWhere(this IEnumerable<int> source,Func<int,bool> predicate)
        { 
            List<int> result = new List<int>();
            foreach (var no in source)
            {
                //if (no % 2 == 0)//condition
                if(predicate(no))
                {
                    result.Add(no);
                }
            }
            return result;
        }
    }
}
