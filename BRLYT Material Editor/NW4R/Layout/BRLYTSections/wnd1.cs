using NW4R.Layout.BRLYTSections.Common;
using System.Numerics;

namespace NW4R.Layout.BRLYTSections
{
    public class wnd1 : BRLYTSection<wnd1Entry>
    {
        public wnd1(EndianReader reader, string magic) : base(reader, magic) { }
        public wnd1(string magic) : base(magic) { }
    }

    public class wnd1Entry : IBRLYTSectionEntry
    {
        public CommonPane Pane { get; }
        public float[] Coordinates { get; }
        public byte Flag { get; }
        public PaneMaterialContent MaterialContent { get; }
        public List<WindowFrame> WindowFrames { get; }

        public wnd1Entry(EndianReader reader)
        {
            uint windowPosition = (uint)reader.Position - 8;
            Pane = new CommonPane(reader);
            Coordinates = reader.ReadFloats(4);
            byte nrFrames = reader.ReadByte();
            Flag = reader.ReadByte();
            reader.Position += 2;
            uint paneMaterialContentOffset = reader.ReadUInt32();
            uint windowFrameTableOffset = reader.ReadUInt32();

            reader.Position = windowPosition + paneMaterialContentOffset;
            MaterialContent = new PaneMaterialContent(reader);

            reader.Position = windowPosition + windowFrameTableOffset;
            WindowFrames = new List<WindowFrame>();

            for (byte i = 0; i < nrFrames; i++)
            {
                uint windowFrameOffset = reader.ReadUInt32();
                uint nextOffsetPosition = (uint)reader.Position;
                reader.Position = windowPosition + windowFrameOffset;
                WindowFrame windowFrame = new WindowFrame(reader);
                WindowFrames.Add(windowFrame);

                if (i < nrFrames - 1)
                    reader.Position = nextOffsetPosition;
            }
        }

        public void Write(EndianWriter writer)
        {
            uint windowPosition = (uint)writer.Position - 8;
            Pane.Write(writer);
            writer.WriteFloats(Coordinates);
            writer.WriteByte((byte)WindowFrames.Count);
            writer.WriteByte(Flag);
            writer.Position += 2;
            writer.WriteUInt32(0x68);
            writer.Position += 4;
            MaterialContent.Write(writer);
            uint windowFrameTableOffset = (uint)writer.Position - windowPosition;
            writer.Position = windowPosition + 0x64;
            writer.WriteUInt32(windowFrameTableOffset);
            writer.Position = windowPosition + windowFrameTableOffset;

            int i = 0;
            foreach (WindowFrame windowFrame in WindowFrames)
            {
                uint localOffset = (uint)(windowFrameTableOffset + (i * 4) + (WindowFrames.Count * 4));
                writer.WriteUInt32(localOffset);
                uint nextOffsetPosition = (uint)writer.Position;
                writer.Position = windowPosition + localOffset;
                windowFrame.Write(writer);

                if (i < WindowFrames.Count - 1)
                    writer.Position = nextOffsetPosition;
                i++;
            }
        }
    }

    public class WindowFrame
    {
        public ushort MaterialId { get; }
        public byte FlipType { get; }

        public WindowFrame(EndianReader reader)
        {
            MaterialId = reader.ReadUInt16();
            FlipType = reader.ReadByte();
            reader.Position++;
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteUInt16(MaterialId);
            writer.WriteByte(FlipType);
            writer.Position++;
        }
    }
}
