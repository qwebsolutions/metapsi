namespace Metapsi;

public interface IStyleBuilder
{
    /// <summary>
    /// Adds a specific style
    /// </summary>
    /// <param name="property"></param>
    /// <param name="value"></param>
    public void AddStyle(string property, string value);
}
