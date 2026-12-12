namespace oop3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1
            /* a) What is the difference between Method Overloading and Method Overriding?
               Answer: Overloading = several methods with the same name but different parameters
               in the same class (resolved at compile time). Overriding = a child class gives a new
               body to a virtual method of its parent with the same signature (resolved at runtime).

               b) What is the difference between Static Binding and Dynamic Binding?
               Answer: Static binding: the method to call is decided at compile time (overloading,
               non-virtual methods). Dynamic binding: it is decided at runtime from the real object
               type (virtual/override methods), so Shipment s = new ExpressShipment(...) runs the
               ExpressShipment version. */
            #endregion

            #region Q2
            /* a) What is the purpose of the sealed keyword when applied to a class?
               Answer: It prevents any other class from inheriting from it.

               b) What is the difference between a sealed class and a sealed method?
               Answer: A sealed class cannot be inherited at all. A sealed method (it must be an
               override) can not be overridden again, but its class can still be inherited.

               c) Can a sealed method be overridden? Why?
               Answer: No. sealed stops the override chain on purpose, to keep that behavior
               fixed in all the classes below. */
            #endregion


        }
    }
}
