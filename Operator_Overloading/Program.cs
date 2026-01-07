// See https://aka.ms/new-console-template for more information
using Operator_Overloading;

Console.WriteLine("Age gore siralama bir Person tipindeki obyektlerin ");
//bir obyect olacag meselen person tipinden, ve onu list icine alaciyiq ve muqayise edeceyik meselen hnsi hansindan yasca boyukdur, 
//bunuda Array.Sort metoduyla ederik?! Baslayaq.
Person p1 = new Person("Meryem", "Asgarova", 27);
Person p2 = new Person("Asiya", "Asgarova", 1);
Person p3 = new Person("Nicat", "Asgarov", 31);
Person[]people = { p1, p2, p3 };
Array.Sort(people);
foreach (var item in people)
{
    Console.WriteLine($"{item.name}-{item.surname}-{item.age}");
}
