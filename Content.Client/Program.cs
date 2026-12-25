using System; //Tutorial
using Robust.Client;

namespace Content.Client
{
    internal static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            //Tutorial - Begin
            // Content.Client.exe already loaded this assembly from disk. Engine 299 sandboxing
            // reloads content from memory, which creates a second copy and crashes XAML populate.
            Environment.SetEnvironmentVariable("ROBUST_DISABLE_SANDBOX", "1");
            //Tutorial - End
            ContentStart.Start(args);
        }
    }
}
