using Metapsi.Syntax;

namespace Metapsi.Html;

public static partial class HtmlFormExtensions
{
    public static void SetMethod(this IAttributesBuilder<HtmlForm> b, string method)
    {
        b.SetAttribute("method", method);
    }

    public static void SetMethodPost(this IAttributesBuilder<HtmlForm> b)
    {
        b.SetMethod("POST");
    }

    public static void SetAction(this IAttributesBuilder<HtmlForm> b, string action)
    {
        b.SetAttribute("action", action);
    }

    //public static void SetMethodPost(this PropsBuilder<HtmlForm> b)
    //{
    //    b.SetAttribute("method", "POST");
    //}

    //public static void SetAction(this PropsBuilder<HtmlForm> b, Var<string> action)
    //{
    //    b.SetAttribute("action", action);
    //}

    //public static void SetAction(this PropsBuilder<HtmlForm> b, string action)
    //{
    //    b.SetAction(b.Const(action));
    //}
}