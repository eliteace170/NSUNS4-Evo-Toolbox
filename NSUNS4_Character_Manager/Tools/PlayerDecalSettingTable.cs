using System;
using System.Collections.Generic;
using System.IO;

namespace NSUNS4_Character_Manager.Tools
{
    internal enum DecalBone
    {
        Invalid = -1,
        L_Arm_Bone02, L_Arm_Bone03, L_Arm_Bone04, L_Arm_Bone05,
        R_Arm_Bone02, R_Arm_Bone03, R_Arm_Bone04, R_Arm_Bone05,
        L_Foot_Bone01, L_Foot_Bone02, L_Foot_Bone03, L_Foot_Bone04,
        R_Foot_Bone01, R_Foot_Bone02, R_Foot_Bone03, R_Foot_Bone04,
        Head, Spine, Head1, Spine1
    }

    internal enum DecalTexture { Invalid = -1, BodyDamage = 0, Mud = 1 }
    internal enum DecalDirection { Invalid = -1, NegativeBoneY = 0, PositiveBoneY = 1, NegativeBoneZ = 2, PositiveBoneZ = 3 }

    internal struct PlayerDecalSettingEntry
    {
        public int EntryId;
        public DecalBone Bone;
        public DecalTexture Texture;
        public DecalDirection Direction;
        public float PositionX; // 0x10
        public float PositionY; // 0x14
        public float PositionZ; // 0x18
        public float Unknown1C; // 0x1C
        public float Unknown20; // 0x20
        public float TextureScale; // 0x24
        public float Unknown28; // 0x28
        public float RotationXDegrees; // 0x2C
        public float RotationYDegrees; // 0x30
        public float RotationZDegrees; // 0x34
        public float ProjectionDepthStart; // 0x38
        public float ProjectionDepthEnd; // 0x3C
        public float Unknown40; // 0x40

        public override string ToString()
        {
            return $"ID {EntryId} | {Bone} | {Texture}";
        }

        public static PlayerDecalSettingEntry Read(BinaryReader reader)
        {
            return new PlayerDecalSettingEntry
            {
                EntryId = reader.ReadInt32(),
                Bone = (DecalBone)reader.ReadInt32(),
                Texture = (DecalTexture)reader.ReadInt32(),
                Direction = (DecalDirection)reader.ReadInt32(),
                PositionX = reader.ReadSingle(),
                PositionY = reader.ReadSingle(),
                PositionZ = reader.ReadSingle(),
                Unknown1C = reader.ReadSingle(),
                Unknown20 = reader.ReadSingle(),
                TextureScale = reader.ReadSingle(),
                Unknown28 = reader.ReadSingle(),
                RotationXDegrees = reader.ReadSingle(),
                RotationYDegrees = reader.ReadSingle(),
                RotationZDegrees = reader.ReadSingle(),
                ProjectionDepthStart = reader.ReadSingle(),
                ProjectionDepthEnd = reader.ReadSingle(),
                Unknown40 = reader.ReadSingle(),
            };
        }

        public void Write(BinaryWriter writer)
        {
            writer.Write(EntryId);
            writer.Write((int)Bone);
            writer.Write((int)Texture);
            writer.Write((int)Direction);
            writer.Write(PositionX);
            writer.Write(PositionY);
            writer.Write(PositionZ);
            writer.Write(Unknown1C);
            writer.Write(Unknown20);
            writer.Write(TextureScale);
            writer.Write(Unknown28);
            writer.Write(RotationXDegrees);
            writer.Write(RotationYDegrees);
            writer.Write(RotationZDegrees);
            writer.Write(ProjectionDepthStart);
            writer.Write(ProjectionDepthEnd);
            writer.Write(Unknown40);
        }
    }

    internal sealed class PlayerDecalSettingTable
    {
        public const string NameSuffix = "_decalSetting";
        private const int HeaderSize = 20;
        private const int PointerOffset = 12;
        private const int EntrySize = 0x44;

        public readonly XfbinBinaryChunkItem Chunk;
        public readonly List<PlayerDecalSettingEntry> Entries = new List<PlayerDecalSettingEntry>();
        public readonly string ReadOnlyReason;
        private readonly byte[] header;
        private readonly int entriesOffset;
        public bool IsNew => Chunk.Owner == null;
        public string DisplayName { get; set; }
        public string ChunkName => DisplayName == WithoutSuffix(Chunk.ChunkName)
            ? Chunk.ChunkName : DisplayName + NameSuffix;
        public string ChunkPath => ChunkName == Chunk.ChunkName ? Chunk.ChunkPath : "bin_le/x64/" + ChunkName + ".bin";

