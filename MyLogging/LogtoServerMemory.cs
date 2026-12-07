using Microsoft.AspNetCore.Mvc.Localization;

namespace CollegeApp.MyLogging
{
    public class LogToServerMemory : IMyLogger
    {
        public void log (string message)
        {
            Console.WriteLine(message);
            Console.WriteLine("LogtoServerMemory called");
        }
    }
}