namespace NW4R.Layout.BRLYTSections
{
    public class lyt1 : BRLYTSection<lyt1Entry>
    {
        public lyt1(EndianReader reader, string magic) : base(reader, magic) { }
        public lyt1(string magic) : base(magic) { }
    }

    public class lyt1Entry : IBRLYTSectionEntry
    {
        public byte IsCentered { get; }
        public float Width { get; }
        public float Height { get; }

        public lyt1Entry(EndianReader reader)
        {
            IsCentered = reader.ReadByte();
            reader.Position += 3;
            Width = reader.ReadFloat();
            Height = reader.ReadFloat();
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteByte(IsCentered);
            writer.Position += 3;
            writer.WriteFloat(Width);
            writer.WriteFloat(Height);
        }
    }
}
