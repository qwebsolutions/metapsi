using System;
using System.Collections.Generic;

namespace Metapsi;

public interface IJsonSerializer
{
    /// <summary>
    /// Writes case-sensitive, drops nulls
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    string ToLiteral(object obj);

    /// <summary>
    /// Writes case-sensitive, keeps nulls
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    string ToJson(object obj);

    /// <summary>
    /// Reads matching the server-side casing
    /// </summary>
    /// <param name="type"></param>
    /// <param name="json"></param>
    /// <returns></returns>
    object FromJson(Type type, string json);
}

public static class JsonSerializerExtensions
{
    public static T FromJson<T>(this IJsonSerializer serializer, string json)
    {
        var value = serializer.FromJson(typeof(T), json);
        return value == null ? default : (T)value;
    }
}

public interface IHasher
{
    string Hash(byte[] content);
    //public static string Hash(string content)
    //{
    //    var hash = System.IO.Hashing.XxHash32.HashToUInt32(System.Text.Encoding.UTF8.GetBytes(content)).ToString();
    //    return hash;
    //}
}

public static class HashExtensions
{
    public static string Hash(this IHasher hasher, string content)
    {
        return hasher.Hash(System.Text.Encoding.UTF8.GetBytes(content));
    }
}