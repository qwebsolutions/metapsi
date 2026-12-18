namespace Metapsi;

public class ResourceIdentifier
{
    public ResourceIdentifier(string package, string version, string fileName)
    {
        this.Package = package;
        this.Version = version;
        this.FileName = fileName;
    }

    public string Package { get; }
    public string Version { get; }
    public string FileName { get; }

    public const string DynamicVersion = "@dynamic";

    public static ResourceIdentifier Embedded(System.Reflection.Assembly assembly, string version, string logicalName)
    {
        return new ResourceIdentifier(assembly.GetName().Name, version, logicalName);
    }
}
