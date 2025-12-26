using System.Numerics;

namespace NW4R.Layout.BRLYTSections.Common
{
    public class UVSet : IBRLYTSectionEntry
    {
        public Vector2 TopLeft { get; }
        public Vector2 TopRight { get; }
        public Vector2 BottomLeft { get; }
        public Vector2 BottomRight { get; }

        public UVSet(EndianReader reader)
        {
            TopLeft = reader.ReadVector2();
            TopRight = reader.ReadVector2();
            BottomLeft = reader.ReadVector2();
            BottomRight = reader.ReadVector2();
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteVector2(TopLeft);
            writer.WriteVector2(TopRight);
            writer.WriteVector2(BottomLeft);
            writer.WriteVector2(BottomRight);
        }
    }
}
