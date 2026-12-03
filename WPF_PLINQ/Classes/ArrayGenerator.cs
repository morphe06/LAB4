using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_PLINQ.Classes
{
    internal static class ArrayGenerator
    {
        
        public static int[] Generate(int count, int from, int to, Random rnd)
        {
            return Enumerable.Range(0, count).Select(_ => rnd.Next(from, to + 1)).ToArray(); 
        }
    }
}
