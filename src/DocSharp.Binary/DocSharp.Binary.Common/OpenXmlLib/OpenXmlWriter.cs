using System;
using System.Text;
using System.Xml;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;

namespace DocSharp.Binary.OpenXmlLib
{
    public sealed class OpenXmlWriter : IDisposable
    {
        /// <summary>Hold the settings required in Open XML ZIP files.</summary>
        readonly static XmlWriterSettings xmlWriterSettings = new XmlWriterSettings
        {
            OmitXmlDeclaration = false,
            CloseOutput = false,
            Encoding = Encoding.UTF8,
            Indent = true,
            ConformanceLevel = ConformanceLevel.Document
        };

        /// <summary>Hold the XML writer to populate the current ZIP entry.</summary>
        XmlWriter xmlEntryWriter;

        /// <summary>Hold an optional file output stream, only populated if opened on a file.</summary>
        FileStream fileOutputStream;

        /// <summary>Holds the main ZIP output stream.</summary>
        ZipOutputStream zipOutputStream;

        /// <summary>Holds the open stream to write to <see cref="currentEntry"/></summary>
        Stream entryStream;


        public OpenXmlWriter()
        {
        }

        public void Dispose() => this.Close();

        public void Open(string fileName)
        {
            this.Close();
            this.fileOutputStream = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            this.zipOutputStream = new ZipOutputStream(this.fileOutputStream);
            this.zipOutputStream.SetLevel(9);     
        }

        public void Open(Stream output)
        {
            this.Close();
            // ZipOutputStream defaults to leaving the underlying stream open unless IsStreamOwner is set to true
            this.zipOutputStream = new ZipOutputStream(output);
            this.zipOutputStream.IsStreamOwner = false; // Equivalent to leaveOpen: true
            this.zipOutputStream.SetLevel(9);
        }

        public void Close()
        {
            // close streams
            if (this.xmlEntryWriter != null)
            {
                this.xmlEntryWriter.Close();
                this.xmlEntryWriter = null;
            }

            // In SharpZipLib, entryStream IS the zipOutputStream. 
            // Closing it here would prevent zipOutputStream.Finish() from working correctly.
            this.entryStream = null;

           if (this.zipOutputStream != null)
            {
                this.zipOutputStream.Finish();
                this.zipOutputStream.Close();
                
                this.zipOutputStream = null;
            }

            if (this.fileOutputStream != null)
            {
                this.fileOutputStream.Close();
                this.fileOutputStream.Dispose();
                this.fileOutputStream = null;
            }
        }

        public void AddPart(string fullName)
        {
            if (this.xmlEntryWriter != null)
            {
                this.xmlEntryWriter.Close();
                this.xmlEntryWriter = null;
            }

            // In SharpZipLib, entryStream IS the zipOutputStream. 
            // Closing it here would prevent zipOutputStream.Finish() from working correctly.  
            this.entryStream = null;

            // In SharpZipLib, calling PutNextEntry automatically closes the previous entry
            var entry = new ZipEntry(fullName.Replace('\\', '/'));
            this.zipOutputStream.PutNextEntry(entry);

            // We write directly to the main zip stream
            this.entryStream = this.zipOutputStream;
        }

        /// <summary>Get or create an XML writer for the current ZIP entry.</summary>
        XmlWriter XmlWriter =>
            this.xmlEntryWriter ?? (this.xmlEntryWriter = XmlWriter.Create(this.entryStream, xmlWriterSettings));

        public void WriteRawBytes(byte[] buffer, int index, int count) =>
            this.entryStream.Write(buffer, index, count);

        public void Write(Stream stream)
        {
            const int blockSize = 4096;
            var buffer = new byte[blockSize];
            int bytesRead;
            while ((bytesRead = stream.Read(buffer, 0, blockSize)) > 0)
                this.entryStream.Write(buffer, 0, bytesRead);
        }

        public void WriteStartElement(string prefix, string localName, string ns) =>
            this.XmlWriter.WriteStartElement(prefix, localName, ns);

        public void WriteStartElement(string localName, string ns) =>
            this.XmlWriter.WriteStartElement(localName, ns);

        public void WriteEndElement() =>
            this.XmlWriter.WriteEndElement();

        public void WriteStartAttribute(string prefix, string localName, string ns) =>
            this.XmlWriter.WriteStartAttribute(prefix, localName, ns);

        public void WriteAttributeValue(string prefix, string localName, string ns, string value) =>
            this.XmlWriter.WriteAttributeString(prefix, localName, ns, value);

        public void WriteAttributeString(string localName, string value) =>
            this.XmlWriter.WriteAttributeString(localName, value);

        public void WriteEndAttribute() =>
            this.XmlWriter.WriteEndAttribute();

        public void WriteString(string text) =>
            this.XmlWriter.WriteString(text);

        public void WriteFullEndElement() =>
            this.XmlWriter.WriteFullEndElement();

        public void WriteCData(string s) =>
            this.XmlWriter.WriteCData(s);

        public void WriteComment(string s) =>
            this.XmlWriter.WriteComment(s);

        public void WriteProcessingInstruction(string name, string text) =>
            this.XmlWriter.WriteProcessingInstruction(name, text);

        public void WriteEntityRef(string name) =>
            this.XmlWriter.WriteEntityRef(name);

        public void WriteCharEntity(char c) =>
            this.XmlWriter.WriteCharEntity(c);

        public void WriteWhitespace(string s) =>
            this.XmlWriter.WriteWhitespace(s);

        public void WriteSurrogateCharEntity(char lowChar, char highChar) =>
            this.XmlWriter.WriteSurrogateCharEntity(lowChar, highChar);

        public void WriteChars(char[] buffer, int index, int count) =>
            this.XmlWriter.WriteChars(buffer, index, count);

        public void WriteRaw(char[] buffer, int index, int count) =>
            this.XmlWriter.WriteRaw(buffer, index, count);

        public void WriteRaw(string data) =>
            this.XmlWriter.WriteRaw(data);

        public void WriteBase64(byte[] buffer, int index, int count) =>
            this.XmlWriter.WriteBase64(buffer, index, count);

        public WriteState WriteState =>
            this.XmlWriter.WriteState;

        public void Flush() =>
            this.XmlWriter.Flush();

        public string LookupPrefix(string ns) =>
            this.XmlWriter.LookupPrefix(ns);

        public void WriteDocType(string name, string pubid, string sysid, string subset) =>
            throw new NotImplementedException();

        public void WriteEndDocument() =>
            this.XmlWriter.WriteEndDocument();

        public void WriteStartDocument(bool standalone) =>
            this.XmlWriter.WriteStartDocument(standalone);

        public void WriteStartDocument() =>
            this.XmlWriter.WriteStartDocument();
    }
}
