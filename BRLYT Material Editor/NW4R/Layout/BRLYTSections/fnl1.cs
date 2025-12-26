namespace NW4R.Layout.BRLYTSections
{
    public class fnl1 : BRLYTSection<fnl1Entry>
    {
        public fnl1(EndianReader reader, string magic) : base(reader, magic) { }
        public fnl1(string magic) : base(magic) { }
    }

    public class fnl1Entry : IBRLYTSectionEntry
    {
        public List<string> FontNames { get; }

        public fnl1Entry(EndianReader reader)
        {
            ushort nrFonts = reader.ReadUInt16();
            reader.Position += 2;
            uint fontNameOffsetsPos = (uint)reader.Position;
            FontNames = new List<string>();
            for (ushort i = 0; i < nrFonts; i++)
            {
                uint fontOffset = reader.ReadUInt32();
                uint nextOffset = (uint)reader.Position + 4;
                reader.Position = fontNameOffsetsPos + fontOffset;
                FontNames.Add(reader.ReadStringNT());

                if (i < nrFonts - 1)
                    reader.Position = nextOffset;
            }
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteUInt16((ushort)FontNames.Count);
            writer.Position += 2;
            uint fontNameOffsetsPos = (uint)writer.Position;
            uint currentFontNamePos = (uint)FontNames.Count * 8;
            writer.Position += currentFontNamePos;
            for (ushort i = 0; i < FontNames.Count; i++)
            {
                writer.WriteStringNT(FontNames[i]);
                uint nextFontNamePos = (uint)writer.Position;
                writer.Position = fontNameOffsetsPos + (i * 8);
                writer.WriteUInt32(currentFontNamePos);
                currentFontNamePos += (uint)(FontNames[i].Length + 1);
                writer.Position = nextFontNamePos;
            }
        }
    }
}
