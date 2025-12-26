namespace NW4R.Layout.BRLYTSections
{
    public class gre1 : BRLYTSection<gre1Entry>
    {
        public gre1(EndianReader reader, string magic) : base(reader, magic) { }
        public gre1(string magic) : base(magic) { }
    }

    public class gre1Entry : IBRLYTSectionEntry
    {
        public gre1Entry(EndianReader reader) { }

        public void Write(EndianWriter writer) { }
    }
}
