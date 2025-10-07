using DependencyInjection.Models;
using DependencyInjection.Services;

var teacher = new Teacher("Selin", "Özlük");
var classroom = new Classroom(teacher);

Console.WriteLine("Öğretmen Bilgisi:");
Console.WriteLine(classroom.GetTeacherInfo());
