using System;
using System.IO;
using System.Collections.Generic;
using RookBasicSharp;

namespace test
{
    class Program
    {
        static int Main(string[] args)
        {
            // Make sure there's arguments
            if (args is null || args.Length == 0)
            {
                Console.WriteLine("BasicSharp.Test <path>");
                return 0;
            }
            // Open file
            string code;
            try
            { code = File.ReadAllText(args[0]); }
            catch (Exception e)
            {
                Console.Error.WriteLine(e.Message);
                return 1;
            }
            // Execute
            Interpreter basic = new(code);
            try
            {
                basic.Exec();
            }
            catch (BasicException e)
            {
                Console.Error.WriteLine(e.Message);
                return 1;
            }
            // Success!!!
            return 0;
        }
    }
}
