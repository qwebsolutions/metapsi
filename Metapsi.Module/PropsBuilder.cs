using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Metapsi.Syntax
{
    public class PropsBuilder<TProps> :
        ClientVar<TProps>,
        IObjBuilder,
        IAttributesBuilder,
        IAttributesBuilder<TProps>,
        IClientVar,
        ILambdaExpressionBuilder,
        IIfExpressionBuilder<PropsBuilder<TProps>>,
        IIfStatementBuilder<PropsBuilder<TProps>>,
        INullCheckBuilder
    {
        private readonly ModuleBuilder moduleBuilder;
        private readonly List<SyntaxNode> nodes;

        public PropsBuilder(ModuleBuilder moduleBuilder, List<SyntaxNode> nodes, IVariable var)
        {
            this.moduleBuilder = moduleBuilder;
            this.nodes = nodes;
            this.Props = var.As<TProps>();
            this.Name = (var as IClientVar).Name;
        }

        ModuleBuilder ISyntaxBuilder.ModuleBuilder => this.moduleBuilder;

        public Var<TProps> Props { get; set; }

        public string ResolvePath(ResourceIdentifier resource)
        {
            return this.moduleBuilder.ResourcePathResolver.ResolvePath(resource);
        }

        public void Require(IDependency dependency)
        {
            this.moduleBuilder.Require(dependency);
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

        public void SetProperty<T>(Var<string> propertyName, Var<T> value)
        {
            this.SetProperty(this.Props, propertyName, value);
        }

        void ISyntaxBuilder.AddSyntaxNode(SyntaxNode syntaxNode)
        {
            this.nodes.Add(syntaxNode);
        }

        List<SyntaxNode> ISyntaxBuilder.GetNodes()
        {
            return this.nodes;
        }


        public Var<TResult> Get<TInput1, TResult>(Var<TInput1> input, Expression<Func<TInput1, TResult>> expression)
        {
            return Core.GetLax(this, expression, input).As<TResult>();
        }

        public Var<TResult> Get<TInput1, TInput2, TResult>(Var<TInput1> input1, Var<TInput2> input2, Expression<Func<TInput1, TInput2, TResult>> expression)
        {
            return Core.GetLax(this, expression, input1, input2).As<TResult>();
        }

        public Var<TResult> Get<TInput1, TInput2, TInput3, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Expression<Func<TInput1, TInput2, TInput3, TResult>> expression)
        {
            return Core.GetLax(this, expression, input1, input2, input3).As<TResult>();
        }

        public Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Var<TInput4> input4, Expression<Func<TInput1, TInput2, TInput3, TInput4, TResult>> expression)
        {
            return Core.GetLax(this, expression, input1, input2, input3, input4).As<TResult>();
        }

        public Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TInput5, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Var<TInput4> input4, Var<TInput5> input5, Expression<Func<TInput1, TInput2, TInput3, TInput4, TInput5, TResult>> expression)
        {
            return Core.GetLax(this, expression, input1, input2, input3, input4, input5).As<TResult>();
        }

        public Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TInput5, TInput6, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Var<TInput4> input4, Var<TInput5> input5, Var<TInput6> input6, Expression<Func<TInput1, TInput2, TInput3, TInput4, TInput5, TInput6, TResult>> expression)
        {
            return Core.GetLax(this, expression, input1, input2, input3, input4, input5, input6).As<TResult>();
        }

        public Var<bool> HasValue(Var<string> v)
        {
            return Core.HasValue(this, v);
        }

        public Var<bool> HasObject<T>(Var<T> v)
        {
            return Core.HasObject(this, v);
        }
        public Var<TResult> If<TResult>(Var<bool> check, Func<PropsBuilder<TProps>, Var<TResult>> ifTrue, Func<PropsBuilder<TProps>, Var<TResult>> ifFalse)
        {
            return Core.If(this, check, ifTrue, ifFalse);
        }

        public void If(Var<bool> check, Action<PropsBuilder<TProps>> ifTrue, Action<PropsBuilder<TProps>> ifFalse)
        {
            Core.If(this, check, ifTrue, ifFalse);
        }

        public void If(Var<bool> check, Action<PropsBuilder<TProps>> ifTrue)
        {
            Core.If(this, check, ifTrue);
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

        public Var<T> Const<T>(T value)
        {
            return SyntaxBuilderExtensions.Const(this, value);
        }
    }

    public static class PropsBuilderExtensions
    {
        /// <summary>
        /// Sets properties on an already existing object
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="b"></param>
        /// <param name="obj"></param>
        /// <param name="setProps"></param>
        /// <returns></returns>
        public static Var<T> SetProps<T>(this ISyntaxBuilder b, IVariable obj, Action<PropsBuilder<T>> setProps)
        {
            var propsBuilder = new PropsBuilder<T>(b.ModuleBuilder, b.GetNodes(), obj);
            if (setProps != null)
            {
                setProps(propsBuilder);
            }
            return propsBuilder.Props;
        }

        /// <summary>
        /// Creates a new object of type T using the default values of the object properties
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="b"></param>
        /// <param name="setProps"></param>
        /// <returns></returns>
        public static Var<T> NewObj<T>(this ISyntaxBuilder b, Action<PropsBuilder<T>> setProps)
            where T : new()
        {
            var obj = b.NewObj<T>();
            var propsBuilder = new PropsBuilder<T>(b.ModuleBuilder, b.GetNodes(), obj);
            if (setProps != null)
            {
                setProps(propsBuilder);
            }
            return propsBuilder.Props;
        }

        public static void Set<TObject, TValue>(this PropsBuilder<TObject> b, System.Linq.Expressions.Expression<Func<TObject, TValue>> onProperty, Var<TValue> value)
        {
            b.Set(b.Props, onProperty, value);
        }

        public static void Set<TObject, TValue>(this PropsBuilder<TObject> b, System.Linq.Expressions.Expression<Func<TObject, TValue>> onProperty, TValue value)
        {
            // Guard against 'double clienting'
            if (value is IVariable)
            {
                Core.SetLax(b, b.Props, onProperty, value as IVariable);
            }
            else
            {
                b.Set(onProperty, b.Const(value));
            }
        }

        public static Var<TValue> Get<TObject, TValue>(this PropsBuilder<TObject> b, System.Linq.Expressions.Expression<Func<TObject, TValue>> property)
        {
            return b.Get(b.Props, property);
        }

        public static void SetIfExists<TObject, TValue>(this PropsBuilder<TObject> b, System.Linq.Expressions.Expression<Func<TObject, TValue>> onProperty, Var<TValue> value)
        {
            b.If(b.HasObject(value), b => b.Set(onProperty, value));
        }

        public static void AddProps<T>(this PropsBuilder<T> b, System.Action<PropsBuilder<T>> setProps)
        {
            if (setProps != null)
                setProps(b);
        }
    }
}