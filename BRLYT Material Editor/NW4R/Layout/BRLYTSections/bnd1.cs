using NW4R.Layout.BRLYTSections.Common;

namespace NW4R.Layout.BRLYTSections
{
    public class bnd1 : BRLYTSection<bnd1Entry>
    {
        public bnd1(EndianReader reader, string magic) : base(reader, magic) { }
        public bnd1(string magic) : base(magic) { }
    }

    public class bnd1Entry : IBRLYTSectionEntry
    {
        public CommonPane Pane { get; }

        public bnd1Entry(EndianReader reader)
        {
            Pane = new CommonPane(reader);
        }

        public void Write(EndianWriter writer)
        {
            Pane.Write(writer);
        }
    }
}
