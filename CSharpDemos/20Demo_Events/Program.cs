namespace _20Demo_Events
{
    public delegate void ResultHandler(int marks);
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Student student = new Student();
            Console.WriteLine("Do you want result over email? :");
            bool email = Convert.ToBoolean(Console.ReadLine());
            if (email)
            {
                // Event and Delegate coupling
                student._Pass += new ResultHandler(student.EmailResult);
                student._Fail += new ResultHandler(student.SMSResult);
            }
            else
            {
                // Event and Delegate coupling
                student._Pass += new ResultHandler(student.Pass_Student);
                student._Fail += new ResultHandler(student.Fail_Student);
            }

            Console.WriteLine("Please enter your marks : ");
            student.Marks = Convert.ToInt32(Console.ReadLine());

            //int mrk = Convert.ToInt32(Console.ReadLine());

            //student.GetResult(mrk);
        }

    }
    public class Student
    { 
        // Event declaration
        public event ResultHandler _Pass;
        public event ResultHandler _Fail;

        private int _Marks;
        public int Marks
        {
            set 
            {
                _Marks = value;
                if (_Marks> 40)
                {
                    _Pass(_Marks);
                }
                else
                {
                    _Fail(_Marks);
                }
            }
        }

        // Events can only be raised within the class only where you have declared it
        public void GetResult(int mrk)
        {
            if (mrk > 40)
            {
                _Pass(mrk);
            }
            else
            {
               _Fail(mrk);
            }
        }

        public void EmailResult(int marks)
        {
            Console.WriteLine($"Email sent for marks : {marks}");
        }
        public void SMSResult(int marks)
        {
            Console.WriteLine($"SMS sent for marks : {marks}");
        }
        public void Pass_Student(int marks)
        {
            Console.WriteLine($"Congratulation, you have passed with {marks} marks !!!");
        }
        public void Fail_Student(int marks)
        {
            Console.WriteLine($"Congratulation, you have failed with {marks} marks !!!");
        }
    }
}
