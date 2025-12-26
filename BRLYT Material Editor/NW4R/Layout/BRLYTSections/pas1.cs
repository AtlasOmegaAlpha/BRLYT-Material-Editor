namespace NW4R.Layout.BRLYTSections
{
    public class pas1 : BRLYTSection<pas1Entry>
    {
        public pas1(EndianReader reader, string magic) : base(reader, magic) { }
        public pas1(string magic) : base(magic) { }
    }

    public class pas1Entry : IBRLYTSectionEntry
    {
        public pas1Entry(EndianReader reader) { }

        public void Write(EndianWriter writer) { }
    }
}
