using System.ComponentModel;
using System.Numerics;

namespace NW4R.Layout.BRLYTSections
{
    public class mat1 : BRLYTSection<mat1Entry>
    {
        public mat1(EndianReader reader, string magic) : base(reader, magic) { }
        public mat1(string magic) : base(magic) { }
    }

    public class mat1Entry : IBRLYTSectionEntry
    {
        public List<BRLYTMaterial> Materials { get; }

        public mat1Entry(EndianReader reader)
        {
            uint materialOffsetsPos = (uint)reader.Position - 8;
            ushort nrMaterials = reader.ReadUInt16();
            reader.Position += 2;
            Materials = new List<BRLYTMaterial>();
            for (ushort i = 0; i < nrMaterials; i++)
            {
                uint materialOffset = reader.ReadUInt32();
                uint nextOffset = (uint)reader.Position;
                reader.Position = materialOffsetsPos + materialOffset;
                BRLYTMaterial material = new BRLYTMaterial(reader);
                Materials.Add(material);

                if (i < nrMaterials - 1)
                    reader.Position = nextOffset;
            }
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteUInt16((ushort)Materials.Count);
            writer.Position += 2;
            uint materialOffsetsPos = (uint)writer.Position;
            uint currentMaterialPos = (uint)Materials.Count * 4;
            writer.Position += currentMaterialPos;
            for (ushort i = 0; i < Materials.Count; i++)
            {
                uint materialStartPos = (uint)writer.Position;
                Materials[i].Write(writer);
                uint nextMaterialPos = (uint)writer.Position;
                uint materialSize = nextMaterialPos - materialStartPos;
                writer.Position = materialOffsetsPos + (i * 4);
                writer.WriteUInt32(currentMaterialPos + 0xC);
                currentMaterialPos += materialSize;
                writer.Position = nextMaterialPos;
            }
        }
    }

    public class BRLYTMaterial
    {
        public string Name { get; }
        public short[] ForeColor { get; set; }
        public short[] BackColor { get; set; }
        public short[] ColorRegister3 { get; set; }
        public byte[] TEVColor1 { get; set; }
        public byte[] TEVColor2 { get; set; }
        public byte[] TEVColor3 { get; set; }
        public byte[] TEVColor4 { get; set; }
        public List<TextureMap> TextureMaps { get; }
        public List<TextureSRT> TextureSRTs { get; }
        public List<TextureCoordGen> TextureCoordGens { get; }
        public TEVSwapTable? TEVSwapTable { get; }
        public List<TextureSRT> IndirectTextureSRTs { get; }
        public List<IndirectTextureStage> IndirectTextureStages { get; }
        public List<TEVStage> TEVStages { get; }
        public AlphaCompare? AlphaCompare { get; }
        public BlendMode? BlendMode { get; }
        public ChannelControl? ChannelControl { get; }
        public MaterialColor? MaterialColor { get; }

