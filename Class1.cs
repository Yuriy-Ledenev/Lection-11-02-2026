using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    internal class Class1
    {

        public static int result(){
            return 0;
        }
        public static int result(int a) { 
            return a;
        }
        public static int result(int a,int b)
        {
            return a+b;
        }
        public static int result(int a, int b, int c)
        {
            return a+b+c;
        }
        public static string result(int a, int b, int c, int d)
        {
            return (a+b+c+d).ToString();
        }
    }
}
