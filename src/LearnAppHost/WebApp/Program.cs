using CommonAppHostLib;

namespace WebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Various options to setup an app host
            int mode = 0;
            switch (mode)
            {
                case 1:
                    WebAppSetup.RunWebApp(args);
                    break;
                case 2:
                    CommonHostSetup.RunWebHost(args);
                    break;
                case 3:
                    CommonHostSetup.RunHostApp(args);
                    break;
                case 4:
                    CommonHostSetup.RunHost(args);
                    break;
                default:
                    Console.WriteLine("Example");
                    break;
            }
        }
    }
}
