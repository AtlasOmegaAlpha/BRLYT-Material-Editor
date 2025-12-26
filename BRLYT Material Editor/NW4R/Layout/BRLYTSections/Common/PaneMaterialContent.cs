using System.Numerics;

namespace NW4R.Layout.BRLYTSections.Common
{
    public class PaneMaterialContent : IBRLYTSectionEntry
    {
        public byte[] VertexColorTopLeft { get; }
        public byte[] VertexColorTopRight { get; }
        public byte[] VertexColorBottomLeft { get; }
        public byte[] VertexColorBottomRight { get; }
        public ushort MaterialId { get; }
        public List<UVSet> UVSets { get; }

        public PaneMaterialContent(EndianReader reader)
        {
            VertexColorTopLeft = reader.ReadBytes(4);
            VertexColorTopRight = reader.ReadBytes(4);
            VertexColorBottomLeft = reader.ReadBytes(4);
            VertexColorBottomRight = reader.ReadBytes(4);
            MaterialId = reader.ReadUInt16();
            byte nrUVSets = reader.ReadByte();
            reader.Position++;

            UVSets = new List<UVSet>();
            for (int i = 0; i < nrUVSets; i++)
            {
                UVSet uvSet = new UVSet(reader);
                UVSets.Add(uvSet);
            }
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteBytes(VertexColorTopLeft);
            writer.WriteBytes(VertexColorTopRight);
            writer.WriteBytes(VertexColorBottomLeft);
            writer.WriteBytes(VertexColorBottomRight);
            writer.WriteUInt16(MaterialId);
            writer.WriteByte((byte)UVSets.Count);
            writer.Position++;

            foreach (UVSet uvSet in UVSets)
            {
                uvSet.Write(writer);
            }
        }
    }
}
