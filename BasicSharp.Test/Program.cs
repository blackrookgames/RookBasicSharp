using System;
using System.IO;
using System.Collections.Generic;

namespace RookBasicSharp.Test
{
    class Program
    {
        static int Main(string[] args)
        {
            Interpreter basic = new(File.ReadAllText("./test.bas"));
            try
            {
                basic.Exec();
            }
            catch (BasicException e)
            {
                throw;
                Console.Error.WriteLine($"{e.Message} Line: {e.Line}");
                return 1;
            }
            return 0;
        }
    }
}
