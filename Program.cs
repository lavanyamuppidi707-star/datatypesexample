using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace datatypesexample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //datatypes:int,float,double,string,char
            //datatypes indicates what type of a store in the variable
            //syntax:data type variablename;
            //before variable name datatype should be required
            int a;
            float b;
            string c;
            char d;
            bool e;
            //=this is called assignment operator
            a=1000;
            b = 1.2f;
            c = "hai";
            //c=1;
            //if you assign wrong value to string it will throw compile time error
            Console.WriteLine(a);
            Console.WriteLine("all variable are printed");
        }
    }
}
