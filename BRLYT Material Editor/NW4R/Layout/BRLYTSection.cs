namespace NW4R.Layout
{
    public interface IBRLYTSection
    {
        string SectionMagic { get; }
        uint SectionSize { get; }
        IBRLYTSectionEntry Entry { get; }

        void Write(EndianWriter writer);
    }

    public interface IBRLYTSectionEntry
    {
        void Write(EndianWriter writer);
    }

    public abstract class BRLYTSection : IBRLYTSection
    {
        public string SectionMagic { get; protected set; }
        public uint SectionSize { get; protected set; }
        public IBRLYTSectionEntry Entry { get; protected set; }

        protected BRLYTSection(EndianReader reader, string magic)
        {
            SectionMagic = magic;
            SectionSize = reader.ReadUInt32();
        }

        protected BRLYTSection(string magic)
        {
            SectionMagic = magic;
            SectionSize = 0;
        }

        protected abstract IBRLYTSectionEntry ReadEntry(EndianReader reader);

        public virtual void Write(EndianWriter writer)
        {
            uint sectionPos = (uint)writer.Position;
            writer.WriteString(SectionMagic);
            uint sectionSizePos = (uint)writer.Position;
            writer.Position += 4;
            Entry.Write(writer);
            while (writer.Position % 4 != 0)
                writer.WriteByte(0);

            uint sectionEndPos = (uint)writer.Position;
            writer.Position = sectionSizePos;
            SectionSize = sectionEndPos - sectionPos;
            writer.WriteUInt32(SectionSize);
            writer.Position = sectionEndPos;
        }
    }

    public class BRLYTSection<TEntry> : BRLYTSection where TEntry : IBRLYTSectionEntry
    {
        public new TEntry Entry { get; private set; }

        public BRLYTSection(EndianReader reader, string magic) : base(reader, magic)
        {
            Entry = (TEntry)Activator.CreateInstance(typeof(TEntry), reader)!;
            base.Entry = Entry;
        }

        public BRLYTSection(string magic) : base(magic) { }

        protected override IBRLYTSectionEntry ReadEntry(EndianReader reader) => throw new NotImplementedException();

        public override void Write(EndianWriter writer)
        {
            base.Write(writer);
        }
    }
}
