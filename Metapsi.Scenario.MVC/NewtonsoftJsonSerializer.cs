using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Metapsi.Scenario.MVC
{
    public class NewtonsoftJsonSerializer : Metapsi.IJsonSerializer
    {
        private class PropertiesOnlyContractResolver : DefaultContractResolver
        {
            protected override List<MemberInfo> GetSerializableMembers(Type objectType)
            {
                return base.GetSerializableMembers(objectType).Where(x => x is PropertyInfo).ToList();
            }
        }

        private static readonly IContractResolver contractResolver = new PropertiesOnlyContractResolver();

        // JsonSerializer.Create, unlike JsonConvert, ignores the host's global JsonConvert.DefaultSettings (often camelCase)
        private static readonly JsonSerializer toLiteralSerializer = JsonSerializer.Create(new JsonSerializerSettings()
        {
            ContractResolver = contractResolver,
            NullValueHandling = NullValueHandling.Ignore,
            // The literal is embedded in an inline script, so <, > and & must be escaped
            StringEscapeHandling = StringEscapeHandling.EscapeHtml,
            DateFormatHandling = DateFormatHandling.IsoDateFormat,
            DateTimeZoneHandling = DateTimeZoneHandling.RoundtripKind,
            MaxDepth = 256,
            Formatting = Formatting.Indented
        });

        private static readonly JsonSerializer toJsonSerializer = JsonSerializer.Create(new JsonSerializerSettings()
        {
            ContractResolver = contractResolver,
            NullValueHandling = NullValueHandling.Include,
            StringEscapeHandling = StringEscapeHandling.EscapeHtml,
            DateFormatHandling = DateFormatHandling.IsoDateFormat,
            DateTimeZoneHandling = DateTimeZoneHandling.RoundtripKind,
            MaxDepth = 256,
            Formatting = Formatting.Indented
        });

        private static readonly JsonSerializer fromJsonSerializer = JsonSerializer.Create(new JsonSerializerSettings()
        {
            ContractResolver = contractResolver,
            // Keeps ISO date strings as they are when the target property is a string
            DateParseHandling = DateParseHandling.None,
            DateTimeZoneHandling = DateTimeZoneHandling.RoundtripKind,
            MaxDepth = 256
        });

        public string ToLiteral(object obj)
        {
            return Serialize(toLiteralSerializer, obj);
        }

        public string ToJson(object obj)
        {
            return Serialize(toJsonSerializer, obj);
        }

        public object FromJson(Type type, string json)
        {
            using (var stringReader = new StringReader(json))
            using (var jsonReader = new JsonTextReader(stringReader))
            {
                return fromJsonSerializer.Deserialize(jsonReader, type);
            }
        }

        private static string Serialize(JsonSerializer serializer, object obj)
        {
            using (var stringWriter = new StringWriter(CultureInfo.InvariantCulture))
            {
                serializer.Serialize(stringWriter, obj);
                return stringWriter.ToString();
            }
        }
    }
}
