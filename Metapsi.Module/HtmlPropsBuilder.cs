using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Metapsi.Syntax
{
    public class HtmlPropsBuilder<TProps> : PropsBuilder<TProps>, IAttributesBuilder, IAttributesBuilder<TProps>
    {
        public HtmlPropsBuilder(ModuleBuilder moduleBuilder, List<SyntaxNode> nodes, IVariable var) : base(moduleBuilder, nodes, var)
        {
        }

        public void AddClass(string className)
        {
            this.AddClass(this.Const(className));
        }

        private Var<List<object>> GetClassList()
        {
            return GetClassList(this, this.Props.As<object>());
        }

        private static Var<List<object>> GetClassList(PropsBuilder<TProps> b, Var<object> props)
        {
            var classList = b.GetProperty<List<object>>(props, b.Const("class"));
            return b.If(
                b.HasObject(classList),
                b => classList,
                b =>
                {
                    var newList = b.NewCollection<object>();
                    b.SetProperty(props, b.Const("class"), newList);
                    return newList;
                });
        }

        public void AddClass(Var<string> @class)
        {
            AddClass(this, this.Props.As<object>(), @class);
        }

        private static void AddClass(PropsBuilder<TProps> b, Var<object> props, Var<string> @class)
        {
            b.Push(GetClassList(b, props), @class.As<object>());
        }

        public void SetClass(Var<string> @class)
        {
            var classList = this.GetClassList();
            this.Clear(classList);
            this.Push(classList.As<List<string>>(), @class);
        }

        public void SetClass(string @class)
        {
            this.SetClass(this.Const(@class));
        }

        public void AddClass(Var<string> @class, Var<bool> enabled)
        {
            this.Push(this.GetClassList(), this.NewObj<object>(
                b =>
                {
                    b.SetProperty(b.Props, @class, enabled);
                }));
        }

        public void AddStyle(string property, string value)
        {
            this.AddStyle(property, this.Const(value));
        }

        public void AddStyle(string property, Var<string> value)
        {
            this.AddStyle(this.Const(property), value);
        }

        public void AddStyle(Var<string> property, Var<string> value)
        {
            var currentStyle = this.GetProperty<object>(this.Props, "style");
            this.If(
                Core.Not(this, this.HasObject(currentStyle)),
                b =>
                {
                    b.SetProperty(this.Props, b.Const("style"), b.NewObj<object>());
                });

            currentStyle = this.GetProperty<object>(this.Props, "style");
            this.SetProperty(currentStyle, property, value);
        }

        public void SetAttribute(Var<string> attribute, Var<string> value)
        {
            this.SetProperty(this.Props, attribute, value);
        }

        public void SetAttribute(string attribute, string value)
        {
            this.SetAttribute(this.Const(attribute), this.Const(value));
        }

        public void SetAttribute(Var<string> attribute, Var<bool> value)
        {
            this.SetProperty(this.Props, attribute, value);
        }

        public void SetAttribute(string attribute, bool value)
        {
            this.SetAttribute(this.Const(attribute), this.Const(value));
        }

        public void SetAttribute(string attribute)
        {
            this.SetAttribute(this.Const(attribute), this.Const(true));
        }

        public void SetAttribute(Var<string> attribute, Var<int> value)
        {
            this.SetProperty(this.Props, attribute, value);
        }

        public void SetAttribute(string attribute, int value)
        {
            this.SetAttribute(this.Const(attribute), this.Const(value));
        }
    }
}