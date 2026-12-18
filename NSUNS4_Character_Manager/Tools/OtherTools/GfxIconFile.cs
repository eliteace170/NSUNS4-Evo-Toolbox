using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace NSUNS4_Character_Manager
{
	// Reads and writes Scaleform GFX icon atlases such as ui/flash/OTHER/charicon_s/charicon_s.gfx.
	//
	// The file is a SWF tag stream ("GFX", or zlib "CFX"). An icon is made of three tags:
	//   1009 DefineExternalImage2  one DDS atlas: id, format, ?, target width/height, export name, file name
	//   1008 DefineSubImage        id, atlas id, x1, y1, x2, y2 (pixels on the atlas)
	//      2 DefineShape           a rectangle of the icon's size, centred on 0,0, filled with the sub-image at 20x
	// and one frame of the icon sprite (the sprite with the most frame labels, "nut_charicon_s" in charicon_s):
	//     43 FrameLabel (the icon name the game asks for) + 26 PlaceObject2 (the shape) + 1 ShowFrame.
	// Every other tag is kept exactly as read.
	public class GfxIconFile
	{
		public class Tag
		{
			public int Code;
			public bool LongHeader;
			public byte[] Data;
			public Tag Clone() { return new Tag { Code = Code, LongHeader = LongHeader, Data = (byte[])Data.Clone() }; }
		}

		public class Texture
		{
			public Tag Tag;
			public int Id { get { return BitConverter.ToUInt16(Tag.Data, 0); } }
			public int Width { get { return BitConverter.ToUInt16(Tag.Data, 6); } }
			public int Height { get { return BitConverter.ToUInt16(Tag.Data, 8); } }
			public string ExportName { get { return ReadPString(Tag.Data, 10); } }
			public string FileName { get { return ReadPString(Tag.Data, 11 + Tag.Data[10]); } }
		}

		public class Frame
		{
			public List<Tag> Tags = new List<Tag>();
			public string Label
			{
				get { Tag t = Tags.FirstOrDefault(x => x.Code == 43); return t == null ? "" : ReadCString(t.Data, 0); }
			}
			public Tag Place { get { return Tags.FirstOrDefault(x => x.Code == 26 && (x.Data[0] & 2) != 0); } }
			public int ShapeId { get { Tag p = Place; return p == null ? -1 : BitConverter.ToUInt16(p.Data, 3); } }
		}

		public class Icon
		{
			public Frame Frame;
			public string Name;
			public int ShapeId = -1;
			public int SubImageId = -1;
			public int TextureId = -1;
			public int X1, Y1, X2, Y2;
			public bool HasArea { get { return SubImageId >= 0; } }
		}

		public string Signature = "GFX";
		public byte Version;
		public byte[] MovieHeader;
		public List<Tag> Tags = new List<Tag>();
		public int SpriteIndex = -1;
		public int SpriteId;
		public List<Frame> Frames = new List<Frame>();
		public List<Tag> SpriteTail = new List<Tag>();

		public List<Texture> Textures = new List<Texture>();
		public Dictionary<int, Tag> SubImages = new Dictionary<int, Tag>();
		public Dictionary<int, Tag> Shapes = new Dictionary<int, Tag>();

		// ------------------------------------------------------------------ reading

		public static GfxIconFile Read(byte[] file)
		{
			if (file.Length < 12) throw new InvalidDataException("The file is too small to be a GFX file.");
			string sig = Encoding.ASCII.GetString(file, 0, 3);
			if (sig != "GFX" && sig != "CFX" && sig != "FWS" && sig != "CWS") throw new InvalidDataException("This is not a GFX (Scaleform) file.");
			GfxIconFile g = new GfxIconFile { Signature = sig, Version = file[3] };
			byte[] body;
			if (sig[0] == 'C')
			{
				using (MemoryStream ms = new MemoryStream(file, 10, file.Length - 10))
				using (DeflateStream z = new DeflateStream(ms, CompressionMode.Decompress))
				using (MemoryStream o = new MemoryStream())
				{
					z.CopyTo(o);
					body = o.ToArray();
				}
			}
			else
			{
				body = new byte[file.Length - 8];
				Array.Copy(file, 8, body, 0, body.Length);
			}
			int rectBytes = (5 + 4 * (body[0] >> 3) + 7) / 8;
			g.MovieHeader = new byte[rectBytes + 4];
			Array.Copy(body, 0, g.MovieHeader, 0, g.MovieHeader.Length);
			g.Tags = ReadTags(body, g.MovieHeader.Length, body.Length);
			g.Index();
			return g;
		}

		private static List<Tag> ReadTags(byte[] b, int pos, int end)
		{
			List<Tag> list = new List<Tag>();
			while (pos < end)
			{
				if (pos + 2 > end) throw new InvalidDataException("A tag header runs past the end of the data.");
				int h = BitConverter.ToUInt16(b, pos);
				pos += 2;
				int len = h & 63;
				bool isLong = len == 63;
				if (isLong)
				{
					if (pos + 4 > end) throw new InvalidDataException("A tag header runs past the end of the data.");
					len = BitConverter.ToInt32(b, pos);
					pos += 4;
				}
				if (len < 0 || pos + len > end) throw new InvalidDataException("A tag runs past the end of the data.");
				Tag t = new Tag { Code = h >> 6, LongHeader = isLong, Data = new byte[len] };
				Array.Copy(b, pos, t.Data, 0, len);
				list.Add(t);
				pos += len;
				if (t.Code == 0) break;
			}
			return list;
		}

		// Finds the textures, sub-images, shapes and the icon sprite.
		private void Index()
		{
			Textures.Clear();
			SubImages.Clear();
			Shapes.Clear();
			SpriteIndex = -1;
			int bestLabels = 0;
			for (int i = 0; i < Tags.Count; i++)
			{
				Tag t = Tags[i];
				if (t.Code == 1009 && t.Data.Length >= 12) Textures.Add(new Texture { Tag = t });
				else if (t.Code == 1008 && t.Data.Length >= 12) SubImages[BitConverter.ToUInt16(t.Data, 0)] = t;
				else if (IsShapeCode(t.Code) && t.Data.Length >= 2) Shapes[BitConverter.ToUInt16(t.Data, 0)] = t;
				else if (t.Code == 39 && t.Data.Length >= 4)
				{
					int labels = ReadTags(t.Data, 4, t.Data.Length).Count(x => x.Code == 43);
					if (labels > bestLabels) { bestLabels = labels; SpriteIndex = i; }
				}
			}
			if (SpriteIndex < 0) throw new InvalidDataException("No icon list (a sprite with named frames) was found in this file.");

			Tag sprite = Tags[SpriteIndex];
			SpriteId = BitConverter.ToUInt16(sprite.Data, 0);
			Frames.Clear();
			SpriteTail.Clear();
			Frame current = new Frame();
			foreach (Tag t in ReadTags(sprite.Data, 4, sprite.Data.Length))
			{
				current.Tags.Add(t);
				if (t.Code == 1) { Frames.Add(current); current = new Frame(); }
			}
			SpriteTail = current.Tags;
			int declared = BitConverter.ToUInt16(sprite.Data, 2);
			if (declared != Frames.Count) throw new InvalidDataException("The icon list says it has " + declared + " frames but holds " + Frames.Count + ".");
		}

		private static bool IsShapeCode(int code) { return code == 2 || code == 22 || code == 32 || code == 83; }

		public List<Icon> GetIcons()
		{
			List<Icon> list = new List<Icon>();
			foreach (Frame f in Frames)
			{
				Icon icon = new Icon { Frame = f, Name = f.Label, ShapeId = f.ShapeId };
				Tag shape;
				if (icon.ShapeId >= 0 && Shapes.TryGetValue(icon.ShapeId, out shape))
				{
					foreach (int bid in ShapeBitmapIds(shape))
					{
						Tag sub;
						if (!SubImages.TryGetValue(bid, out sub)) continue;
						icon.SubImageId = bid;
						icon.TextureId = BitConverter.ToUInt16(sub.Data, 2);
						icon.X1 = BitConverter.ToUInt16(sub.Data, 4);
						icon.Y1 = BitConverter.ToUInt16(sub.Data, 6);
						icon.X2 = BitConverter.ToUInt16(sub.Data, 8);
						icon.Y2 = BitConverter.ToUInt16(sub.Data, 10);
						break;
					}
				}
				list.Add(icon);
			}
			return list;
		}

		// The bitmap ids a DefineShape's fill styles use (0xFFFF, "no bitmap", is left out).
		public static List<int> ShapeBitmapIds(Tag shape)
		{
			List<int> ids = new List<int>();
			try
			{
				byte[] d = shape.Data;
				BitReader r = new BitReader(d, 2);
				r.SkipRect();
				if (shape.Code == 83) { r.SkipRect(); r.Pos += 1; }
				int count = d[r.Pos++];
				if (count == 0xFF && shape.Code != 2) { count = BitConverter.ToUInt16(d, r.Pos); r.Pos += 2; }
				for (int i = 0; i < count; i++)
				{
					int type = d[r.Pos++];
					if (type >= 0x40 && type <= 0x43)
					{
						int id = BitConverter.ToUInt16(d, r.Pos);
						r.Pos += 2;
						if (id != 0xFFFF) ids.Add(id);
						r.SkipMatrix();
					}
					else if (type == 0x00) r.Pos += shape.Code >= 32 ? 4 : 3;
					else return ids; // gradients: stop, bitmaps come first in icon shapes
				}
			}
			catch (IndexOutOfRangeException) { }
			return ids;
		}

		// ------------------------------------------------------------------ writing

		public byte[] Write()
		{
			Tag sprite = Tags[SpriteIndex];
			sprite.Data = BuildSprite();
			using (MemoryStream body = new MemoryStream())
			{
				body.Write(MovieHeader, 0, MovieHeader.Length);
				foreach (Tag t in Tags) WriteTag(body, t);
				byte[] b = body.ToArray();
				using (MemoryStream o = new MemoryStream())
				{
					o.Write(Encoding.ASCII.GetBytes(Signature), 0, 3);
					o.WriteByte(Version);
					o.Write(BitConverter.GetBytes(b.Length + 8), 0, 4);
					if (Signature[0] == 'C')
					{
						o.WriteByte(0x78);
						o.WriteByte(0x9C);
						using (DeflateStream z = new DeflateStream(o, CompressionMode.Compress, true)) z.Write(b, 0, b.Length);
						byte[] adler = Adler32(b);
						o.Write(adler, 0, 4);
					}
					else o.Write(b, 0, b.Length);
					return o.ToArray();
				}
			}
		}

		private byte[] BuildSprite()
		{
			using (MemoryStream s = new MemoryStream())
			{
				s.Write(BitConverter.GetBytes((ushort)SpriteId), 0, 2);
				s.Write(BitConverter.GetBytes((ushort)Frames.Count), 0, 2);
				foreach (Frame f in Frames) foreach (Tag t in f.Tags) WriteTag(s, t);
				foreach (Tag t in SpriteTail) WriteTag(s, t);
				return s.ToArray();
			}
		}

		private static void WriteTag(Stream s, Tag t)
		{
			bool isLong = t.LongHeader || t.Data.Length >= 63;
			int h = (t.Code << 6) | (isLong ? 63 : t.Data.Length);
			s.WriteByte((byte)h);
			s.WriteByte((byte)(h >> 8));
			if (isLong) s.Write(BitConverter.GetBytes(t.Data.Length), 0, 4);
			s.Write(t.Data, 0, t.Data.Length);
		}

		private static byte[] Adler32(byte[] data)
		{
			uint a = 1, b = 0;
			foreach (byte x in data) { a = (a + x) % 65521; b = (b + a) % 65521; }
			uint v = (b << 16) | a;
			return new[] { (byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v };
		}

		// ------------------------------------------------------------------ editing

		// Header style of new tags follows the tags of the same kind already in the file.
		private bool LongStyle(int code, IEnumerable<Tag> where, int length)
		{
			Tag same = where.FirstOrDefault(t => t.Code == code);
			return same != null ? same.LongHeader : length >= 63;
		}

		private IEnumerable<Tag> SpriteTags() { return Frames.SelectMany(f => f.Tags).Concat(SpriteTail); }

		public int NextCharacterId()
		{
			int max = SpriteId;
			foreach (Tag t in Tags)
			{
				if (t.Data.Length >= 2 && DefinesCharacter(t.Code)) max = Math.Max(max, BitConverter.ToUInt16(t.Data, 0));
				if (t.Code == 57 || t.Code == 71)
				{
					int p = Array.IndexOf(t.Data, (byte)0) + 1 + (t.Code == 71 ? 2 : 0);
					if (p <= 0 || p + 2 > t.Data.Length) continue;
					int count = BitConverter.ToUInt16(t.Data, p);
					p += 2;
					for (int i = 0; i < count && p + 2 <= t.Data.Length; i++)
					{
						max = Math.Max(max, BitConverter.ToUInt16(t.Data, p));
						p = Array.IndexOf(t.Data, (byte)0, p + 2) + 1;
						if (p <= 0) break;
					}
				}
			}
			return max + 1;
		}

		private static bool DefinesCharacter(int code)
		{
			switch (code)
			{
				case 2: case 6: case 7: case 10: case 11: case 13: case 14: case 20: case 21: case 22: case 32: case 33:
				case 34: case 35: case 36: case 37: case 39: case 46: case 48: case 60: case 75: case 83: case 84: case 87: case 90:
				case 1008:
					return true;
			}
			return false;
		}

		// Builds the DefineShape the Flash exporter writes for an icon: a w x h rectangle centred on 0,0 with
		// the sub-image as a clipped bitmap fill scaled 20x (pixels to twips). Matches every stock charicon_s shape.
		public static byte[] BuildIconShape(int shapeId, int subImageId, int width, int height, byte fillType)
		{
			int hw = width * 10, hh = height * 10;
			BitWriter w = new BitWriter();
			w.Bits(shapeId & 0xFF, 8);
			w.Bits(shapeId >> 8, 8);
			int n = SignedBits(-hw, hw, -hh, hh);
			w.Bits(n, 5);
			foreach (int v in new[] { -hw, hw, -hh, hh }) w.Signed(v, n);
			w.Align();
			w.Bits(2, 8);
			w.Bits(fillType, 8); w.Bits(0xFF, 8); w.Bits(0xFF, 8); Matrix(w, 20 << 16, 0, 0);
			w.Bits(fillType, 8); w.Bits(subImageId & 0xFF, 8); w.Bits(subImageId >> 8, 8); Matrix(w, 20 << 16, -hw, -hh);
			w.Bits(0, 8);
			w.Bits(2, 4);
			w.Bits(0, 4);
			w.Bits(0, 1); w.Bits(0x05, 5);
			n = SignedBits(-hw, -hh);
			w.Bits(n, 5); w.Signed(-hw, n); w.Signed(-hh, n);
			w.Bits(2, 2);
			foreach (int[] e in new[] { new[] { 2 * hw, 0 }, new[] { 0, 2 * hh }, new[] { -2 * hw, 0 }, new[] { 0, -2 * hh } })
			{
				bool vertical = e[0] == 0;
				int v = vertical ? e[1] : e[0];
				int nb = Math.Max(2, SignedBits(v));
				w.Bits(1, 1); w.Bits(1, 1); w.Bits(nb - 2, 4); w.Bits(0, 1); w.Bits(vertical ? 1 : 0, 1); w.Signed(v, nb);
			}
			w.Bits(0, 6);
			w.Align();
			return w.ToArray();
		}

		private static void Matrix(BitWriter w, int scale, int tx, int ty)
		{
			w.Bits(1, 1);
			int n = SignedBits(scale);
			w.Bits(n, 5); w.Signed(scale, n); w.Signed(scale, n);
			w.Bits(0, 1);
			n = SignedBits(tx, ty);
			w.Bits(n, 5); w.Signed(tx, n); w.Signed(ty, n);
			w.Align();
		}

		private static int SignedBits(params int[] values)
		{
			int n = 0;
			foreach (int v in values)
			{
				if (v == 0) continue;
				int b = 1;
				while (!(v >= -(1L << (b - 1)) && v < (1L << (b - 1)))) b++;
				n = Math.Max(n, b);
			}
			return n;
		}

		// Shape fill type of an icon shape (0x41 smoothed or 0x43 pixel-exact clipped bitmap), or -1 when the
		// shape is not the standard icon rectangle and so cannot be rebuilt for a new size.
		public int StandardFillType(Icon icon)
		{
			Tag shape;
			if (!icon.HasArea || !Shapes.TryGetValue(icon.ShapeId, out shape) || shape.Code != 2) return -1;
			foreach (byte ft in new byte[] { 0x41, 0x43, 0x40, 0x42 })
				if (shape.Data.SequenceEqual(BuildIconShape(icon.ShapeId, icon.SubImageId, icon.X2 - icon.X1, icon.Y2 - icon.Y1, ft))) return ft;
			return -1;
		}

		public int FramesUsingShape(int shapeId) { return Frames.Count(f => f.Tags.Any(t => t.Code == 26 && PlacedCharacter(t) == shapeId)); }

		private static int PlacedCharacter(Tag place)
		{
			return place.Data.Length >= 5 && (place.Data[0] & 2) != 0 ? BitConverter.ToUInt16(place.Data, 3) : -1;
		}

		// Updates an icon's name and area. Returns an error message, or null.
		public string UpdateIcon(Icon icon, string name, int textureId, int x, int y, int width, int height)
		{
			string err = CheckName(name, icon.Frame);
			if (err != null) return err;
			if (!icon.HasArea) return "This frame has no icon picture to change (it shows nothing or something other than a picture).";
			bool resized = width != icon.X2 - icon.X1 || height != icon.Y2 - icon.Y1;
			int fill = StandardFillType(icon);
			if (resized && fill < 0) return "This icon's shape is not a plain rectangle, so only its position and texture can change, not its size.";

			SetLabel(icon.Frame, name);
			Tag sub = SubImages[icon.SubImageId];
			PutU16(sub.Data, 2, textureId);
			PutU16(sub.Data, 4, x);
			PutU16(sub.Data, 6, y);
			PutU16(sub.Data, 8, x + width);
			PutU16(sub.Data, 10, y + height);
			if (resized) Shapes[icon.ShapeId].Data = BuildIconShape(icon.ShapeId, icon.SubImageId, width, height, (byte)fill);
			return null;
		}

		// Adds a new icon at the end of the list. Returns an error message, or null.
		public string AddIcon(string name, int textureId, int x, int y, int width, int height)
		{
			string err = CheckName(name, null);
			if (err != null) return err;
			int subId = NextCharacterId();
			int shapeId = subId + 1;
			if (shapeId > 0xFFFF) return "The file has no free character ids left.";

			byte fill = 0x41;
			foreach (Icon i in GetIcons()) { int f = StandardFillType(i); if (f >= 0) { fill = (byte)f; } }

			byte[] subData = new byte[12];
			PutU16(subData, 0, subId);
			PutU16(subData, 2, textureId);
			PutU16(subData, 4, x);
			PutU16(subData, 6, y);
			PutU16(subData, 8, x + width);
			PutU16(subData, 10, y + height);
			Tag sub = new Tag { Code = 1008, Data = subData, LongHeader = LongStyle(1008, Tags, 12) };
			byte[] shapeData = BuildIconShape(shapeId, subId, width, height, fill);
			Tag shape = new Tag { Code = 2, Data = shapeData, LongHeader = LongStyle(2, Tags, shapeData.Length) };
			Tags.Insert(SpriteIndex, shape);
			Tags.Insert(SpriteIndex, sub);
			SpriteIndex += 2;
			SubImages[subId] = sub;
			Shapes[shapeId] = shape;

			int depth = 1;
			Tag lastPlace = SpriteTags().LastOrDefault(t => t.Code == 26 && t.Data.Length >= 3);
			if (lastPlace != null) depth = BitConverter.ToUInt16(lastPlace.Data, 1);
			byte[] labelData = Encoding.ASCII.GetBytes(name + "\0");
			byte[] placeData = { 0x02, (byte)depth, (byte)(depth >> 8), (byte)shapeId, (byte)(shapeId >> 8) };
			Frame f2 = new Frame();
			f2.Tags.Add(new Tag { Code = 43, Data = labelData, LongHeader = LongStyle(43, SpriteTags(), labelData.Length) });
			f2.Tags.Add(new Tag { Code = 26, Data = placeData, LongHeader = LongStyle(26, SpriteTags(), placeData.Length) });
			f2.Tags.Add(new Tag { Code = 1, Data = new byte[0] });
			Frames.Add(f2);
			FixPlacements();
			return null;
		}

		// Removes an icon's frame, and its shape and sub-image when nothing else uses them.
		public void DeleteIcon(Icon icon)
		{
			Frames.Remove(icon.Frame);
			if (icon.ShapeId >= 0 && !IsCharacterUsed(icon.ShapeId))
			{
				Tag shape;
				if (Shapes.TryGetValue(icon.ShapeId, out shape))
				{
					RemoveTopTag(shape);
					Shapes.Remove(icon.ShapeId);
					if (icon.SubImageId >= 0 && !Shapes.Values.Any(s => ShapeBitmapIds(s).Contains(icon.SubImageId)))
					{
						Tag sub;
						if (SubImages.TryGetValue(icon.SubImageId, out sub)) { RemoveTopTag(sub); SubImages.Remove(icon.SubImageId); }
					}
				}
			}
			FixPlacements();
		}

		private void RemoveTopTag(Tag t)
		{
			int i = Tags.IndexOf(t);
			if (i < 0) return;
			Tags.RemoveAt(i);
			if (i < SpriteIndex) SpriteIndex--;
		}

		private bool IsCharacterUsed(int id)
		{
			foreach (Tag t in Tags)
			{
				if (t.Code == 26 && PlacedCharacter(t) == id) return true;
				if (t.Code == 70 && t.Data.Length >= 6 && (t.Data[0] & 2) != 0 && BitConverter.ToUInt16(t.Data, 4) == id) return true;
				if (t.Code == 39 && t != Tags[SpriteIndex] && ReadTags(t.Data, 4, t.Data.Length).Any(x => x.Code == 26 && PlacedCharacter(x) == id)) return true;
				if (t.Code == 76 || t.Code == 56)
				{
					int count = BitConverter.ToUInt16(t.Data, 0), p = 2;
					for (int i = 0; i < count && p + 2 <= t.Data.Length; i++)
					{
						if (BitConverter.ToUInt16(t.Data, p) == id) return true;
						p = Array.IndexOf(t.Data, (byte)0, p + 2) + 1;
						if (p <= 0) break;
					}
				}
			}
			return SpriteTags().Any(t => t.Code == 26 && PlacedCharacter(t) == id);
		}

		// A PlaceObject2 that puts a character on a depth already in use must have the Move flag, and one on an
		// empty depth must not. After frames are added or removed this sets that flag again for every frame.
		public void FixPlacements()
		{
			HashSet<int> used = new HashSet<int>();
			foreach (Tag t in SpriteTags())
			{
				if (t.Code == 26 && t.Data.Length >= 3)
				{
					int depth = BitConverter.ToUInt16(t.Data, 1);
					if ((t.Data[0] & 2) != 0)
					{
						if (used.Contains(depth)) t.Data[0] |= 1; else t.Data[0] &= 0xFE;
						used.Add(depth);
					}
				}
				else if (t.Code == 28 && t.Data.Length >= 2) used.Remove(BitConverter.ToUInt16(t.Data, 0));
				else if (t.Code == 5 && t.Data.Length >= 4) used.Remove(BitConverter.ToUInt16(t.Data, 2));
			}
		}

		private string CheckName(string name, Frame self)
		{
			if (string.IsNullOrWhiteSpace(name)) return "Enter a name for the icon.";
			if (name.Any(c => c < 0x21 || c > 0x7E)) return "Use only letters, numbers and symbols (no spaces) in the name.";
			if (Frames.Any(f => f != self && f.Label == name)) return "Another icon is already called \"" + name + "\".";
			return null;
		}

		private void SetLabel(Frame f, string name)
		{
			byte[] data = Encoding.ASCII.GetBytes(name + "\0");
			Tag label = f.Tags.FirstOrDefault(t => t.Code == 43);
			if (label != null) { label.Data = data; return; }
			f.Tags.Insert(0, new Tag { Code = 43, Data = data, LongHeader = LongStyle(43, SpriteTags(), data.Length) });
		}

		public void SetTextureSize(Texture tex, int width, int height)
		{
			PutU16(tex.Tag.Data, 6, width);
			PutU16(tex.Tag.Data, 8, height);
		}

		public void SetTextureFileName(Texture tex, string fileName)
		{
			byte[] d = tex.Tag.Data;
			int nameAt = 11 + d[10];
			byte[] name = Encoding.ASCII.GetBytes(fileName);
			int oldEnd = nameAt + 1 + d[nameAt];
			byte[] n = new byte[nameAt + 1 + name.Length + Math.Max(0, d.Length - oldEnd)];
			Array.Copy(d, 0, n, 0, nameAt);
			n[nameAt] = (byte)name.Length;
			Array.Copy(name, 0, n, nameAt + 1, name.Length);
			if (oldEnd < d.Length) Array.Copy(d, oldEnd, n, nameAt + 1 + name.Length, d.Length - oldEnd);
			tex.Tag.Data = n;
		}

		// External images have their own ids, apart from character ids (texture 1 and shape 1 can both exist).
		public int NextTextureId() { return Textures.Count == 0 ? 0 : Textures.Max(t => t.Id) + 1; }

		// Adds a DDS atlas entry after the last one, copying the format fields of the first.
		public Texture AddTexture(string fileName, int width, int height)
		{
			int id = NextTextureId();
			byte[] name = Encoding.ASCII.GetBytes(fileName);
			byte[] d = new byte[12 + name.Length];
			Texture first = Textures.FirstOrDefault();
			if (first != null) Array.Copy(first.Tag.Data, 2, d, 2, 4); else { d[2] = 9; d[4] = 0x0E; }
			PutU16(d, 0, id);
			PutU16(d, 6, width);
			PutU16(d, 8, height);
			d[10] = 0;
			d[11] = (byte)name.Length;
			Array.Copy(name, 0, d, 12, name.Length);
			Tag t = new Tag { Code = 1009, Data = d, LongHeader = LongStyle(1009, Tags, d.Length) };
			int at = first == null ? 0 : Tags.IndexOf(Textures.Last().Tag) + 1;
			Tags.Insert(at, t);
			if (at <= SpriteIndex) SpriteIndex++;
			Texture tex = new Texture { Tag = t };
			Textures.Add(tex);
			return tex;
		}

		// ------------------------------------------------------------------ checks

		// Checks a written file: it reads back, sizes match, every icon points at a texture and every
		// character a frame places was defined before the icon list. Returns a problem, or null.
		public static string Verify(byte[] written, GfxIconFile expected)
		{
			GfxIconFile g;
			try { g = Read(written); }
			catch (Exception ex) { return "The saved data does not read back: " + ex.Message; }
			if (g.Signature[0] != 'C' && BitConverter.ToInt32(written, 4) != written.Length) return "The file size in the header is wrong.";
			List<Icon> a = expected.GetIcons(), b = g.GetIcons();
			if (a.Count != b.Count) return "The saved file has " + b.Count + " icons instead of " + a.Count + ".";
			for (int i = 0; i < a.Count; i++)
			{
				if (a[i].Name != b[i].Name || a[i].SubImageId != b[i].SubImageId || a[i].X1 != b[i].X1 || a[i].Y1 != b[i].Y1 || a[i].X2 != b[i].X2 || a[i].Y2 != b[i].Y2 || a[i].TextureId != b[i].TextureId)
					return "Icon " + (i + 1) + " (" + a[i].Name + ") did not save correctly.";
				if (b[i].HasArea && !g.Textures.Any(t => t.Id == b[i].TextureId)) return "Icon \"" + b[i].Name + "\" uses a texture that is not in the file.";
			}
			HashSet<int> defined = new HashSet<int>();
			for (int i = 0; i < g.SpriteIndex; i++)
			{
				Tag t = g.Tags[i];
				if (t.Data.Length >= 2 && DefinesCharacter(t.Code))
				{
					int id = BitConverter.ToUInt16(t.Data, 0);
					if (!defined.Add(id)) return "Character id " + id + " is defined twice.";
				}
			}
			if (g.Textures.Select(t => t.Id).Distinct().Count() != g.Textures.Count) return "Two textures have the same id.";
			if (g.Textures.Select(t => t.FileName.ToLowerInvariant()).Distinct().Count() != g.Textures.Count) return "Two textures have the same file name.";
			foreach (Frame f in g.Frames)
			{
				int id = f.ShapeId;
				if (id >= 0 && !defined.Contains(id)) return "Icon \"" + f.Label + "\" places a shape that is not defined before the icon list.";
			}
			return null;
		}

		// ------------------------------------------------------------------ helpers

		private static void PutU16(byte[] b, int at, int v) { b[at] = (byte)v; b[at + 1] = (byte)(v >> 8); }

		private static string ReadCString(byte[] b, int at)
		{
			int end = Array.IndexOf(b, (byte)0, at);
			if (end < 0) end = b.Length;
			return Encoding.ASCII.GetString(b, at, end - at);
		}

		private static string ReadPString(byte[] b, int at)
		{
			if (at >= b.Length) return "";
			int len = Math.Min(b[at], b.Length - at - 1);
			return Encoding.ASCII.GetString(b, at + 1, len);
		}

		private class BitReader
		{
			private readonly byte[] b;
			public int Pos;
			private int bit;
			public BitReader(byte[] data, int pos) { b = data; Pos = pos; }
			public int U(int n)
			{
				int v = 0;
				for (int i = 0; i < n; i++)
				{
					v = (v << 1) | ((b[Pos] >> (7 - bit)) & 1);
					if (++bit == 8) { bit = 0; Pos++; }
				}
				return v;
			}
			public void Align() { if (bit != 0) { bit = 0; Pos++; } }
			public void SkipRect() { int n = U(5); U(n); U(n); U(n); U(n); Align(); }
			public void SkipMatrix()
			{
				if (U(1) == 1) { int n = U(5); U(n); U(n); }
				if (U(1) == 1) { int n = U(5); U(n); U(n); }
				int t = U(5); U(t); U(t);
				Align();
			}
		}

		private class BitWriter
		{
			private readonly List<byte> o = new List<byte>();
			private int acc, n;
			public void Bits(int v, int count)
			{
				for (int i = count - 1; i >= 0; i--)
				{
					acc = (acc << 1) | ((v >> i) & 1);
					if (++n == 8) { o.Add((byte)acc); acc = 0; n = 0; }
				}
			}
			public void Signed(int v, int count) { Bits(count == 0 ? 0 : v & (int)((1L << count) - 1), count); }
			public void Align() { if (n != 0) { o.Add((byte)(acc << (8 - n))); acc = 0; n = 0; } }
			public byte[] ToArray() { return o.ToArray(); }
		}
	}
}
