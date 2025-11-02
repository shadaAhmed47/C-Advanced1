using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace C_Advanced
{
    public class Range<T>
    {
        public int Min { get; set; }
        public int Max { get; set; }
        public int MyProperty { get; set; }
        List<T> BaseList = new List<T>();
       public Range(int min , int max)
       {
            Min = min;
            Max = max;
       }
        public void CreateRange(List<T> list)
        {
            if(list is not null && list.Count>=Min && list.Count<=Max)
            {
                BaseList.AddRange(list);
            }
            else
            {
                Console.WriteLine("Out of range");
            }
        }
        public void AddElement(T item)
        {
            if(BaseList.Count==Max)
            {
                Console.WriteLine("Reached The Max Range");
            }
            else
            {
                BaseList.Add(item);
            }
        }
        public bool IsInRange(T item)
        {
            bool flag;
            flag = BaseList.Contains(item);
            if (flag == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void GetLength()
        {
            Console.WriteLine($"{Max-Min}");
        }
        public void PrintRange()
        {
            foreach(var ele in BaseList)
            {
                Console.Write($"{ele} ");
            }
        }
    }
}
