using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Operator_overloading
{
    internal class Complex
    {

        public int real { get; set; } 
        public int img { get; set; }


        public override string ToString()
        {
            return $" {real} +  {img}i "; 
        }






        //public static Complex operator + (Complex left , Complex right )
        //{
        //    return new Complex
        //    {
        //        real =(left?.real??0)+ (right?.real ??0 ) , 
        //        img =(left?.img??0)+(right?.img??0), 
        //    }; 

        //}

        //public static Complex operator -(Complex left, Complex right)
        //{
        //    return new Complex
        //    {
        //        real = (left?.real ?? 0) - (right?.real ?? 0),
        //        img = (left?.img ?? 0) - (right?.img ?? 0),
        //    };

        //}






        //public static Complex operator ++ ( Complex c )
        //{
        //    return new Complex
        //    {
        //        real =(c?.real??0)+  1 
        //        , img = c.img 


        //    }; 
        //}

        //public static Complex operator --(Complex c)
        //{
        //    return new Complex
        //    {
        //        real = (c?.real ?? 0) - 1
        //        ,
        //        img = c.img


        //    };
        //}



        //public static bool operator >(Complex left, Complex right)
        //{
        //    // left.real > right.real > true 
        //    // left.real < right.real > false
        //    // left.real ==right.real > true 
        //    //  // left.real > right.real > true 
        //    // // left.img<right.img false 


        //    if (left.real == right.real)
        //        return left.img > right.img;
        //    else
        //        return left.real < right.real;



        //}

        //public static bool perator<(Complex left, Complex right)
        //{
        //    left.real > right.real > true
        //     left.real < right.real > false
        //     left.real == right.real > true
        //      // left.real > right.real > true 
        //      // left.img<right.img false 


        //    if (left.real == right.real)
        //        return left.img < right.img;
        //    else
        //        return left.real < right.real;



        //}


        //public static explicit operator int(Complex c)
        //{
        //    return c?.real ?? 0;
        //}


        //public static implicit operator string(Complex c)
        //{
        //    return $"{c.real} + {c.img} i ";
        //}







    }
}
