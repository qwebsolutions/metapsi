using Metapsi.Syntax;
using System;
using System.Linq;

namespace Metapsi.Html;

public static partial class HtmlScriptExtensions
{
    public static void SetTypeModule(this AttributesBuilder<HtmlScript> b)
    {
        b.SetAttribute("type", "module");
    }

    public static IHtmlNode HtmlScriptModule(
        this HtmlBuilder b,
        Action<AttributesBuilder<HtmlScript>> setAttributes,
        Action<ModuleBuilder> buildScript)
    {
        ModuleBuilder moduleBuilder = new ModuleBuilder(b.ResourcePathResolver, b.Hasher);
        if (buildScript != null)
        {
            buildScript(moduleBuilder);
        }
        foreach (var dependency in moduleBuilder.RequiredDependencies)
        {
            b.Require(dependency);
        }
        return b.HtmlScript(
            b =>
            {
                b.SetAttribute("type", "module");
                setAttributes(b);
            },
            new JsModuleNode()
            {
                Module = moduleBuilder.Module
            });
    }

    public static IHtmlNode HtmlScriptModule(
        this HtmlBuilder b,
        Action<ModuleBuilder> buildScript)
    {
        return b.HtmlScriptModule(b => { }, buildScript);
    }

    public static IHtmlNode HtmlScript(this HtmlBuilder b, Action<AttributesBuilder<HtmlScript>> buildAttributes, string unsafeContent)
    {
        if (HtmlTag.ContainsScriptEndTag(unsafeContent))
        {
            throw new ArgumentException($"Invalid script content");
        }
        return b.HtmlScript(buildAttributes, RawTextNode.Unsafe(unsafeContent));
    }
}
