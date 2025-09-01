using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfacesnew23
{
    //Example of interface
    interface IAnimal
    {
        void Speak();
        void Eat();
    }
    //Example of class implementing interface
    class Dog : IAnimal
    {
        public void Speak()
        {
            Console.WriteLine("Woof!");
        }
        public void Eat()
        {
            Console.WriteLine("Dog is eating.");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Dog dog = new Dog();
            dog.Speak();
            dog.Eat();
            /*
             * Interfaces:
             * 1. An interface is a contract that defines a set of methods and properties that a
             * class must implement.
             * 2. Interfaces are defined using the "interface" keyword.
             * 3. A class can implement multiple interfaces.
             * 4. Interfaces can contain methods, properties, events, and indexers.
             * 5. Interfaces cannot contain fields or constructors.
             * 6. Interfaces can be used to achieve polymorphism.
             * 7. Interfaces can be used to define a common set of methods for different classes.
             * 8. Interfaces can be used to define a common set of properties for different classes.
             * 9. Interfaces can be used to define a common set of events for different classes.
             * 10. Interfaces can be used to define a common set of indexers for different classes.

            Interface looks like a class but with the keyword "interface" instead of "class".
                11. Interfaces can be used to achieve multiple inheritance.
                12. Interfaces can be used to define a common set of methods for different classes.
                13. Interfaces can be used to define a common set of properties for different classes.
                14. Interfaces can be used to define a common set of events for different classes.
                15. Interfaces can be used to define a common set of indexers for different classes.

                16. Interfaces can be used to achieve polymorphism.
            AN interface is a collection of abstract members , by default all members of an interface are abstract
            and public.
            syntax:
            interface InterfaceName
            {
                // interface members
            }
            NOte: An interface cannot be instantiated.
            Interface name should start with capital I.
            Interface members should implemented in the derived class without
            using the override keyword.

             */
        }
    }
}
