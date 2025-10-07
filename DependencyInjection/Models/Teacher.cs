using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DependencyInjection.Interfaces;

namespace DependencyInjection.Models
{
    public class Teacher : IOgretmen
    {
        public string FirstName { get; }
        public string LastName { get; }

        public Teacher(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public string GetInfo() => $"{FirstName} {LastName}";
    }
}
