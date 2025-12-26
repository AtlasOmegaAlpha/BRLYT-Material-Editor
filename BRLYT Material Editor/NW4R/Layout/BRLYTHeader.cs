using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NW4R.Layout
{
    public class BRLYTHeader
    {
        public string? Magic { get; private set; }
        public ushort BOM { get; private set; }
        public ushort Version { get; private set; }
        public uint BRLYTSize { get; private set; }
        public ushort HeaderSize { get; private set; }
        public ushort NrSections { get; private set; }

        public void Read(EndianReader reader)
        {
            Magic = reader.ReadString(4);
            if (Magic != "RLYT")
                throw new Exception("Invalid file: Magic = " + Magic);

            BOM = reader.ReadUInt16();
            if (BOM != 0xFEFF)
                throw new Exception("Invalid file: Byte Order Mark = " + BOM.ToString("X4"));

            Version = reader.ReadUInt16();
            BRLYTSize = reader.ReadUInt32();
            HeaderSize = reader.ReadUInt16();
            NrSections = reader.ReadUInt16(); 
        }

        public void Write(EndianWriter writer, ushort sectionCount)
        {
            writer.WriteString("RLYT");
            writer.WriteUInt16(0xFEFF);
            writer.WriteUInt16(Version);
            writer.WriteUInt32(0); // Will write later
            writer.WriteUInt16(0x10);
            writer.WriteUInt16(sectionCount);
        }
    }
}
