using System;
using System.IO.Pipes;
using System.Security.Cryptography.X509Certificates;

class Person{
    public string Name;
    public int Age;

    public Person(string name, int age){
        Name = name;
        Age = age;
    }

    public void Display(){
        Console.WriteLine($"Hallo ich {Name} und ich bin {Age} Jahre Alt.");
    }
    public int calc(int a, int b){
        return a + b;
    }
}
class Program{
    static void Main(){
        Person person = new Person("Toto",24);
        person.Display();
        int Answer = person.calc(1,5);
        Console.WriteLine($"Das Ergebnis ist : {Answer}");
        
    }
}