        public BRLYTMaterial(EndianReader reader)
        {
            Name = reader.ReadString(20).TrimEnd('\0');
            ForeColor = reader.ReadInt16s(4);
            BackColor = reader.ReadInt16s(4);
            ColorRegister3 = reader.ReadInt16s(4);
            TEVColor1 = reader.ReadBytes(4);
            TEVColor2 = reader.ReadBytes(4);
            TEVColor3 = reader.ReadBytes(4);
            TEVColor4 = reader.ReadBytes(4);
            uint flags = reader.ReadUInt32();

            TextureMaps = new List<TextureMap>();
            byte nrTextureMaps = (byte)(flags & 0xF);
            for (byte i = 0; i < nrTextureMaps; i++)
            {
                TextureMap textureMap = new TextureMap(reader);
                TextureMaps.Add(textureMap);
            }

            TextureSRTs = new List<TextureSRT>();
            byte nrTextureSRTs = (byte)((flags >> 4) & 0xF);
            for (byte i = 0; i < nrTextureSRTs; i++)
            {
                TextureSRT textureSRT = new TextureSRT(reader);
                TextureSRTs.Add(textureSRT);
            }

            TextureCoordGens = new List<TextureCoordGen>();
            byte nrTextureCoordGens = (byte)((flags >> 8) & 0xF);
            for (byte i = 0; i < nrTextureCoordGens; i++)
            {
                TextureCoordGen textureCoordGen = new TextureCoordGen(reader);
                TextureCoordGens.Add(textureCoordGen);
            }

            bool hasChannelControl = (byte)((flags >> 25) & 1) == 1;
            if (hasChannelControl)
                ChannelControl = new ChannelControl(reader);
            else
                ChannelControl = null;

            bool hasMaterialColor = (byte)((flags >> 27) & 1) == 1;
            if (hasMaterialColor)
                MaterialColor = new MaterialColor(reader);
            else
                MaterialColor = null;

            bool hasTEVSwapTable = (byte)((flags >> 12) & 1) == 1;
            if (hasTEVSwapTable)
                TEVSwapTable = new TEVSwapTable(reader);
            else
                TEVSwapTable = null;

            IndirectTextureSRTs = new List<TextureSRT>();
            byte nrIndirectTextureSRTs = (byte)((flags >> 13) & 3);
            for (byte i = 0; i < nrIndirectTextureSRTs; i++)
            {
                TextureSRT indirectTextureSRT = new TextureSRT(reader);
                IndirectTextureSRTs.Add(indirectTextureSRT);
            }

            IndirectTextureStages = new List<IndirectTextureStage>();
            byte nrIndirectTextureStages = (byte)((flags >> 15) & 7);
            for (byte i = 0; i < nrIndirectTextureStages; i++)
            {
                IndirectTextureStage indirectTextureStage = new IndirectTextureStage(reader);
                IndirectTextureStages.Add(indirectTextureStage);
            }

            TEVStages = new List<TEVStage>();
            byte nrTEVStages = (byte)((flags >> 18) & 0x1F);
            for (byte i = 0; i < nrTEVStages; i++)
            {
                TEVStage tevStage = new TEVStage(reader);
                TEVStages.Add(tevStage);
            }

            bool hasAlphaCompare = (byte)((flags >> 23) & 1) == 1;
            if (hasAlphaCompare)
                AlphaCompare = new AlphaCompare(reader);
            else
                AlphaCompare = null;

            bool hasBlendMode = (byte)((flags >> 24) & 1) == 1;
            if (hasBlendMode)
                BlendMode = new BlendMode(reader);
            else
                BlendMode = null;
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteString(Name);
            int nameRemainingBytes = Name.Length;
            while (nameRemainingBytes++ != 20)
                writer.Position++;

            writer.WriteInt16s(ForeColor);
            writer.WriteInt16s(BackColor);
            writer.WriteInt16s(ColorRegister3);
            writer.WriteBytes(TEVColor1);
            writer.WriteBytes(TEVColor2);
            writer.WriteBytes(TEVColor3);
            writer.WriteBytes(TEVColor4);

            int flags = 0;
            flags |= TextureMaps.Count;
            flags |= TextureSRTs.Count << 4;
            flags |= TextureCoordGens.Count << 8;
            if (ChannelControl != null)
                flags |= 1 << 25;

            if (MaterialColor != null)
                flags |= 1 << 27;

            if (TEVSwapTable != null)
                flags |= 1 << 12;

            flags |= IndirectTextureSRTs.Count << 13;
            flags |= IndirectTextureStages.Count << 15;
            flags |= TEVStages.Count << 18;

            if (AlphaCompare != null)
                flags |= 1 << 23;

            if (BlendMode != null)
                flags |= 1 << 24;

            writer.WriteInt32(flags);

            foreach (TextureMap textureMap in TextureMaps)
            {
                textureMap.Write(writer);
            }

            foreach (TextureSRT textureSRT in TextureSRTs)
            {
                textureSRT.Write(writer);
            }

            foreach (TextureCoordGen textureCoordGen in TextureCoordGens)
            {
                textureCoordGen.Write(writer);
            }

            if (ChannelControl != null)
                ChannelControl.Write(writer);

            if (MaterialColor != null)
                MaterialColor.Write(writer);

            if (TEVSwapTable != null)
                TEVSwapTable.Write(writer);

            foreach (TextureSRT indirectTextureSRT in IndirectTextureSRTs)
            {
                indirectTextureSRT.Write(writer);
            }

            foreach (IndirectTextureStage indirectTextureStage in IndirectTextureStages)
            {
                indirectTextureStage.Write(writer);
            }

            foreach (TEVStage tevStage in TEVStages)
            {
                tevStage.Write(writer);
            }

            if (AlphaCompare != null)
                AlphaCompare.Write(writer);

            if (BlendMode != null)
                BlendMode.Write(writer);
        }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class TextureMap
    {
        public enum WrapMode : byte
        {
            Clamp = 0,
            Repeat = 1,
            Mirror = 2
        }

        public enum MinTextureFilter : byte
        {
            Linear = 0,
            Nearest = 7
        }

        public enum MagTextureFilter : byte
        {
            Linear = 0,
            Nearest = 1
        }

        public ushort TextureId { get; set; }

        [Browsable(false)]
        public byte WrapS { get; set; }

        [DisplayName("WrapS")]
        public WrapMode WrapSMode
        {
            get => (WrapMode)WrapS;
            set => WrapS = (byte)value;
        }

        [Browsable(false)]
        public byte WrapT { get; set; }

        [DisplayName("WrapT")]
        public WrapMode WrapTMode
        {
            get => (WrapMode)WrapT;
            set => WrapT = (byte)value;
        }

        [Browsable(false)]
        public byte MinFilter { get; set; }

        [DisplayName("MinFilter")]
        public MinTextureFilter MinFilterMode
        {
            get => (MinTextureFilter)MinFilter;
            set => MinFilter = (byte)value;
        }

        [Browsable(false)]
        public byte MagFilter { get; set; }

        [DisplayName("MagFilter")]
        public MagTextureFilter MagFilterMode
        {
            get => (MagTextureFilter)MagFilter;
            set => MagFilter = (byte)value;
        }

        public TextureMap(EndianReader reader)
        {
            TextureId = reader.ReadUInt16();
            ushort textureSetting = reader.ReadUInt16();
            WrapS = (byte)((textureSetting >> 8) & 3);
            WrapT = (byte)(textureSetting & 3);
            MinFilter = (byte)((textureSetting >> 10) & 7);
            MagFilter = (byte)((textureSetting >> 2) & 3);
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteUInt16(TextureId);
            int textureSetting = 0;
            textureSetting |= WrapS << 8;
            textureSetting |= WrapT;
            textureSetting |= MinFilter << 10;
            textureSetting |= MagFilter << 2;
            writer.WriteUInt16((ushort)textureSetting);
        }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class TextureSRT
    {
        public Vector2 Translation { get; set; }
        public float Rotation { get; set; }
        public Vector2 Scale { get; set; }

        public TextureSRT(EndianReader reader)
        {
            Translation = reader.ReadVector2();
            Rotation = reader.ReadFloat();
            Scale = reader.ReadVector2();
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteVector2(Translation);
            writer.WriteFloat(Rotation);
            writer.WriteVector2(Scale);
        }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class TextureCoordGen
    {
        public byte TextureGenType { get; set; }
        public byte TextureGenSource { get; set; }
        public byte MatrixSource { get; set; }

        public TextureCoordGen(EndianReader reader)
        {
            TextureGenType = reader.ReadByte();
            TextureGenSource = reader.ReadByte();
            MatrixSource = reader.ReadByte();
            reader.Position++;
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteByte(TextureGenType);
            writer.WriteByte(TextureGenSource);
            writer.WriteByte(MatrixSource);
            writer.Position++;
        }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class ChannelControl
    {
        public byte ColorMaterialSource { get; set; }
        public byte AlphaMaterialSource { get; set; }

        public ChannelControl(EndianReader reader)
        {
            ColorMaterialSource = reader.ReadByte();
            AlphaMaterialSource = reader.ReadByte();
            reader.Position += 2;
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteByte(ColorMaterialSource);
            writer.WriteByte(AlphaMaterialSource);
            writer.Position += 2;
        }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class MaterialColor
    {
        public byte[] Color { get; set; }
        
        public MaterialColor(EndianReader reader)
        {
            Color = reader.ReadBytes(4);
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteBytes(Color);
        }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class TEVSwapTable
    {
        public byte[] SwapTables { get; } // To be split and completed later

        public TEVSwapTable(EndianReader reader)
        {
            SwapTables = reader.ReadBytes(4);
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteBytes(SwapTables);
        }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class IndirectTextureStage
    {
        public byte TextureCoordinateId { get; set; }
        public byte TextureId { get; set; }
        public byte ScaleS { get; set; }
        public byte ScaleT { get; set; }

        public IndirectTextureStage(EndianReader reader)
        {
            TextureCoordinateId = reader.ReadByte();
            TextureId = reader.ReadByte();
            ScaleS = reader.ReadByte();
            ScaleT = reader.ReadByte();
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteByte(TextureCoordinateId);
            writer.WriteByte(TextureId);
            writer.WriteByte(ScaleS);
            writer.WriteByte(ScaleT);
        }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class TEVStage
    {
        public byte[] Stage { get; } // To be split and completed later

        public TEVStage(EndianReader reader)
        {
            Stage = reader.ReadBytes(0x10);
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteBytes(Stage);
        }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class AlphaCompare
    {
        public byte Condition0 { get; set; }
        public byte Condition1 { get; set; }
        public byte Operation { get; set; }
        public byte Value0 { get; set; }
        public byte Value1 { get; set; }

        public AlphaCompare(EndianReader reader)
        {
            byte conditions = reader.ReadByte();
            Condition0 = (byte)(conditions & 0xF);
            Condition1 = (byte)((conditions >> 4) & 0xF);
            Operation = reader.ReadByte();
            Value0 = reader.ReadByte();
            Value1 = reader.ReadByte();
        }

        public void Write(EndianWriter writer)
        {
            int conditions = 0;
            conditions |= Condition0;
            conditions |= Condition1 << 4;
            writer.WriteByte((byte)conditions);
            writer.WriteByte(Operation);
            writer.WriteByte(Value0);
            writer.WriteByte(Value1);
        }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class BlendMode
    {
        public byte[] Blend { get; } // To be split and completed later

        public BlendMode(EndianReader reader)
        {
            Blend = reader.ReadBytes(4);
        }

        public void Write(EndianWriter writer)
        {
            writer.WriteBytes(Blend);
        }
    }
}
