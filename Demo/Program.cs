using Demo.Operator_overloading;
using Demo.Overriding;

namespace Demo
{
    internal class Program
    {

        //static int  SumNumbers (int x , int y )
        //{
        //    return x + y; 
        //}

        //static int SumNumbers(int x, int y , int z )
        //{
        //    return x + y + z;
        //}


        //static double SumNumbers(double a , double b )
        //{
        //    return a + b; 
        //}

        //static double SumNumbers(double a, int b)
        //{
        //    return a + b;
        //}

        //static double SumNumbers(int a, double b)
        //{
        //    return a + b;
        //}



       // static double SumNumbers(double b, int a) // in valid 
       // {
         //   return a + b;
      //  }

        static void Main(string[] args)
        {
            #region method overloading 


            //double A = 10.2 , B = 20.3 , C = 30 ; 
            //  int result = Sumtwonumbers (A , B )  ; 
            //int result = Sumthreenumbers (A , B , C  )  ; 
            //double  result = Sumtwonumbers (A , B )  ; 
            // int result = Sumnumbers (A , B )  ;  
            // Console.WriteLine(result);


            #endregion



            #region operator overloading - casting

            //// 5 + 3i

            //Complex c1 = new Complex();
            //c1.real = 10;
            //c1.img = 5;
            //Console.WriteLine($"c1= {c1}");



            //Complex c2 = new Complex();
            //c2.real = 6;
            //c2.img = 2;
            //Console.WriteLine($"c2= {c2}");


            //Console.WriteLine("================");




            //Complex c3 = new Complex();


            //Console.WriteLine($"c3 = {c3} ");// c2 because c1 now = 0 

            //c3 = c1 + c2;
            //Console.WriteLine($"c3 = {c3} "); // c1 + c2 


            //c3++;


            //Console.WriteLine($"c3 = {c3} ");





            //if (c1 > c2)
            //    Console.WriteLine("c1 > c2 ");
            //else
            //    Console.WriteLine("c1 < c2 ");





            //int x = c1;

            //int x = (int)c1;


            //string x = c1;

            //Console.WriteLine(x);


            //User user = new User()
            //{
            //    id = 10,
            //    Fullname = "mosatfa hany " , 
            //    Email = "mostafahany@gmail.com" ,
            //    Password = "P@ssw0rd" , 
            //   secuiertystamp = Guid.NewGuid () 

            //};

            //Userviewmodel u = (Userviewmodel)user;


            //Console.WriteLine(u.id );
            //Console.WriteLine(u.Email );
            //Console.WriteLine(u.firstname );
            //Console.WriteLine(u.lastname ); 




            #endregion




            //TypeA typeA = new TypeA(1);
            //typeA.A = 10;
            //typeA.myfunc01();
            //typeA.myfunc02();


            //TypeB typeB = new TypeB(1, 2);
            //typeB.A = 10;
            //typeB.B = 20;
            //typeB.myfunc01();
            //typeB.myfunc02(); 










        }
    }
}
