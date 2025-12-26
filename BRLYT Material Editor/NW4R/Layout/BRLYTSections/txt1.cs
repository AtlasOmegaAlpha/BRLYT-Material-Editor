using NW4R.Layout.BRLYTSections.Common;
using System.Numerics;
using System.Text;

namespace NW4R.Layout.BRLYTSections
{
    public class txt1 : BRLYTSection<txt1Entry>
    {
        public txt1(EndianReader reader, string magic) : base(reader, magic) { }
        public txt1(string magic) : base(magic) { }
    }

    public class txt1Entry : IBRLYTSectionEntry
    {
        public CommonPane Pane { get; }
        public ushort StringSize { get; }
        public ushort MaxStringSize { get; }
        public ushort MaterialId { get; }
        public ushort FontId { get; }
        public byte StringOrigin { get; }
        public byte LineAlignment { get; }
        public byte[] TopColor { get; }
        public byte[] BottomColor { get; }
        public Vector2 FontSize { get; }
        public float CharacterSize { get; }
        public float LineSize { get; }
        public string Text { get; }

        public txt1Entry(EndianReader reader)
        {
            Pane = new CommonPane(reader);
            StringSize = reader.ReadUInt16();
            MaxStringSize = reader.ReadUInt16();
            MaterialId = reader.ReadUInt16();
            FontId = reader.ReadUInt16();
            StringOrigin = reader.ReadByte();
            LineAlignment = reader.ReadByte();
            reader.Position += 6;
            TopColor = reader.ReadBytes(4);
            BottomColor = reader.ReadBytes(4);
            FontSize = reader.ReadVector2();
            CharacterSize = reader.ReadFloat();
            LineSize = reader.ReadFloat();
            Text = reader.ReadStringNT(Encoding.BigEndianUnicode);
        }

        public void Write(EndianWriter writer)
        {
            Pane.Write(writer);
            writer.WriteUInt16(StringSize);
            writer.WriteUInt16(MaxStringSize);
            writer.WriteUInt16(MaterialId);
            writer.WriteUInt16(FontId);
            writer.WriteByte(StringOrigin);
            writer.WriteByte(LineAlignment);
            writer.Position += 2;
            writer.WriteUInt32(0x74);
            writer.WriteBytes(TopColor);
            writer.WriteBytes(BottomColor);
            writer.WriteVector2(FontSize);
            writer.WriteFloat(CharacterSize);
            writer.WriteFloat(LineSize);
            writer.WriteStringNT(Text, Encoding.BigEndianUnicode);
        }
    }
}
