internal static class NativeProjectPaths
{
    // Resolve only bounded ancestors of this isolated host, never the live Steam installation.
    internal static string? Root
    {
        get
        {
            var start=new DirectoryInfo(Environment.CurrentDirectory);
            for(int i=0;i<10 && start!=null;i++,start=start.Parent)
                if(File.Exists(Path.Combine(start.FullName,".gitignore")) && File.Exists(Path.Combine(start.FullName,"FirstBot","FirstBot.csproj")) && Directory.Exists(Path.Combine(start.FullName,"server"))) return start.FullName;
            return null;
        }
    }
}
