using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace AccessModifiresEncupsulationNamespace.Models
{
    public class Student : Person 
    {
        public bool IsStudents;
        public Student(string name)
        {
            this.name = name;
        }
        
            
        
    }
}
