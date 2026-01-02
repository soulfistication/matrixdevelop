using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Matrixdevelop
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            int width = 500;
            int height = 500;  
            int pixels = width * height;

            Console.WriteLine("Hello Windows XP and .NET Framework 2.0");

            Console.WriteLine("Load .exe created from Windows 11 and Visual Studio 2022");

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
