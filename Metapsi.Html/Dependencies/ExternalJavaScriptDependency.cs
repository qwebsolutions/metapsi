using System;
using System.Collections.Generic;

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

public class EmbeddedStyleSheetDependency : IDependency
{
    public EmbeddedStyleSheetDependency(string package, string version, string fileName)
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

    public Metapsi.DependencyImport GetImport(HtmlBuilder b, IDependencyResolver dependencyResolver)
    {
        var path = b.ResolvePath(new ResourceIdentifier(this.Package, this.Version, this.FileName));
        if (string.IsNullOrEmpty(path))
        {
            throw new Exception($"Stylesheet cannot be resolved: {FileName}");
        }

        return new Metapsi.DependencyImport(
            b.HtmlLink(
                b =>
                {
                    b.SetRel("stylesheet");
                    b.SetHref(path);
                }),
            new List<IDependency>(),
            new List<IDependency>());
    }
}

public class EmbeddedScriptDependency : IDependency
{
    public EmbeddedScriptDependency(string package, string version, string fileName)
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

    public Metapsi.DependencyImport GetImport(HtmlBuilder b, IDependencyResolver dependencyResolver)
    {
        var path = b.ResolvePath(new ResourceIdentifier(this.Package, this.Version, this.FileName));
        if (string.IsNullOrEmpty(path))
        {
            throw new Exception($"Script cannot be resolved: {FileName}");
        }

        return new Metapsi.DependencyImport(
            b.HtmlScript(
                b =>
                {
                    b.SetTypeModule();
                    b.SetSrc(path);
                }),
            new List<IDependency>(),
            new List<IDependency>());
    }
}