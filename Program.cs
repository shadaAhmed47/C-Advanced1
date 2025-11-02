using System.Collections;

namespace C_Advanced
{
    internal class Program
    {
        public static void Reverse(int size, ArrayList arr)
        {
            for (int i = size - 1; i >= 0; i--)
            {
                Console.Write($"{arr[i]} ");
            }
        }
        static void Main(string[] args)
        {
            // Range <int> R=new Range<int>(2,10);
            // R.CreateRange([5,10,15,20,30,40,50,60]);
            // R.AddElement(25);
            // R.AddElement(30);
            // R.PrintRange();
            //Console.WriteLine( R.IsInRange(100));

            //int.TryParse(Console.ReadLine(), out int size);
            //ArrayList array=new ArrayList();
            //for(int i=0;i<size;i++)
            //{
            //    int.TryParse(Console.ReadLine(), out int num);
            //    array.Add(num);
            //}
            //Reverse(size, array);

            //List<int> even = new();
            //int.TryParse(Console.ReadLine(), out int size);
            //for(int i=0;i<size;i++)
            //{
            //    int.TryParse(Console.ReadLine(), out int num);
            //    if(num%2==0)
            //    {
            //        even.Add(num);
            //    }
            //}
            //foreach(var ele in even)
            //{
            //    Console.Write($"{ele} ");
            //}

            // done in EX.1


        }
    }
}
