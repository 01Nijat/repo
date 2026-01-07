// See https://aka.ms/new-console-template for more information
using Class_Constructor_Inheritance;


Student Telebe = new Student("Nicat", "Asgarov", 31 , "FreshCatering");
Student Telebe2 = new Student("Meryem", "Asgarova", 26, "Empty");
Student Telebe3 = new Student("surname");
Teacher teacher = new Teacher("Bu muellimdir");
Console.WriteLine(teacher.Name);
Console.WriteLine(Telebe2.About());
Console.WriteLine(Telebe3.Surname);
Console.WriteLine(Telebe.Fullname());
Console.WriteLine("Umumi Haqqinda");
Console.WriteLine("_______________");
Console.WriteLine(Telebe.About());
