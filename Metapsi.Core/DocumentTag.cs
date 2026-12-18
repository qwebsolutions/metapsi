using Metapsi.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;

namespace Metapsi.Html;

public class HtmlDocument : HtmlTag
{
    public HtmlDocument(HtmlTag head, HtmlTag body) : base("html")
    {
        this.AddChild(head);
        this.AddChild(body);
    }

    //public HtmlTag Head { get; } = new HtmlTag("head");
    //public HtmlTag Body { get; } = new HtmlTag("body");

    public override string ToHtml(ToHtmlOptions options)
    {
        StringBuilder stringBuilder = new StringBuilder();
        stringBuilder.AppendLine("<!DOCTYPE html>");
        stringBuilder.AppendLine(base.ToHtml(options));
        return stringBuilder.ToString();
    }
}