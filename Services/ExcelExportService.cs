using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml;

namespace VisionViewers.Services
{
    /// <summary>Writes a small, dependency-free .xlsx workbook with one worksheet.</summary>
    public static class ExcelExportService
    {
        public static void Write(string path, IList<string> headers, IList<IList<string>> rows)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("A file path is required.", nameof(path));
            if (headers == null) throw new ArgumentNullException(nameof(headers));
            if (rows == null) throw new ArgumentNullException(nameof(rows));
            if (headers.Count == 0) throw new ArgumentException("At least one column is required.", nameof(headers));

            using (var file = new FileStream(path, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
            using (var archive = new ZipArchive(file, ZipArchiveMode.Create))
            {
                WriteEntry(archive, "[Content_Types].xml", writer =>
                {
                    writer.WriteStartElement("Types", "http://schemas.openxmlformats.org/package/2006/content-types");
                    WriteDefault(writer, "rels", "application/vnd.openxmlformats-package.relationships+xml");
                    WriteDefault(writer, "xml", "application/xml");
                    WriteOverride(writer, "/xl/workbook.xml", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml");
                    WriteOverride(writer, "/xl/worksheets/sheet1.xml", "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml");
                    writer.WriteEndElement();
                });
                WriteEntry(archive, "_rels/.rels", writer =>
                {
                    writer.WriteStartElement("Relationships", "http://schemas.openxmlformats.org/package/2006/relationships");
                    WriteRelationship(writer, "rId1", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument", "xl/workbook.xml");
                    writer.WriteEndElement();
                });
                WriteEntry(archive, "xl/workbook.xml", writer =>
                {
                    writer.WriteStartElement("workbook", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
                    writer.WriteAttributeString("xmlns", "r", null, "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
                    writer.WriteStartElement("sheets");
                    writer.WriteStartElement("sheet");
                    writer.WriteAttributeString("name", "Lich su");
                    writer.WriteAttributeString("sheetId", "1");
                    writer.WriteAttributeString("r", "id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships", "rId1");
                    writer.WriteEndElement();
                    writer.WriteEndElement();
                    writer.WriteEndElement();
                });
                WriteEntry(archive, "xl/_rels/workbook.xml.rels", writer =>
                {
                    writer.WriteStartElement("Relationships", "http://schemas.openxmlformats.org/package/2006/relationships");
                    WriteRelationship(writer, "rId1", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet", "worksheets/sheet1.xml");
                    writer.WriteEndElement();
                });
                WriteEntry(archive, "xl/worksheets/sheet1.xml", writer => WriteWorksheet(writer, headers, rows));
            }
        }

        private static void WriteWorksheet(XmlWriter writer, IList<string> headers, IList<IList<string>> rows)
        {
            writer.WriteStartElement("worksheet", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
            writer.WriteStartElement("sheetViews");
            writer.WriteStartElement("sheetView");
            writer.WriteAttributeString("workbookViewId", "0");
            writer.WriteEndElement();
            writer.WriteEndElement();
            writer.WriteStartElement("sheetFormatPr");
            writer.WriteAttributeString("defaultRowHeight", "15");
            writer.WriteEndElement();
            writer.WriteStartElement("sheetData");
            WriteRow(writer, 1, headers);
            for (var i = 0; i < rows.Count; i++) WriteRow(writer, i + 2, rows[i] ?? new List<string>());
            writer.WriteEndElement();
            writer.WriteEndElement();
        }

        private static void WriteRow(XmlWriter writer, int rowNumber, IList<string> values)
        {
            writer.WriteStartElement("row");
            writer.WriteAttributeString("r", rowNumber.ToString(System.Globalization.CultureInfo.InvariantCulture));
            for (var column = 0; column < values.Count; column++)
            {
                writer.WriteStartElement("c");
                writer.WriteAttributeString("r", ColumnName(column + 1) + rowNumber.ToString(System.Globalization.CultureInfo.InvariantCulture));
                writer.WriteAttributeString("t", "inlineStr");
                writer.WriteStartElement("is");
                writer.WriteStartElement("t");
                writer.WriteAttributeString("xml", "space", "http://www.w3.org/XML/1998/namespace", "preserve");
                writer.WriteString(values[column] ?? string.Empty);
                writer.WriteEndElement();
                writer.WriteEndElement();
                writer.WriteEndElement();
            }
            writer.WriteEndElement();
        }

        private static string ColumnName(int column)
        {
            var name = string.Empty;
            while (column > 0)
            {
                column--;
                name = (char)('A' + column % 26) + name;
                column /= 26;
            }
            return name;
        }

        private static void WriteDefault(XmlWriter writer, string extension, string contentType)
        {
            writer.WriteStartElement("Default");
            writer.WriteAttributeString("Extension", extension);
            writer.WriteAttributeString("ContentType", contentType);
            writer.WriteEndElement();
        }

        private static void WriteOverride(XmlWriter writer, string name, string contentType)
        {
            writer.WriteStartElement("Override");
            writer.WriteAttributeString("PartName", name);
            writer.WriteAttributeString("ContentType", contentType);
            writer.WriteEndElement();
        }

        private static void WriteRelationship(XmlWriter writer, string id, string type, string target)
        {
            writer.WriteStartElement("Relationship");
            writer.WriteAttributeString("Id", id);
            writer.WriteAttributeString("Type", type);
            writer.WriteAttributeString("Target", target);
            writer.WriteEndElement();
        }

        private static void WriteEntry(ZipArchive archive, string name, Action<XmlWriter> writeXml)
        {
            var entry = archive.CreateEntry(name, CompressionLevel.Optimal);
            using (var stream = entry.Open())
            using (var writer = XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = false, CloseOutput = false }))
                writeXml(writer);
        }
    }
}
