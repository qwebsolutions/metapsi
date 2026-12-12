using System;

namespace Metapsi.Html;

//public class ExternalJavaScriptDependency : IDependency, IInlineImport
//{
//    public string JsPath { get; set; }
//    public bool IsModule { get; set; }

//    public string DependencyId => JsPath;

//    void IInlineImport.Import(HtmlBuilder b)
//    {
//        b.HeadAppend(
//            b.HtmlScript(
//                b =>
//                {
//                    b.SetSrc(JsPath);
//                    if (IsModule)
//                    {
//                        b.SetTypeModule();
//                    }
//                }));
//    }
//}

public class ExternalStyleSheetDependency : IDependency
{
    public ExternalStyleSheetDependency(string package, string version, string fileName)
    {
        Package = package;
        Version = version;
        FileName = fileName;
        this.DependencyId = $"{Package}/{Version}/{FileName}";
    }

    public string Package { get; }
    public string Version { get; }
    public string FileName { get; }
    public string DependencyId { get; }

    public string GetDependencyId(IJsonSerializer serializer, IHasher hasher)
    {
        return this.DependencyId;
    }
}

public class ExternalScriptDependency : IDependency
{
    public ExternalScriptDependency(string package, string version, string fileName)
    {
        Package = package;
        Version = version;
        FileName = fileName;
        this.DependencyId = $"{Package}/{Version}/{FileName}";
    }

    public string Package { get; }
    public string Version { get; }
    public string FileName { get; }
    public string DependencyId { get; }

    public string GetDependencyId(IJsonSerializer serializer, IHasher hasher)
    {
        return this.DependencyId;
    }
}

//public class CustomElementDependency : IDependency
//{
//    public string Package { get; set; }
//    public string Version { get; set; }
//    public string Tag { get; set; }

//    public string DependencyId => $"custom-element/{Package}/version/{Tag}";
//}