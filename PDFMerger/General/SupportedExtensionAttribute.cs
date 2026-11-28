using System;
using System.Collections.Generic;
using System.Text;

namespace FileAssist.General
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public sealed class SupportedExtensionsAttribute(params string[] extensions) : Attribute
    {
        public IReadOnlyList<string> Extensions { get; } = extensions
            .Select(ext => ext.StartsWith('.') ? ext.ToLowerInvariant() : $".{ext.ToLowerInvariant()}")
            .ToArray();
    }
}
