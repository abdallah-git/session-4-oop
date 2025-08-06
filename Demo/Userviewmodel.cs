using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal class Userviewmodel
    {

         public int id { get; set; } 

        public string? firstname { get; set; }


        public string? lastname { get; set; } 


        public string ? Email { get; set; }




        public static explicit operator Userviewmodel(User user)
        {
            string[] ? names = user?.Fullname?.Split(" ");


            return new Userviewmodel()
            {
                id = user.id,
                Email = user.Email,
                firstname = names[0] , 
                lastname = names[1].Length > 1 ? names[1]  : null 
            
                
            }; 
       

              

        





}

    }


 



}
