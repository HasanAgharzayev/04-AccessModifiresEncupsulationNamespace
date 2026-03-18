using AccessModifiresEncupsulationNamespace.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    internal class NDrived
    {
        public NDrived()
        {
            Person person =new Person();
            Console.WriteLine(person.name);
        }
    }
}
