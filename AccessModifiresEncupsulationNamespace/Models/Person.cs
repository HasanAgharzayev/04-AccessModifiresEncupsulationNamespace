using System;
using System.Collections.Generic;
using System.Text;

namespace AccessModifiresEncupsulationNamespace.Models
{
    public class Person
    {
        public string name;

        //public Person(string name)
        //{
        //    this.name = name;
        //}

        public void GetInfo()
        {
            Console.WriteLine($"this.name");
        }

    }
}
