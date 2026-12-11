using System.Reflection;
using System.Reflection.Metadata;

namespace _29Demo_Reflection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"D:\2026\DotNet\AITYCPDemos\CSharpDemos\28Demo_MyLib\bin\Debug\net9.0\28Demo_MyLib.dll";

            Assembly asm = Assembly.LoadFrom(path);

            Type[] allTypes = asm.GetTypes();

            for (int i = 0; i < allTypes.Length; i++)
            {
                Type type = allTypes[i];

     object dynamicallyCreatedObject = asm.CreateInstance(type.FullName);

                //Console.WriteLine(type.Namespace);
                //Console.WriteLine(type.Name);
                MethodInfo[] allMethods = type.GetMethods();
                for (int j = 0; j < allMethods.Length; j++)
                {
                    // int Add(int x, int y)
                    string methodsignature = "";
                    
                    MethodInfo method = allMethods[j];
                    // int Add( // int sub(
                    methodsignature = methodsignature + method.ReturnType.ToString() + " " + method.Name + "( ";

                    ParameterInfo[] allParameters =  method.GetParameters();
                    // int Add(int x,int y,// int sub(int x,int y,
                    for (int k = 0; k < allParameters.Length; k++)
                    {

                        ParameterInfo para = allParameters[k];
                        //if (para.ParameterType.ToString() == "System.Int32")
                        //{
                        //    methodsignature = methodsignature + "int" + " " + para.Name + ",";
                        //}
                        methodsignature = methodsignature + para.ParameterType.ToString() + " " + para.Name + ",";
                    }
                    
        object[] inputValues = new object[allParameters.Length];

        for (int v = 0; v < inputValues.Length; v++)
        { 
            ParameterInfo currentParameter = allParameters[v];

            Console.WriteLine($"Enter value for {currentParameter.Name} of type = {currentParameter.ParameterType.ToString()}");

         inputValues[v] = Convert.ChangeType(Console.ReadLine(), currentParameter.ParameterType);
        }


                    // int Add(int x,int y)// int sub(int x,int y)
                    methodsignature = methodsignature.TrimEnd(',');
                    methodsignature = methodsignature + " )";
                    Console.WriteLine(methodsignature);

                    object? result = type.InvokeMember(
                                           method.Name,
                                           BindingFlags.Public |
                                           BindingFlags.Instance|
                                           BindingFlags.InvokeMethod,
                                           null,
                                           dynamicallyCreatedObject,
                                           inputValues
                                           //new object[] {30,20 }
                                                    );

                    Console.WriteLine($"Result = {result}");
                }
            }
        }
    }
}
