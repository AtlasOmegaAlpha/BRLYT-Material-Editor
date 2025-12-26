using NW4R.Layout.BRLYTSections;
using System;
using System.Collections.Generic;
using System.Diagnostics.PerformanceData;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace NW4R.Layout
{
    public class BRLYT
    {
        public BRLYTHeader Header { get; private set; }
        public List<IBRLYTSection> Sections { get; private set; }
        public List<BRLYTMaterial> Materials { get; private set; }
        public int NrUserDataSections { get; private set; }

        public void Read(EndianReader reader)
        {
            Header = new BRLYTHeader();
            Header.Read(reader);

            Sections = new List<IBRLYTSection>();
            Materials = new List<BRLYTMaterial>();
            reader.Position = Header.HeaderSize;
            for (int i = 0; i < Header.NrSections; i++)
            {
                IBRLYTSection? section = ReadSection(reader);
                if (section == null)
                    continue;

                if (section is usd1)
                {
                    NrUserDataSections++;
                    i--; // Lol Nintendo
                }

                Sections.Add(section);
            }

            reader.Close();
        }

        IBRLYTSection? ReadSection(EndianReader reader)
        {
            while (reader.Position % 4 != 0)
                reader.Position++;

            uint sectionPos = (uint)reader.Position;
            string magic = reader.ReadString(4);
            string fullType = $"NW4R.Layout.BRLYTSections.{magic}";
            Type? sectionType = Type.GetType(fullType);
            if (sectionType == null)
                throw new Exception("Unknown section magic: " + magic);

            object? instance = Activator.CreateInstance(sectionType, reader, magic);
            if (instance is not IBRLYTSection section)
                throw new Exception("Unknown section magic: " + magic);

            if (instance is mat1)
            {
                foreach (BRLYTMaterial material in ((mat1)instance).Entry.Materials)
                {
                    Materials.Add(material);
                }
            }

            reader.Position = sectionPos + ((IBRLYTSection)instance).SectionSize;

            return section;
        }

        public void Write(EndianWriter writer)
        {
            Header.Write(writer, (ushort)(Sections.Count - NrUserDataSections));
            foreach (IBRLYTSection section in Sections)
            {
                section.Write(writer);
            }

            uint fileSize = (uint)writer.Position;
            writer.Position = 8;
            writer.WriteUInt32(fileSize);
            writer.Close();
        }
    }
}
