using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication4.Services
{
    internal class Log
    {
        public Log(string message)
        {
            WriteLog(message);
        }
        public Log()
        {
        }
        public void WriteLog(string message)
        {
            try
            {
                System.IO.File.AppendAllText("C:\\Users\\Admin\\source\\repos\\AvaloniaApplication4\\MYDEBUG.txt",
                    $"{DateTime.Now:HH:mm:ss} - {message}\n");
            }
            catch( Exception ex )
            {
                Console.WriteLine( ex.ToString() );
                Console.WriteLine(message);
            }
        }
    }
}
