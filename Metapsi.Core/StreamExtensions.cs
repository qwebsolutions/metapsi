using System.IO;
using System.Threading.Tasks;

namespace Metapsi;

public static class StreamExtensions
{
    public static async Task WriteStringAsync(this Stream stream, string content)
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes(content);
        await stream.WriteAsync(bytes, 0, bytes.Length);
        await stream.FlushAsync();
    }
}
