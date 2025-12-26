using NW4R.Layout.BRLYTSections.Common;

namespace NW4R.Layout.BRLYTSections
{
    public class pan1 : BRLYTSection<pan1Entry>
    {
        public pan1(EndianReader reader, string magic) : base(reader, magic) { }
        public pan1(string magic) : base(magic) { }
    }

    public class pan1Entry : IBRLYTSectionEntry
    {
        public CommonPane Pane { get; }

        public pan1Entry(EndianReader reader)
        {
            Pane = new CommonPane(reader);
        }

        public void Write(EndianWriter writer)
        {
            Pane.Write(writer);
        }
    }
}
