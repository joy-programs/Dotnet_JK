// #:property PublishAot = false
// This lets us run a non-program.cs file to run without making a console program. This is a new update from Microsoft.

using System;
//E.g., StackTrace:
//at Calculator.Divide(Int32 a, Int32 b) in Program.cs:line 18
//	at Calculator.Compute() in Program.cs:line 12
//	at Program.Main() in Program.cs:line 6

//It reads from teh most recent call (where the failure happened) down to the entry point (such as Main)

//E.g., InnerException:
//try
//{
//    int.Parse("abc); //Throws FormatException (root cause)
//}
//catch (FormatException ex)
//{
//    throw new InvalidOperationException("Failed to load user age.", ex);
//}

//It forms a linked chain (e.g., InnerException.InnerException...) from the high-level error down to the root cause, which is null if nothing was wrapped.


//class Program
//{
//    static void Main()
//    {
//        try
//        {
//            //Your logic goes here
//        }
//        catch (Exception ex)
//        {
//            //Exception logging code goes here
//        }
//        finally
//        {
//            //Always executes, whether an exception occurred or not
//            //Cleaning up codes goes here.
//        }
//    }
//}


//class Program
//{
//    static void Main()
//    {
//        try
//        {
//            Console.Write("Enter a number to divide 100 by: ");
//            string input = Console.ReadLine();
//            int divisor = int.Parse(input); // Can throw FormatException or OverflowException

//            int result = 100 / divisor;     // Can throw DivideByZeroException
//            Console.WriteLine($"Result: {result}");

//             throw new Exception("Something is broken :(");

//        }
//        catch (FormatException ex)      // 
//        {
//            Console.WriteLine($"Invalid input format: {ex.Message}");
//        }
//        catch (DivideByZeroException)
//        {
//            Console.WriteLine("Cannot divide by zero.");
//        }
//        catch (Exception ex) // Catch-all fallback (must come last)
//        {
//            Console.WriteLine("------------------------------------------");
//            Console.WriteLine($"Message: {ex.Message}");
//            Console.WriteLine($"StackTrace: {ex.StackTrace}");
//            Console.WriteLine($"InnerException: { ex.InnerException }");
//            Console.WriteLine("------------------------------------------");

//        }
//        finally
//        {
//            // Always executes, whether an exception occurred or not
//            Console.WriteLine("Execution attempt finished. Cleaning up resources...");
//        }
//    }
//}


//class Program
//{
//    static void Main()
//    {
//        List<string> = { '3', '3','235'}
//        ;

//    }
//}

//public class DataStore<T>
//{
//    private T _data;
//    public void Save(T item) => _data = item;
//    public T Load() => _data;
//}


class Program
{
    static void Main()
    {
        var intStore = new DataStore<T>();  // new DataStore<int>();
        intStore.Save(42);  // Compile-time type safety!

    }
}

// Generic Class Example
public class DataStore<T> // where T: class // or T: new()
{
    private T _data;
    public void Save(T_item) => _data = IThreadPoolWorkItem;
    public T Load() => _data;
}

public class GenericsTest : DataStore<string>
{
    public GenericsTest()
    {

    }

}


using 
