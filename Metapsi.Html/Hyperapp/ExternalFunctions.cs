using Metapsi.Html;
using Metapsi.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Metapsi.Hyperapp
{
    public static class ExternalFunctions
    {
        /// <summary>
        /// Creates a text node (leaf node, no children)
        /// </summary>
        /// <param name="b"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public static Var<IVNode> Text(this ClientLayoutBuilder b, Var<string> text)
        {
            var resource = b.ResolvePath(HyperappExtensions.HyperappJs);
            var textFn = b.ImportName<Func<string, IVNode>>(resource, "text");
            return b.Call(textFn, text);
        }

        /// <summary>
        /// Creates a text node (leaf node, no children)
        /// </summary>
        /// <param name="b"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public static Var<IVNode> Text(this ClientLayoutBuilder b, string text)
        {
            return b.Text(b.Const(text));
        }

        // All parameters

        /// <summary>
        /// Creates a virtual node
        /// </summary>
        /// <param name="b"></param>
        /// <param name="tag"></param>
        /// <param name="props"></param>
        /// <param name="children"></param>
        /// <returns></returns>
        public static Var<IVNode> H(ClientLayoutBuilder b, Var<string> tag, Var<object> props, Var<List<IVNode>> children)
        {
            var resource = b.ResolvePath(HyperappExtensions.HyperappJs);
            var h = b.ImportName<Func<string, object, List<IVNode>, IVNode>>(resource, "h");
            return b.Call(h, tag, props, b.Call(ValidChildren, children));
        }

        public static Var<IVNode> H(ClientLayoutBuilder b, string tag, Var<object> props, Var<List<IVNode>> children)
        {
            return H(b, b.Const(tag), props, children);
        }

        public static Var<IVNode> H(ClientLayoutBuilder b, Var<string> tag, Var<object> props, params Var<IVNode>[] children)
        {
            return H(b, tag, props, b.List(children));
        }

        public static Var<IVNode> H(ClientLayoutBuilder b, string tag, Var<object> props, params Var<IVNode>[] children)
        {
            return H(b, b.Const(tag), props, b.List(children));
        }

        // Without props. Children are optional, so this signatures include the ones without children

        public static Var<IVNode> H(ClientLayoutBuilder b, Var<string> tag, Var<List<IVNode>> children)
        {
            return H(b, tag, b.NewObj<object>(), children);
        }

        public static Var<IVNode> H(ClientLayoutBuilder b, string tag, Var<List<IVNode>> children)
        {
            return H(b, tag, b.NewObj<object>(), children);
        }

        public static Var<IVNode> H(ClientLayoutBuilder b, Var<string> tag, params Var<IVNode>[] children)
        {
            return H(b, tag, b.NewObj<object>(), children);
        }

        public static Var<IVNode> H(ClientLayoutBuilder b, string tag, params Var<IVNode>[] children)
        {
            return H(b, tag, b.NewObj<object>(), children);
        }

        // Just tag

        public static Var<IVNode> H(this ClientLayoutBuilder b, Var<string> tag)
        {
            return H(b, tag, b.NewObj<object>());
        }

        public static Var<IVNode> H(this ClientLayoutBuilder b, string tag)
        {
            return H(b, b.Const(tag), b.NewObj<object>());
        }

        public static Var<bool> IsVoidNode(this ClientLayoutBuilder b, Var<IVNode> node)
            //where TSyntaxBuilder : SyntaxBuilder
        {
            return b.AreEqual(b.GetProperty<string>(node, b.Const("tag")), b.Const(VoidNodeTag));
        }

        public static Var<bool> IsValidNode(this ClientLayoutBuilder b, Var<IVNode> node)
            //where TSyntaxBuilder : SyntaxBuilder
        {
            return b.Not(b.IsVoidNode(node));
        }

        public static Var<List<IVNode>> ValidChildren(this ClientLayoutBuilder b, Var<List<IVNode>> children)
        {
            return b.Filter(children, IsValidNode);
        }

        public const string VoidNodeTag = "--void--";

        /// <summary>
        /// Void nodes do not get added AT ALL to the DOM
        /// They're not just invisible/hidden, they are markers for 'do not add the result of this builder'
        /// </summary>
        /// <param name="b"></param>
        /// <returns></returns>
        public static Var<IVNode> VoidNode(this ClientLayoutBuilder b)
        {
            return H(b, b.Const(VoidNodeTag), b.NewObj<object>());
        }
    }
}
