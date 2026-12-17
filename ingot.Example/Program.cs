using ingot.Core;

using Version = ingot.Core.Common.Version;

namespace ingot.Example;

class Program
{
    static void Main(string[] args)
    {
        Pack pack = IPack.GetPack<ExamplePack>();

        pack.MinEngineVersion = new Version(1, 21, 0);
        pack.PackIcon = Path.Combine(AppContext.BaseDirectory, "Data", "pack_icon.png");
        pack.ScriptsEnabled = true;
        pack.LinkPacks = false;

        string scriptsDir = Path.Combine(AppContext.BaseDirectory, "scripts");
        pack.AddService(Path.Combine(scriptsDir, "services", "tick_service.js"), intervalTicks: 20);

        pack.CompileComMojang("/home/pyro/.var/app/io.mrarm.mcpelauncher/data/mcpelauncher/games/com.mojang/");
    }
}
