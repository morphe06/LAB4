using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_PLINQ.Classes
{
    internal static class Digits
    {
        public static int Last(int x)
        {
            return Math.Abs(x % 10); 
        }

        public static int First(int x)
        {
            int v = Math.Abs(x);
            while (v >= 10)
                v /= 10; 
            return v;
        }

        public static bool Has666(int x)
        {
            int v = Math.Abs(x);
            while (v >= 666) 
            {
                if (v % 1000 == 666) 
                    return true;
                v /= 10; 
            }
            return false;
        }
    }
}
