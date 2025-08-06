using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Overriding
{
    internal class TypeB : TypeA 
    {

        public int B { get; set; }



        public TypeB(int a , int b ) : base (a)
        {
            this.B = b; 
        }



        public new  void myfunc01()
        {
            Console.WriteLine("this is my func01 and iam der ");
        }

        public override void myfunc02()
        {
            Console.WriteLine($"this my func02 from der Typeb : b = {B} , typea : a = {A} "); 
        }


    }
}
