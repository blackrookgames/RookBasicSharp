using System;
using System.IO;
using System.Collections.Generic;
using RookBasicSharp;
using Microsoft.VisualBasic;

namespace test
{
    class Program
    {
        static Random random = new(0);

        static void Randomize(ICallableActionContext context)
        {
            random = new((int)(DateTime.UtcNow.Ticks & 0x7FFFFFFF));
        }

        static void Rnd(ICallableActionContext context)
        {
            BasicException.AssertArgRange(context, max: 2);
            BasicException.AssertOutArgCount(context, 1);
            if (context.Input.Count > 0)
            {
                var arg0 = (long)Math.Ceiling(context.Input[0].AsReal());
                if (context.Input.Count > 1)
                {
                    var arg1 = (long)Math.Ceiling(context.Input[1].AsReal());
                    context.Output[0].Value = new(random.NextInt64(arg0, arg1));
                }
                else context.Output[0].Value = new(random.NextInt64(arg0));
            }
            else context.Output[0].Value = new(random.NextInt64());
        }

        static int Main(string[] args)
        {
            // Make sure there's arguments
            if (args is null || args.Length == 0)
            {
                Console.WriteLine("BasicSharp.Test [dump] <path>");
                return 0;
            }
            bool dump = args.Length > 1 && args[0] == "dump";
            // Initialize interpreter
            Interpreter basic = new();
            basic.Callables.Add(new(CallableHeader.CreateRegular(
                "RANDOMIZE", 0, 0), Randomize));
            basic.Callables.Add(new(CallableHeader.CreateRegular(
                "RND", -1, 1), Rnd));
            // Open file
            string code;
            try
            { code = File.ReadAllText(args[dump ? 1 : 0]); }
            catch (Exception e)
            {
                Console.Error.WriteLine(e.Message);
                return 1;
            }
            // Execute
            try
            {
                if (dump) basic.Dump(code);
                else basic.Execute(code);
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
