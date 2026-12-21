using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace ImageFilters.Core
{
    public sealed class Preferences
    {
        public int Border = 0;
        public int Workers = 0;
        public bool KeepAlpha = true;
        public int Format = 0;
        public int JpegQuality = 94;
        public int InitialFilter = 4;
        public bool OpenDemo = true;
        public bool AutoApply = true;
        public bool ShowTime = true;

        public static Preferences Load(string path)
        {
            if (!File.Exists(path))
                return new Preferences();

            var options = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersInDocument = 16384
            };

            using (var reader = XmlReader.Create(path, options))
            {
                var serializer = new XmlSerializer(typeof(Preferences));
                var p = (Preferences)serializer.Deserialize(reader);
                if (p == null || p.Border < 0 || p.Border > 2 ||
                    p.Workers < 0 || p.Workers > 4 ||
                    p.Format < 0 || p.Format > 2 ||
                    p.JpegQuality < 1 || p.JpegQuality > 100 ||
                    p.InitialFilter < 0 || p.InitialFilter >= Kernel.Names.Length)
                {
                    throw new FormatException("Некорректные настройки.");
                }
                return p;
            }
        }

        public void Save(string path)
        {
            var serializer = new XmlSerializer(typeof(Preferences));
            Storage.Write(path, stream => serializer.Serialize(stream, this));
        }
    }
}
