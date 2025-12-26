namespace NW4R.Layout.BRLYTSections
{
    public class grp1 : BRLYTSection<grp1Entry>
    {
        public grp1(EndianReader reader, string magic) : base(reader, magic) { }
        public grp1(string magic) : base(magic) { }
    }

    public class grp1Entry : IBRLYTSectionEntry
    {
        public string Name { get; }
        public List<string> GroupEntries { get; }

        public grp1Entry(EndianReader reader)
        {
            Name = reader.ReadString(16).TrimEnd('\0');
            ushort nrEntries = reader.ReadUInt16();
            reader.Position += 2;
            GroupEntries = new List<string>();

            for (ushort i = 0; i < nrEntries; i++)
            {
                GroupEntries.Add(reader.ReadString(16).TrimEnd('\0'));
            }
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteString(Name);
            int nameRemainingBytes = Name.Length;
            while (nameRemainingBytes++ != 16)
                writer.WriteByte(0);

            writer.WriteUInt16((ushort)GroupEntries.Count);
            writer.WriteUInt16(0);

            foreach (string groupEntry in GroupEntries)
            {
                writer.WriteString(groupEntry);
                int groupEntryRemainingBytes = groupEntry.Length;
                while (groupEntryRemainingBytes++ != 16)
                    writer.WriteByte(0);
            }
        }
    }
}
