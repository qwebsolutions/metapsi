using Metapsi.Html;
using Metapsi.Hyperapp;
using Metapsi.Syntax;
using Metapsi.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static IUserService;

namespace Metapsi.Samples;

public static class ClientSideOnlyArea
{
    public class Model
    {
        public string PostUrl { get; set; }
        public string Message { get; set; } = "";
        public List<Note> Notes { get; set; } = new List<Note>();
    }

    public class Note
    {
        public string UserName { get; set; }
        public string Text { get; set; } = "";
        public string TakenAt { get; set; } = "";
    }

    public class PostNoteRequest
    {
        public string Note { get; set; } = string.Empty;
    }

    // You can write cross-framework implementations if they are based on abstract services
    public static async Task PostNote(
        PostNoteRequest postNoteRequest,
        CfHttpResponse httpResponse,
        IUserService userService,
        INotesRepository notesService,
        Metapsi.IJsonSerializer jsonSerializer)
    {
        var user = await userService.GetUser();
        if (user == null)
        {
            await httpResponse.SetStatusCode(403);
            return;
        }

        await notesService.SaveNote(new INotesRepository.Note()
        {
            Content = postNoteRequest.Note,
            Id = Guid.NewGuid().ToString(),
            Timestamp = DateTime.UtcNow,
            UserId = user.UserId
        });
        var userNotes = await notesService.LoadNotes(user.UserId);
        await httpResponse.WriteJsonResponse(
            new ClientSideOnlyArea.PostNoteResponse()
            {
                Notes = ToDisplayNotes(userNotes, userId =>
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

    public class PostNoteResponse
    {
        public List<Note> Notes { get; set; } = new List<Note>();
    }

    public static Var<IVNode> ClientSideView(this LayoutBuilder b, Var<Model> model)
    {
        return b.HtmlDiv(
            b =>
            {
                b.AddClass(Stylesheet.Panel);
                b.AddClass(Stylesheet.NoteTaker);
            },
            b.HtmlUl(
                b =>
                {
                    b.AddClass(Stylesheet.Notes);
                },
                b.Map(
                    b.Get(model, x => x.Notes),
                    (b, note) => b.HtmlLi(
                        b.HtmlSpan(
                            b =>
                            {
                                b.AddClass(Stylesheet.NoteTime);
                            },
                            b.Text(b.FormatTimestamp(b.Get(note, x => x.TakenAt)))),
                        b.HtmlSpan(b.Text(b.Get(note, x => x.Text)))))),
            b.HtmlTextarea(
                b =>
                {
                    b.AddClass(Stylesheet.Input);
                    b.SetAttribute("rows", "2");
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
                                b.NewObj<PostNoteRequest>(
                                    b=>
                                    {
                                        b.Set(x => x.Note, b.Get(model, x => x.Message));
                                    }),
                                b.MakeAction((SyntaxBuilder b, Var<Model> model, Var<PostNoteResponse> response) =>
                                {
                                    b.Set(model, x => x.Notes, b.Get(response, x => x.Notes));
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
                b.Text("Post message")));
    }

    public static List<Note> ToDisplayNotes(IEnumerable<INotesRepository.Note> notes, Func<string, string> getUserName)
    {
        return notes.Select(x => new ClientSideOnlyArea.Note()
        {
            TakenAt = x.Timestamp.ToString("O"),
            Text = x.Content,
            UserName = getUserName(x.UserId)
        }).ToList();
    }

    public static Var<string> FormatTimestamp(this SyntaxBuilder b, Var<string> isoTimestamp)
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
