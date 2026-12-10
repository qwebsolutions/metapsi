using Metapsi.Syntax;

namespace Metapsi
{
    public interface IStyleBuilder
    {
        /// <summary>
        /// Adds a specific style
        /// </summary>
        /// <param name="property"></param>
        /// <param name="value"></param>
        public void AddStyle(string property, string value);
        public void AddStyle(Var<string> property, Var<string> value);
    }

    public interface IHtmlPropsBuilder : IStyleBuilder, ICanRequireDependency, IConstBuilder, ILambdaExpressionBuilder, INullCheckBuilder
    {
        /// <summary>
        /// Sets HTML attribute to specific value
        /// </summary>
        /// <param name="attribute">The attribute to set</param>
        /// <param name="value">The value</param>
        void SetAttribute(Var<string> attribute, Var<string> value);
        void SetAttribute(Var<string> attribute, Var<bool> value);
        void SetAttribute(Var<string> attribute, Var<int> value);

        void SetAttribute(string attribute, string value);
        void SetAttribute(string attribute, bool value);
        /// <summary>
        /// Sets boolean attribute to true
        /// </summary>
        /// <param name="attribute"></param>
        void SetAttribute(string attribute);
        void SetAttribute(string attribute, int value);

        void AddClass(string className);
        void AddClass(Var<string> className);
    }

    public interface IHtmlPropsBuilder<T> : IHtmlPropsBuilder
    {

    }

    public static class HtmlPropsBuilderExtensions
    {
        public static void SetAttribute(this IHtmlPropsBuilder b, string attribute, Var<string> value)
        {
            b.SetAttribute(b.Const(attribute), value);
        }

        public static void SetAttribute(this IHtmlPropsBuilder b, string attribute, Var<bool> value)
        {
            b.SetAttribute(b.Const(attribute), value);
        }

        public static void SetAttribute(this IHtmlPropsBuilder b, string attribute, Var<int> value)
        {
            b.SetAttribute(b.Const(attribute), value);
        }

        //public static void SetAttribute(this IHtmlPropsBuilder b, string attribute, Var<string> value)
        //{
        //    b.SetAttribute(b.Const(attribute), value);
        //}

        //public static void SetAttribute(this IHtmlPropsBuilder b, string attribute, string value)
        //{
        //    b.SetAttribute(attribute, b.Const(value));
        //}

        ///// <summary>
        ///// Sets boolean attribute
        ///// </summary>
        ///// <param name="name"></param>
        //public static void SetAttribute(this IHtmlPropsBuilder b, string name)
        //{
        //    b.SetAttribute(b.Const(name), b.Const(true));
        //}
    }
}