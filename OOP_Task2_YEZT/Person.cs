using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Task2_YEZT
{
    public class Person
    {
        private int id; 

        public string name {  get; set; }


        public int ID
        {
            get
            {
                return id;
            }
            set
            {
                if(value>0)
                id = value;
            }
        }

    }
}
