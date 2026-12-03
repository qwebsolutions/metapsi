using Metapsi.Html;
using Metapsi.Hyperapp;
using Metapsi.Syntax;

namespace Metapsi.Samples;

public static class ClientSideOnlyArea
{
    public class Model
    {
        public string PostUrl { get; set; }
        public string Message { get; set; } = "";
    }

    public static Var<IVNode> ClientSideView(this LayoutBuilder b, Var<Model> model)
    {
        return b.HtmlDiv(
            b =>
            {
                b.AddClass(Stylesheet.Panel);
                b.AddClass(Stylesheet.FormRow);
            },
            b.HtmlInput(
                b =>
                {
                    b.AddClass(Stylesheet.Input);
                    b.BindTo(model, x => x.Message);
                }),
            b.HtmlButton(
                b =>
                {
                    b.AddClass(Stylesheet.Button);
                    b.SetDisabled(b.Not(b.HasValue(b.Get(model, x => x.Message))));
                    b.OnClickAction(b.MakeAction((SyntaxBuilder b, Var<Model> model) =>
                    {
                        return b.MakeStateWithEffects(
                            b.Clone(model),
                            b.PostJsonEffect(
                                b.Get(model, x => x.PostUrl),
                                b.Get(model, x => x.Message),
                                b.MakeAction((SyntaxBuilder b, Var<Model> model) =>
                                {
                                    b.Set(model, x => x.Message, b.Const(string.Empty));
                                    return b.Clone(model);
                                }),
                                b.MakeAction((SyntaxBuilder b, Var<Model> model, Var<Html.Error> error) =>
                                {
                                    return b.MakeStateWithEffects(
                                        model,
                                        b => b.Alert(b.Get(error, x => x.message)));
                                })));
                    }));
                },
                b.Text("Post")));
    }
}
