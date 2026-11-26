namespace Arrays
{
    class Program
    {
        static void Main(string[] args)
        {
            // array = a variable that can store multiple values. fixed size

            // foreach loop is a simpler way to iterate over an array or collection , but its less flexible than a for loop.
            // it can only be used to iterate forward through a collection, and you cannot change the value of elements in the collection.

            string[] cars = { "Camaro", "Mustang", "Challenger" };
            cars[0] = "Corvette"; // changing the value of the first element in the array

         
            foreach ( string car in cars )
                Console.WriteLine(car);
            Console.ReadKey();

        }
    }
}
