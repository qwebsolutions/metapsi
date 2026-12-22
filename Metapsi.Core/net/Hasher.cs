namespace Metapsi;

public class Hasher : IHasher
{
    public string Hash(byte[] content)
    {
        var hash = System.IO.Hashing.XxHash32.HashToUInt32(content).ToString();
        return hash;
    }
}