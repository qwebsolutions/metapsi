using Metapsi.Html;
using Metapsi.Hyperapp;
using Metapsi.Syntax;
using Metapsi.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Metapsi.Samples;

public static class Controls
{
    public static Var<IVNode> MessageList(
        this ILayoutBuilder b,
        Var<List<SharedApp.Message>> messages,
        string noMessage)
    {
        return b.If(
                b.Get(messages, x => x.Any()),
                b => b.HtmlUl(
                    b =>
                    {
                        b.AddClass(Stylesheet.Messages);
                    },
                    b.Map(
                        messages,
                        (b, message) =>
                        {
                            //b.Log(b.Get(message, x => x.PostedAt));
                            return b.HtmlLi(
                                b.HtmlSpan(
                                    b =>
                                    {
                                        b.AddClass(Stylesheet.MessageTime);
                                    },
                                    b.Either(
                                        b => b.HtmlDiv(
                                                b =>
                                                {
                                                    b.AddClass(Stylesheet.SkeletonClass);
                                                },
                                                b.Text("---")),
                                        b => b.Text(b.FormatTimestamp(b.Get(message, x => x.PostedAt))))),
                                b.HtmlSpan(b.Text(b.Get(message, x => x.Text))));
                        })),
                b => b.HtmlDiv(
                    b =>
                    {
                        b.AddClass(Stylesheet.EmptyState);
                    },
                    b.Text(noMessage)));
    }
}

public class SharedApp : SharedApp<SharedApp.Model>
{
    public class Model
    {
        public string PostUrl { get; set; }
        public string DraftMessage { get; set; } = "";
        public List<Message> Messages { get; set; } = new List<Message>();
    }

    public class Message
    {
        public string UserName { get; set; }
        public string Text { get; set; } = "";
        public string PostedAt { get; set; } = "";
    }

    public class PostMessageRequest
    {
        public string Text { get; set; } = string.Empty;
    }

    // You can write cross-framework implementations if they are based on abstract services
    public static async Task PostMessage(
        PostMessageRequest postMessageRequest,
        CfHttpResponse httpResponse,
        IUserService userService,
        IMessagesRepository messagesRepository,
        Metapsi.IJsonSerializer jsonSerializer)
    {
        var user = await userService.GetUser();
        if (user == null)
        {
            await httpResponse.SetStatusCode(403);
            return;
        }

        await messagesRepository.SaveMessage(new IMessagesRepository.Message()
        {
            Content = postMessageRequest.Text,
            Id = Guid.NewGuid().ToString(),
            Timestamp = DateTime.UtcNow,
            UserId = user.UserId
        });
        var userMessages = await messagesRepository.LoadMessages(user.UserId);
        await httpResponse.WriteJsonResponse(
            new PostMessageResponse()
            {
                Messages = SharedAppExtensions.ToDisplayMessages(userMessages, userId =>
                {
                    if (userId != user.UserId)
                    {
                        throw new Exception("Invalid user id");
                    }
                    return user.UserName;
                })
            },
            jsonSerializer);
    }

    public class PostMessageResponse
    {
        public List<Message> Messages { get; set; } = new List<Message>();
    }

    public override Var<IVNode> Layout(
        ILayoutBuilder b,
        Var<Model> model)
    {
        return b.HtmlDiv(
            b =>
            {
                b.AddClass(Stylesheet.Panel);
                b.AddClass(Stylesheet.MessageBoard);
            },
            b.Optional(
                b.Get(model, x => x.Messages.Any()),
                b => b.HtmlUl(
                    b =>
                    {
                        b.AddClass(Stylesheet.Messages);
                    },
                    b.Map(
                        b.Get(model, x => x.Messages),
                        (b, message) =>
                        {
                            //b.Log(b.Get(message, x => x.PostedAt));
                            return b.HtmlLi(
                                b.HtmlSpan(
                                    b =>
                                    {
                                        b.AddClass(Stylesheet.MessageTime);
                                    },
                                    b.Either(
                                        b => b.HtmlDiv(
                                                b =>
                                                {
                                                    b.AddClass(Stylesheet.SkeletonClass);
                                                },
                                                b.Text("---")),
                                        b => b.Text(b.FormatTimestamp(b.Get(message, x => x.PostedAt))))),
                                b.HtmlSpan(b.Text(b.Get(message, x => x.Text))));
                        }))),
            b.Optional(
                b.Not(b.Get(model, x => x.Messages.Any())),
                b => b.HtmlDiv(
                    b =>
                    {
                        b.AddClass(Stylesheet.EmptyState);
                    },
                    b.Text("No messages yet. Write the first one below."))),
            b.HtmlTextarea(
                b =>
                {
                    b.AddClass(Stylesheet.Input);
                    b.SetAttribute("rows", "2");
                    b.Either(b => { }, b =>
                    {
                        b.BindTo(model, x => x.DraftMessage);
                    });
                }),
            b.HtmlButton(
                b =>
                {
                    b.AddClass(Stylesheet.Button);
                    b.SetDisabled(b.Not(b.HasValue(b.Get(model, x => x.DraftMessage))));
                    b.ClientOnly(
                        b =>
                        {
                            b.OnClickAction(b.MakeAction((SyntaxBuilder b, Var<Model> model) =>
                            {
                                return b.MakeStateWithEffects(
                                    b.Clone(model),
                                    b.PostJsonEffect(
                                        b.Get(model, x => x.PostUrl),
                                        b.NewObj<PostMessageRequest>(
                                            b =>
                                            {
                                                b.Set(x => x.Text, b.Get(model, x => x.DraftMessage));
                                            }),
                                        b.MakeAction((SyntaxBuilder b, Var<Model> model, Var<PostMessageResponse> response) =>
                                        {
                                            b.Set(model, x => x.Messages, b.Get(response, x => x.Messages));
                                            b.Set(model, x => x.DraftMessage, b.Const(string.Empty));
                                            return b.Clone(model);
                                        }),
                                        b.MakeAction((SyntaxBuilder b, Var<Model> model, Var<Html.Error> error) =>
                                        {
                                            return b.MakeStateWithEffects(
                                                model,
                                                b => b.Alert(b.Get(error, x => x.message)));
                                        })));
                            }));
                        });
                },
                b.Text("Post message")));
    }
}

public static class SharedAppExtensions
{

    public static List<SharedApp.Message> ToDisplayMessages(IEnumerable<IMessagesRepository.Message> messages, Func<string, string> getUserName)
    {
        return messages.Select(x => new SharedApp.Message()
        {
            PostedAt = x.Timestamp.ToString("O"),
            Text = x.Content,
            UserName = getUserName(x.UserId)
        }).ToList();
    }

    public static Var<string> FormatTimestamp(this ISyntaxBuilder b, Var<string> isoTimestamp)
    {
        var date = b.Construct(b.GetClass<object>("Date"), isoTimestamp);
        var dateTimeFormat = b.NewIntlDateTimeFormat(
            b.Get(b.Window(), x => x.navigator.languages),
            b.NewObj<Intl.DateTimeFormatOptions>(b =>
            {
                b.Set(x => x.dateStyle, "medium");
                b.Set(x => x.timeStyle, "short");
            }));

        return b.On(dateTimeFormat, x => x.Call<string>("format", date));
    }
}
