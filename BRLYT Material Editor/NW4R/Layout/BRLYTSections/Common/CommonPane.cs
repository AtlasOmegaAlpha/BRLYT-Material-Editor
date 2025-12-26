using System.Numerics;

namespace NW4R.Layout.BRLYTSections.Common
{
    public class CommonPane : IBRLYTSectionEntry
    {
        public byte Flag { get; }
        public byte OriginType { get; }
        public byte Alpha { get; }
        public string Name { get; }
        public string UserData { get; }
        public Vector3 Translation { get; }
        public Vector3 Rotation { get; }
        public Vector2 Scale { get; }
        public float Width { get; }
        public float Height { get; }

        public CommonPane(EndianReader reader)
        {
            Flag = reader.ReadByte();
            OriginType = reader.ReadByte();
            Alpha = reader.ReadByte();
            reader.Position++;
            Name = reader.ReadString(16).TrimEnd('\0');
            UserData = reader.ReadString(8).TrimEnd('\0');
            Translation = reader.ReadVector3();
            Rotation = reader.ReadVector3();
            Scale = reader.ReadVector2();
            Width = reader.ReadFloat();
            Height = reader.ReadFloat();
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteByte(Flag);
            writer.WriteByte(OriginType);
            writer.WriteByte(Alpha);
            writer.Position++;
            writer.WriteString(Name);
            int nameRemainingBytes = Name.Length;
            while (nameRemainingBytes++ != 16)
                writer.Position++;

            writer.WriteString(UserData);
            int userDataRemainingBytes = UserData.Length;
            while (userDataRemainingBytes++ != 8)
                writer.Position++;

            writer.WriteVector3(Translation);
            writer.WriteVector3(Rotation);
            writer.WriteVector2(Scale);
            writer.WriteFloat(Width);
            writer.WriteFloat(Height);
        }
    }
}
