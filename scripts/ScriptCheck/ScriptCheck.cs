// Runs the mod's event scripts in the game's own IronPython, with stand-in API objects, and fires their events.
// Compiled with the .NET Framework compiler because the game's IronPython does not start on modern .NET.
//
//   ScriptCheck <game managed folder> <folder with System.Memory.dll> <harness.py> <script.py>...

using System;
using System.IO;
using System.Reflection;

static class ScriptCheck
{
    static string _managed, _support;

    static Assembly Resolve(object sender, ResolveEventArgs e)
    {
        var name = new AssemblyName(e.Name).Name;
        foreach (var a in AppDomain.CurrentDomain.GetAssemblies()) if (a.GetName().Name == name) return a;
        foreach (var dir in new[] { _support, _managed })
        {
            var p = Path.Combine(dir, name + ".dll");
            if (File.Exists(p)) return Assembly.LoadFrom(p);
        }
        return null;
    }

    static int Main(string[] args)
    {
        if (args.Length < 4) { Console.WriteLine("usage: ScriptCheck <managed> <support> <harness.py> <script.py>..."); return 2; }
        _managed = args[0]; _support = args[1];
        AppDomain.CurrentDomain.AssemblyResolve += Resolve;
        return Run(args);
    }

    static int Run(string[] args)
    {
        int failures = 0;
        var harness = File.ReadAllText(args[2]);
        for (int i = 3; i < args.Length; i++)
        {
            try
            {
                var ip = Assembly.LoadFrom(Path.Combine(_managed, "IronPython.dll"));
                var engine = ip.GetType("IronPython.Hosting.Python").GetMethod("CreateEngine", Type.EmptyTypes).Invoke(null, null);
                var et = engine.GetType();
                var rt = et.GetProperty("Runtime").GetValue(engine, null);
                rt.GetType().GetMethod("LoadAssembly").Invoke(rt, new object[] { Assembly.LoadFrom(Path.Combine(_managed, "Blindflug.Source.dll")) });
                MethodInfo exec = null;
                foreach (var m in et.GetMethods())
                {
                    var ps = m.GetParameters();
                    if (m.Name == "Execute" && !m.IsGenericMethod && ps.Length == 2 && ps[0].ParameterType == typeof(string)) exec = m;
                }
                var scope = et.GetMethod("CreateScope", Type.EmptyTypes).Invoke(engine, null);
                var set = Array.Find(scope.GetType().GetMethods(), m => m.Name == "SetVariable" && m.GetParameters().Length == 2 && m.GetParameters()[1].ParameterType == typeof(object));
                set.Invoke(scope, new object[] { "SOURCE", File.ReadAllText(args[i]).Replace("\r\n", "\n") });
                set.Invoke(scope, new object[] { "NAME", Path.GetFileName(args[i]) });
                exec.Invoke(engine, new object[] { harness, scope });
                var get = Array.Find(scope.GetType().GetMethods(), m => m.Name == "GetVariable" && !m.IsGenericMethod && m.GetParameters().Length == 1);
                Console.WriteLine("OK    " + Path.GetFileName(args[i]) + ": " + get.Invoke(scope, new object[] { "RESULT" }));
            }
            catch (Exception e)
            {
                while (e.InnerException != null) e = e.InnerException;
                Console.WriteLine("FAIL  " + Path.GetFileName(args[i]) + ": " + e.GetType().Name + ": " + e.Message);
                failures++;
            }
        }
        return failures == 0 ? 0 : 1;
    }
}
