using System;
using System.Collections.Generic;
using System.Linq;

namespace Metapsi.Html;

public class CssTrackerNode : IHtmlNode
{
    public HashSet<Action<CssBuilder>> ExternalStylesheetBuilders { get; set; } = new();
    public HashSet<Action<CssBuilder>> InlineStylesheetBuilders { get; set; } = new();

    public bool IsEquivalentTo(IHtmlNode other)
    {
        if (other == null)
            return false;
        return other is CssTrackerNode;
    }

    public string ToHtml(ToHtmlOptions options)
    {
        //var externalBuilders = new HashSet<Action<CssBuilder>>(ExternalStylesheetBuilders.SelectMany(x => x.Fragments));

        var inlineStylesheet = HtmlBuilder.Node(b =>
        {
            return b.HtmlStyleSheet(b =>
            {
                foreach (var builder in InlineStylesheetBuilders)
                {
                    if (!ExternalStylesheetBuilders.Contains(builder))
                    {
                        builder(b);
                    }
                }
            });
        });

        return inlineStylesheet.ToHtml(options);
    }

    public static CssTrackerNode Get(HtmlBuilder b)
    {
        CssTrackerNode cssTracker = null;
        var existingNode = b.Document.Head.Children.SingleOrDefault(x => x is CssTrackerNode);
        if (existingNode == null)
        {
            cssTracker = new CssTrackerNode();
            b.HeadAppend(cssTracker);
        }
        else
        {
            cssTracker = existingNode as CssTrackerNode;
        }

        return cssTracker;
    }
}
