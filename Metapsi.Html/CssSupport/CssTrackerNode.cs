using System;
using System.Collections.Generic;
using System.Linq;

namespace Metapsi.Html;

public class CssTrackerNode : IHtmlNode
{
    public List<CssFragmentDependency> ExternalFragments { get; set; } = new();
    public List<CssFragmentDependency> InPageFragments { get; set; } = new();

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
                foreach (var inPageFragment in InPageFragments)
                {
                    if (!ExternalFragments.Any(x => x.DependencyId == inPageFragment.DependencyId))
                    {
                        if (inPageFragment.Builder != null)
                        {
                            inPageFragment.Builder(b);
                        }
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
