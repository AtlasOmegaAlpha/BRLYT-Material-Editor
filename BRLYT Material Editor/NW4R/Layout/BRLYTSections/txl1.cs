namespace NW4R.Layout.BRLYTSections
{
    public class txl1 : BRLYTSection<txl1Entry>
    {
        public txl1(EndianReader reader, string magic) : base(reader, magic) { }
        public txl1(string magic) : base(magic) { }
    }

    public class txl1Entry : IBRLYTSectionEntry
    {
        public List<string> TextureNames { get; }

        public txl1Entry(EndianReader reader)
        {
            ushort nrTextures = reader.ReadUInt16();
            reader.Position += 2;
            uint textureNameOffsetsPos = (uint)reader.Position;
            TextureNames = new List<string>();
            for (ushort i = 0; i < nrTextures; i++)
            {
                uint textureOffset = reader.ReadUInt32();
                uint nextOffset = (uint)reader.Position + 4;
                reader.Position = textureNameOffsetsPos + textureOffset;
                TextureNames.Add(reader.ReadStringNT());

                if (i < nrTextures - 1)
                    reader.Position = nextOffset;
            }
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteUInt16((ushort)TextureNames.Count);
            writer.Position += 2;
            uint textureNameOffsetsPos = (uint)writer.Position;
            uint currentTextureNamePos = (uint)TextureNames.Count * 8;
            writer.Position += currentTextureNamePos;
            for (ushort i = 0; i < TextureNames.Count; i++)
            {
                writer.WriteStringNT(TextureNames[i]);
                uint nextTextureNamePos = (uint)writer.Position;
                writer.Position = textureNameOffsetsPos + (i * 8);
                writer.WriteUInt32(currentTextureNamePos);
                currentTextureNamePos += (uint)(TextureNames[i].Length + 1);
                writer.Position = nextTextureNamePos;
            }
        }
    }
}
