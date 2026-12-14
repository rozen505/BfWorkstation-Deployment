using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonServices
{
    public class LoggerService
    {
        public void Info(string message)
        {
            Console.WriteLine($"INFO [{DateTime.Now:g}] - {message}");
        }

        public void Error(Exception ex)
        {
            Console.WriteLine($"ERROR [{DateTime.Now:g}] - {ex.Message} [{ex.StackTrace}]");
        }
    }
}
