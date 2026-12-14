using System;
using System.Collections.Generic;
using System.Text;

namespace MovieProjekt
{
    public class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            if(args.Length > 0 && args[0] == "--stat")
            {
                Console.WriteLine("fut a konzol...");
                Statisztika statisztika = new Statisztika();

            }
            else
            {
                var app = new App();
                app.InitializeComponent();
                app.Run();
            }
        }
    }
}
