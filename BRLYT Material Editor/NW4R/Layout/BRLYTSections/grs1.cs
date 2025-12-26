namespace NW4R.Layout.BRLYTSections
{
    public class grs1 : BRLYTSection<grs1Entry>
    {
        public grs1(EndianReader reader, string magic) : base(reader, magic) { }
        public grs1(string magic) : base(magic) { }
    }

    public class grs1Entry : IBRLYTSectionEntry
    {
        public grs1Entry(EndianReader reader) { }

        public void Write(EndianWriter writer) { }
    }
}
