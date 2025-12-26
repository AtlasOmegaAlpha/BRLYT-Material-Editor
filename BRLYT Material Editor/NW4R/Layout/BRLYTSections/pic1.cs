using NW4R.Layout.BRLYTSections.Common;

namespace NW4R.Layout.BRLYTSections
{
    public class pic1 : BRLYTSection<pic1Entry>
    {
        public pic1(EndianReader reader, string magic) : base(reader, magic) { }
        public pic1(string magic) : base(magic) { }
    }

    public class pic1Entry : IBRLYTSectionEntry
    {
        public CommonPane Pane { get; }
        public PaneMaterialContent MaterialContent { get; }

        public pic1Entry(EndianReader reader)
        {
            Pane = new CommonPane(reader);
            MaterialContent = new PaneMaterialContent(reader);
        }

        public void Write(EndianWriter writer)
        {
            Pane.Write(writer);
            MaterialContent.Write(writer);
        }
    }
}
