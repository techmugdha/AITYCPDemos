namespace _10Demo_MVCFilters.Loggers
{
    public class Logger
    {
        private static readonly Logger _logger = new Logger();
        private Logger()
        {
            
        }
        public static Logger GetLogger() 
        {
            return _logger;
        }
        public void Log(string message)
        {
            string filePath = @"D:\2026\DotNet\AITYCPDemos\MVCWebDemos\10Demo_MVCFilters\Loggers\LogData\log.txt";

            FileStream fs = null;
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            }
            else
            {
                fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            }

            StreamWriter writer = new StreamWriter(fs);
            writer.WriteLine($"Logged -- {message} at {DateTime.Now.ToString()}");

            writer.Flush();
            writer.Close();
            fs.Close();
        }

    }
}
