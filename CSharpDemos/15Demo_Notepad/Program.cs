namespace _15Demo_Notepad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region language based dependency
            //Notepad notepad = new Notepad("sp");
            //notepad.Copy();
            //notepad.Paste();
            //notepad.DoSpellCheck(); // USP

            //Notepad notepad1 = new Notepad(null);
            //notepad1.DoSpellCheck();

            //Notepad notepad2 = new Notepad("gr");
            //notepad2.DoSpellCheck(); 
            #endregion

            #region ISpellChecker based dependency 

            //SpellCheckerFactory spellCheckerFactory = new SpellCheckerFactory();
            //ISpellChecker someSPellCHeckerObj =  spellCheckerFactory.GetSomeSpellChecker("gr");

            //Notepad np1 = new Notepad(null);
            //np1.DoSpellCheck();

            HindiSpellChecker hsp = new HindiSpellChecker();
            Notepad np2 = new Notepad(hsp);
            np2.DoSpellCheck();

            KlingonSpellChecker klingon = new KlingonSpellChecker();
            Notepad np3 = new Notepad(klingon);
            np3.DoSpellCheck();

            #endregion
        }
    }
    public class Notepad
    {
        SpellCheckerFactory factory = new SpellCheckerFactory();
        private ISpellChecker _checker = null;
        // When you have dependecy set on either Interface or an Abstract entity, at a constructor level : we call this as a constructor level Dependency Injection Pattern.
        // This follows : OCP - Open/ Closed Principle: Your application is closed for modification but open for extension.
        // We have achieved super dependency on ISpellChecker , but which one can be decided later in the code.(loose coupling of harcoded object binding)
        public Notepad(ISpellChecker somechecker)
        {
            if (somechecker == null)
            {
                _checker = factory.GetSomeSpellChecker(null);
            }
            else
            {
                _checker = somechecker;
            }
        }
        //public Notepad(string lang)
        //{
        //    if (lang == null)
        //    {
        //        _checker = new EnglishSpellChecker();
        //    }
        //    else
        //    {
        //        _checker = factory.GetSomeSpellChecker(lang); 
        //    }
        //}
        public void Cut()
        {
            Console.WriteLine("Cut done");
        }
        public void Copy()
        {
            Console.WriteLine("Copy done");
        }
        public void Paste()
        {
            Console.WriteLine("Paste done");
        }

        public void DoSpellCheck()
        {
            _checker.SpellChek();
        }
    }
    public interface ISpellChecker
    {
        void SpellChek();
    }
    public class SpellCheckerFactory
    {
        public ISpellChecker GetSomeSpellChecker(string lang)
        {
            ISpellChecker checker = null;
            switch (lang)
            {
                case "en":
                    checker = new EnglishSpellChecker();
                    break;
                case "gr":
                    checker = new GermanSpellChecker();
                    break;
                case "sp":
                    checker = new SpanishSpellChecker();
                    break;
                default:
                    checker = new EnglishSpellChecker();
                    break;
            }
            return checker;
        }
    }
    public class EnglishSpellChecker:ISpellChecker
    {
        public void SpellChek()
        {
            // huge code.. 
            // we decided to consider this huge method code as a sperate mini project.
            Console.WriteLine("SpellCheck done in English Language");
        }
    }

    public class GermanSpellChecker:ISpellChecker
    {
        public void SpellChek()
        {
            // huge code.. 
            // we decided to consider this huge method code as a sperate mini project.
            Console.WriteLine("SpellCheck done in German Language");
        }
    }
    public class SpanishSpellChecker : ISpellChecker
    {
        public void SpellChek()
        {
            // huge code.. 
            // we decided to consider this huge method code as a sperate mini project.
            Console.WriteLine("SpellCheck done in Spanish Language");
        }
    }
    public class HindiSpellChecker : ISpellChecker
    {
        public void SpellChek()
        {
            // huge code.. 
            // we decided to consider this huge method code as a sperate mini project.
            Console.WriteLine("SpellCheck done in Hindi Language");
        }
    }
    public class KlingonSpellChecker : ISpellChecker
    {
        public void SpellChek()
        {
            // huge code.. 
            // we decided to consider this huge method code as a sperate mini project.
            Console.WriteLine("SpellCheck done in Klingon Language");
        }
    }
}
