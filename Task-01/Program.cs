using System;
using System.ComponentModel;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Security.Claims;

namespace Task_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
          
            #region-001
            //What is the purpose of #region and #endregion directives in C#? 
            //How do they help in code organization?

            //So, #region and #endregion are used to keep code clean, readable, and well-organized.

            Console.WriteLine("\n" + new string('-', 70) + "\n");
            #endregion

            #region-002
            //What is the difference between explicit and implicit variable 
            //declaration in C#? Provide examples of both.

            //Explicit: Type is written manually
            //Implicit: Type is inferred using var.
            // EXPLICIT DECLARATION:-
            //int number = 10;
            //string name = "Aya";
            //double price = 19.5;
            // IMPLICIT DECLARATION :-
            //var number = 10;      // int
            //var name = "Aya";     // string
            //var price = 19.5;     // double




            #endregion

            #region-003
            //Write the syntax for declaring a constant in C#. Why would you use 
            //    a constant instead of a regular variable?

            //A constant is used when a value should remain fixed throughout the program, improving safety, readability, and code organization.

            // Constant examples
            //const double PI = 3.14;
            //const int MaxStudents = 30;
            //const string CollegeName = "Engineering";
            #endregion
            #region-004
            //Explain the difference between class-level scope and method-level
            //    scope with examples.
            //Class-Level:-
            //In Class , Out Method
            //Accessible by all methods in the class



            //method-level:-
            //In Method 
            //Accessible only within that method

            #endregion

            #region-005
            //What is block-level scope? Give an example showing a variable that 
            //    is only accessible within a specific block.

            //Accessible only inside the block
            //Not accessible outside it
            //    class Program
            //{
            //    static void Main()
            //    {
            //        if (true)
            //        {
            //            int x = 10;   // Block-level variable
            //            Console.WriteLine(x);
            //        }

            //        Console.WriteLine(x); // ❌ Error
            //    }
            //}
            #endregion

            #region-006
            //What is variable lifetime? Explain the lifetime of local variables 
            //    vs static variables.

            //lifetime exists in memory.

            //local variables :-
            // Created when the method is called.
            // Destroyed when the method finishes.
            // Cannot be accessed outside the method.

            //static variables:-
            // Created once when the program starts.
            // Exist for the entire program execution.
            // Keep their value between method calls.


            #endregion

            #region-007
            //What is the Garbage Collector in C#? How does it affect the 
            //    lifetime of objects?
            //The Garbage Collector automatically manages memory and removes unused objects, determining how long objects stay in memory.
            #endregion

            #region-008
            //What is variable shadowing in C#? Does C# allow shadowing in 
            //    nested blocks within the same method?

            //Shadowing hides a wider-scope variable.

            //Inside the same method: C# does not allow shadowing.

            //Class - level vs method-level: Shadowing is allowed.
            #endregion

            #region-009
            //List five rules that must be followed when naming variables in C#.
            //1-Case-sensitive
            //2-A Void Key Words(or use@)
            //3-underScore
            //4-Must start with a letter or underscore _
            #endregion

            #region-010
            //What naming conventions are recommended for: (a) local variables, 
            //    (b) class names, (c) constants?

            //Local Variable:- Camel Case (first letter lowercase)
            //class names:- PascalCase (each word starts with uppercase)
            //constants:- PascalCase OR Camel Case


            #endregion

            #region-011
            //Compare and contrast syntax errors, runtime errors, and logical 
            //    errors. Provide an example of each.
            /*
             * Syntax Error: Mistake in code structure; prevents compilation.

            Runtime Error: Occurs during execution due to unexpected conditions.

               Logical Error: Code runs but produces incorrect results.
             */
            #endregion

            #region-012
            /*Exception handling prevents the program from crashing when unexpected errors occur.

                Without it, the program terminates abruptly on exceptions. */
            #endregion

            #region-013
            /*try: code that may throw exception

                catch: handles exception

                finally: executes regardless of exception */
            #endregion

            #region-014
            //Same table, describing typical scenarios where each exception occurs.
            #endregion

            #region-015
            //Catch order matters: most specific first, general last.
            #endregion

            #region-019
            /*object is the base type of all types.

              Provides common methods: ToString(), Equals(), GetHashCode(), GetType().*/
            #endregion


        }





    }
}
