using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DependencyInjection.Interfaces;

namespace DependencyInjection.Services
{
    public class Classroom
    {
        private readonly IOgretmen _teacher;

        public Classroom(IOgretmen teacher)
        {
            _teacher = teacher;
        }

        public string GetTeacherInfo() => _teacher.GetInfo();
    }
}

