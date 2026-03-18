using System;
using System.Collections.Generic;
using System.Text;

namespace AccessModifiresEncupsulationNamespace.Models
{
    internal class Car
    {
        public Car()
        {
            Person person = new Person();
            Console.WriteLine(person.name);
        }
    }
}
