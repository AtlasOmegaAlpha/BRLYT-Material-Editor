namespace NW4R.Layout.BRLYTSections
{
    public class pae1 : BRLYTSection<pae1Entry>
    {
        public pae1(EndianReader reader, string magic) : base(reader, magic) { }
        public pae1(string magic) : base(magic) { }
    }

    public class pae1Entry : IBRLYTSectionEntry
    {
        public pae1Entry(EndianReader reader) { }

        public void Write(EndianWriter writer) { }
    }
}
