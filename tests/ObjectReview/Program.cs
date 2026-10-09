using System.Runtime.Loader;

AssemblyLoadContext.Default.Resolving += (_, name) =>
{
    string? path = args.Select(dir => Path.Combine(dir, name.Name + ".dll")).FirstOrDefault(File.Exists);
    return path is null ? null : AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(path));
};
return ReviewProbe.Run();
