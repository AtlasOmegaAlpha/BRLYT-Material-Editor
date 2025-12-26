namespace NW4R.Layout.BRLYTSections
{
    public class usd1 : BRLYTSection<usd1Entry>
    {
        public usd1(EndianReader reader, string magic) : base(reader, magic) { }
        public usd1(string magic) : base(magic) { }
    }

    public class usd1Entry : IBRLYTSectionEntry
    {
        public List<UserDataEntry> UserDataEntries { get; }

        public usd1Entry(EndianReader reader)
        {
            UserDataEntries = new List<UserDataEntry>();
            ushort nrEntries = reader.ReadUInt16();
            reader.Position += 2;
            for (int i = 0; i < nrEntries; i++)
            {
                UserDataEntry entry = new UserDataEntry(reader, i >= nrEntries - 1);
                UserDataEntries.Add(entry);
            }
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteUInt16((ushort)UserDataEntries.Count);
            writer.Position += 2;
            List<Tuple<bool, List<object>>> intFloatObjects = new List<Tuple<bool, List<object>>>();
            List<string> strings = new List<string>();
            List<long> entryHeaderPositions = new List<long>();
            List<uint> dataOffsets = new List<uint>();
            List<uint> nameOffsets = new List<uint>();
            uint entriesStartPos = (uint)writer.Position;
            foreach (UserDataEntry entry in UserDataEntries)
            {
                entryHeaderPositions.Add(writer.Position);
                writer.Position += 0xC;

                if (entry.EntryType == 0)
                {
                    string entryObject = (string)entry.EntryObjects[0];
                    strings.Add((string)entry.EntryObjects[0]);
                }
                else
                    intFloatObjects.Add(Tuple.Create(entry.EntryType == 1, entry.EntryObjects));

                strings.Add(entry.Name);
            }

            int entryIndex = 0;
            int intFloatIndex = 0;
            foreach (UserDataEntry entry in UserDataEntries)
            {
                if (entry.EntryType == 0)
                {
                    dataOffsets.Add(0);
                    entryIndex++;
                    continue;
                }

                dataOffsets.Add((uint)(writer.Position - entriesStartPos - (0xC * entryIndex)));

                Tuple<bool, List<object>> obj = intFloatObjects[intFloatIndex++];
                List<object> objList = obj.Item2;
                if (obj.Item1)
                {
                    foreach (object i in objList)
                        writer.WriteInt32((int)i);
                }
                else
                {
                    foreach (object f in objList)
                        writer.WriteFloat((float)f);
                }

                entryIndex++;
            }

            int stringIndex = 0;
            foreach (UserDataEntry entry in UserDataEntries)
            {
                uint dataOffset = (uint)(writer.Position - entriesStartPos - (0xC * stringIndex));
                if (entry.EntryType == 0)
                {
                    writer.WriteStringNT((string)entry.EntryObjects[0]);
                    dataOffsets[stringIndex] = dataOffset;
                }

                nameOffsets.Add((uint)(writer.Position - entriesStartPos - (0xC * stringIndex)));
                writer.WriteStringNT(entry.Name);
                stringIndex++;
            }

            long endPosition = writer.Position;

            for (int i = 0; i < UserDataEntries.Count; i++)
            {
                UserDataEntry entry = UserDataEntries[i];
                writer.Position = entryHeaderPositions[i];

                writer.WriteUInt32(nameOffsets[i]);
                writer.WriteUInt32(dataOffsets[i]);

                ushort entrySize = entry.EntryType == 0 ? (ushort)((string)entry.EntryObjects[0]).Length : (ushort)entry.EntryObjects.Count;

                writer.WriteUInt16(entrySize);
                writer.WriteByte(entry.EntryType);
                writer.Position++;
            }

            writer.Position = endPosition;
        }
    }

    public class UserDataEntry
    {
        public string Name { get; }
        public byte EntryType { get; }
        public List<object> EntryObjects { get; }

        public UserDataEntry(EndianReader reader, bool isLastOne)
        {
            uint entryPos = (uint)reader.Position;
            uint nameOffset = reader.ReadUInt32();
            uint dataOffset = reader.ReadUInt32();
            ushort entrySize = reader.ReadUInt16();
            EntryType = reader.ReadByte();

            reader.Position = entryPos + nameOffset;
            Name = reader.ReadStringNT();
            reader.Position = entryPos + dataOffset;
            EntryObjects = new List<object>();
            switch (EntryType)
            {
                case 0: // String
                    EntryObjects.Add(reader.ReadString(entrySize));
                    break;

                case 1: // Int32
                    EntryObjects = reader.ReadInt32s(entrySize).Cast<object>().ToList();
                    break;

                case 2: // Float
                    EntryObjects = reader.ReadFloats(entrySize).Cast<object>().ToList();
                    break;

                default:
                    throw new Exception("Invalid file: usd1 User Data Type = " + EntryType);
            }

            if (!isLastOne)
                reader.Position = entryPos + 0xC;
        }
    }
}
