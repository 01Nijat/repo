// See https://aka.ms/new-console-template for more information

using GenericType;
using System.Data;
//Generic type istediyin tipe uygun dizaynlaya bilirsen bahali emeliyatlara ehtiac olmur ve kod ekrarinin qarsisini alir
//her tipe uygun ayri ayri kod parcacigi yazmag mecburiyetinde qalirsan, ve beznde cast isleri gormursen onlarda bahali emeliyatdi!
MyList<string> strlist=new MyList<string>();
strlist.Add("Asiya");
strlist.Add("Meryem");
strlist.Add("Nicat");
MyList<int> intlist=new MyList<int>();
intlist.Add(1);
intlist.Add(27);
intlist.Add(31);
MyList<Person> people=new MyList<Person>();
people.Add(new Person("Asiya", "Asgarova", 1));
people.Add(new Person("Meryem", "Asgarova", 27));
people.Add(new Person("Nicat", "Asgarov", 31));

//| Constraint | Anlamı |
//| ------------------ | -------------------------------------- |
//| `where T : struct` | T value type olmak zorunda             |
//| `where T : class`  | T reference type olmak zorunda         |
//| `where T : new()`  | Parametresiz constructor olmak zorunda |

Dictionary<string, string> phones = new Dictionary<string, string>();
phones.Add("Nicat", "+994506210597");
phones.Add("Elvin", "+994513739090");
Console.WriteLine(phones["Elvin"]);