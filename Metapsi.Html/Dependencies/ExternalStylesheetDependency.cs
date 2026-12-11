using System;

namespace Metapsi.Html;

//public class ExternalStylesheetDependency : IDependency, IInlineImport
//{
//    //private readonly EmbeddedResource embeddedResource;

//    public ExternalStylesheetDependency(string path)
//    {
//        this.embeddedResource = embeddedResource;
//    }

//    public string DependencyId => embeddedResource.FileName;

//    void IInlineImport.Import(HtmlBuilder b)
//    {
//        var path = b.ResolvePath(this.embeddedResource);
//        b.HeadAppend(
//            b.HtmlLink(
//                b =>
//                {
//                    b.SetRel("stylesheet");
//                    b.SetHref(path);
//                }));
//    }
//}