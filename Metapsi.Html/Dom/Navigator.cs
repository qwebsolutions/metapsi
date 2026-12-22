using System.Collections.Generic;

namespace Metapsi.Html;

/// <summary>
/// The Navigator interface represents the state and the identity of the user agent. It allows scripts to query it and to register themselves to carry on some activities.
/// </summary>
public interface Navigator
{
    /// <summary>
    /// The serviceWorker read-only property of the Navigator interface returns the ServiceWorkerContainer object for the associated document, which provides access to registration, removal, upgrade, and communication with the ServiceWorker.
    /// </summary>
    public ServiceWorkerContainer serviceWorker { get; }

    /// <summary>
    /// The Navigator.language read-only property returns a string representing the preferred language of the user, usually the language of the browser UI.
    /// </summary>
    public string language { get; }

    /// <summary>
    /// The Navigator.languages read-only property returns an array of strings representing the user's preferred languages, ordered by preference with the most preferred language first.
    /// </summary>
    public List<string> languages { get; }
}