        private PlayerDecalSettingTable(XfbinBinaryChunkItem chunk, byte[] header, int entriesOffset, string readOnlyReason)
        {
            Chunk = chunk;
            DisplayName = WithoutSuffix(chunk.ChunkName);
            this.header = header;
            this.entriesOffset = entriesOffset;
            ReadOnlyReason = readOnlyReason;
        }

        public static bool IsDecalChunk(XfbinBinaryChunkItem chunk)
        {
            return chunk.ChunkName.EndsWith(NameSuffix, StringComparison.OrdinalIgnoreCase)
                && string.Equals(chunk.ChunkPath.Replace('\\', '/'), "bin_le/x64/" + chunk.ChunkName + ".bin",
                    StringComparison.OrdinalIgnoreCase);
        }

        public static PlayerDecalSettingTable ParseChunk(XfbinBinaryChunkItem chunk)
        {
            byte[] data = chunk.BinaryData;
            if (data.Length >= HeaderSize)
            {
                using (var reader = new BinaryReader(new MemoryStream(data, false)))
                {
                    uint length = ((uint)reader.ReadByte() << 24) | ((uint)reader.ReadByte() << 16)
                        | ((uint)reader.ReadByte() << 8) | reader.ReadByte();
                    reader.ReadUInt32(); // Version, retained in the header.
                    int count = reader.ReadInt32(); // Table +0x04.
                    ulong relativeOffset = reader.ReadUInt64(); // Relative to table +0x08.
                    if (length == data.Length - 4 && count >= 0 && relativeOffset >= 8
                        && relativeOffset <= (ulong)(data.Length - PointerOffset))
                    {
                        int start = PointerOffset + (int)relativeOffset;
                        int entryBytes = data.Length - start;
                        if (entryBytes == (long)count * EntrySize)
                        {
                            var header = new byte[start];
                            Buffer.BlockCopy(data, 0, header, 0, start);
                            var table = new PlayerDecalSettingTable(chunk, header, start, null);
                            reader.BaseStream.Position = start;
                            for (int i = 0; i < count; i++)
                                table.Entries.Add(PlayerDecalSettingEntry.Read(reader));
                            return table;
                        }

                        if (count == 22 && entryBytes == count * 0x40)
                            return new PlayerDecalSettingTable(chunk, null, 0, "Read-only table with 22 placeholder records.");
                    }
                }
            }

            return new PlayerDecalSettingTable(chunk, null, 0, "Read-only table with an unrecognized layout.");
        }

        public static PlayerDecalSettingTable Create(string name, XfbinBinaryChunkItem metadata, PlayerDecalSettingTable source)
        {
            // A new table starts with version 1000, count zero, and records immediately after the header.
            byte[] bytes = source == null
                ? new byte[] { 0, 0, 0, 16, 0xE8, 3, 0, 0, 0, 0, 0, 0, 8, 0, 0, 0, 0, 0, 0, 0 }
                : source.GetChunkData();
            return ParseChunk(new XfbinBinaryChunkItem
            {
                ChunkName = name,
                ChunkPath = "bin_le/x64/" + name + ".bin",
                ChunkType = metadata.ChunkType,
                Version = metadata.Version,
                VersionAttribute = metadata.VersionAttribute,
                BinaryData = bytes
            });
        }

        public byte[] GetChunkData() { return ReadOnlyReason == null ? RebuildChunk() : Chunk.BinaryData; }

        public byte[] RebuildChunk()
        {
            int length = checked(entriesOffset + Entries.Count * EntrySize - 4);
            using (var output = new MemoryStream())
            using (var writer = new BinaryWriter(output))
            {
                writer.Write(header);
                foreach (var entry in Entries)
                    entry.Write(writer);

                output.Position = 0;
                writer.Write((byte)(length >> 24));
                writer.Write((byte)(length >> 16));
                writer.Write((byte)(length >> 8));
                writer.Write((byte)length);
                output.Position = 8;
                writer.Write(Entries.Count);
                return output.ToArray();
            }
        }

        public static string WithoutSuffix(string name)
        {
            return name.EndsWith(NameSuffix, StringComparison.OrdinalIgnoreCase)
                ? name.Substring(0, name.Length - NameSuffix.Length) : name;
        }

        public override string ToString() { return DisplayName; }
    }
}
