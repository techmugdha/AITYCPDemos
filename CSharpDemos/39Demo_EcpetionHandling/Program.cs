namespace _39Demo_EcpetionHandling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int x = 10;
                int y = 0;
                if (y == 0)
                {
                    throw new MyCustomException("Don't use y value as Zero");
                }
                int result = x / y;
                Console.WriteLine(result);
            }            
            catch (MyCustomException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Continued ..");
            }

            //FileNotFoundException
            //IndexOutOfRangeException
           
        }
    }
    public class MyCustomException : Exception
    {
        public MyCustomException(string message):base(message)
        {
            
        }
    }
}
