using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;

namespace Metapsi
{

    public class EmbeddedFileReference
    {
        public EmbeddedFileReference(Assembly assembly, string logicalName)
        {
            this.Assembly = assembly;
            this.LogicalName = logicalName;
        }

        public Assembly Assembly { get; }
        public string LogicalName { get; }

        public async Task WriteAsync(Stream stream)
        {
            using var sourceStream = this.Assembly.GetManifestResourceStream(this.LogicalName);
            if (sourceStream == null)
            {
                throw new InvalidOperationException($"Embedded file not found: {this.LogicalName}");
            }
            await sourceStream.CopyToAsync(stream);
            await sourceStream.FlushAsync();
        }
    }
}