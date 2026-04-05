using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;

namespace SpartanSurvivors.Tool.Documents
{
    public class Document<T> where T : new()
    {
        private Document(string fullPath, T content)
        {
            FullPath = fullPath;
            Content = content;
            IsSaved = true;
        }

        public string FullPath { get; private set; }
        public bool IsNew => string.IsNullOrEmpty(FullPath);
        public bool IsSaved { get; set; }
        public T Content { get; }

        public string Directory => Path.GetDirectoryName(FullPath);
        public string GetRelativePath(string path) => Catel.IO.Path.GetRelativePath(path, Directory);
        public string GetFullPath(string path) => Path.Combine(Directory, path);

        public static Document<T> New() => new Document<T>(null, new T());

        public void Save(Func<Document<T>, T> getContent) => Save(FullPath, getContent);

        public void Save(string fullPath, Func<Document<T>, T> getContent, bool minimize = false)
        {
            var oldFullPath = FullPath;

            try
            {
                FullPath = fullPath;

                using var fs = new FileStream(fullPath, FileMode.Create);
                var serializer = new DataContractSerializer(typeof(T));
                var settings = new XmlWriterSettings
                {
                    Indent = !minimize, // Set to true for human-readable formatting
                    Encoding = Encoding.UTF8 // Specify the encoding (e.g., UTF-8)
                };

                var content = getContent(this);

                using (var writer = XmlWriter.Create(fs, settings))
                {
                    serializer.WriteObject(writer, content);
                }

                IsSaved = true;
            }
            catch
            {
                FullPath = oldFullPath;
                throw;
            }
        }

        public static Document<T> Load(string fullPath)
        {
            try
            {
                using var fs = new FileStream(fullPath, FileMode.Open);
                var serializer = new DataContractSerializer(typeof(T));

                T instance = (T)serializer.ReadObject(fs);

                return new Document<T>(fullPath, instance);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
