using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Overriding
{
    internal class TypeA
    {
        #region attributes 
        public int A { get; set; }

        #endregion


        #region construcor 

        public TypeA ( int a )
        {
            A = a; 
        }

        #endregion




        #region methods


        public  void myfunc01()
        {
            Console.WriteLine("this is my func01 and iam base ");
        }

        public virtual  void myfunc02 ()
        {
            Console.WriteLine($"this my func02 from base TypeA : A = {A} ");
        }



        #endregion 







    }
}
