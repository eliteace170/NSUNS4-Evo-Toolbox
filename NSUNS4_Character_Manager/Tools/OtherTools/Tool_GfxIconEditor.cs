using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace NSUNS4_Character_Manager
{
	// Adds and edits icons in Scaleform GFX icon atlases, mainly ui/flash/OTHER/charicon_s/charicon_s.gfx
	// (the character icons of the select screen). See GfxIconFile for the format.
	public partial class Tool_GfxIconEditor : Form
	{
		private GfxIconFile gfx;
		private string filePath = "";
		private bool dirty;
		private List<GfxIconFile.Icon> icons = new List<GfxIconFile.Icon>();
		private List<int> shown = new List<int>();
		private int previewTextureId = -1;
		private readonly Dictionary<string, Bitmap> pictures = new Dictionary<string, Bitmap>(StringComparer.OrdinalIgnoreCase);
		private bool loading;
		private bool dragging;
		private Point dragStart, dragNow;

		public Tool_GfxIconEditor()
		{
			InitializeComponent();
			UpdateState();
		}

		// ------------------------------------------------------------------ file

		public void OpenFile(string path = "")
		{
			if (!ConfirmDiscard()) return;
			if (path == "")
			{
				using (OpenFileDialog o = new OpenFileDialog { Filter = "GFX icon file (*.gfx)|*.gfx|All files (*.*)|*.*" })
				{
					if (o.ShowDialog() != DialogResult.OK) return;
					path = o.FileName;
				}
			}
			GfxIconFile g;
			try { g = GfxIconFile.Read(File.ReadAllBytes(path)); }
			catch (Exception ex)
			{
				MessageBox.Show("This file could not be opened.\n\n" + ex.Message, "GFX Icon Editor", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			gfx = g;
			filePath = path;
			dirty = false;
			ClearPictures();
			previewTextureId = gfx.Textures.Count > 0 ? gfx.Textures[0].Id : -1;
			searchBox.Text = "";
			RefreshAll(0);
		}

		private bool SaveFile(string path)
		{
			byte[] bytes;
			try { bytes = gfx.Write(); }
			catch (Exception ex)
			{
				MessageBox.Show("The file could not be built.\n\n" + ex.Message, "GFX Icon Editor", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
			}
			string problem = GfxIconFile.Verify(bytes, gfx);
			if (problem != null)
			{
				MessageBox.Show("Nothing was written because the check failed:\n\n" + problem, "GFX Icon Editor", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
			}
			try
			{
				File.WriteAllBytes(path, bytes);
				if (!File.ReadAllBytes(path).SequenceEqual(bytes)) throw new IOException("The file on disk does not match what was written.");
			}
			catch (Exception ex)
			{
				MessageBox.Show("The file could not be saved.\n\n" + ex.Message, "GFX Icon Editor", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
			}
			filePath = path;
			dirty = false;
			UpdateState();
			statusLabel.Text = "Saved " + Path.GetFileName(path) + " (" + icons.Count + " icons).";
			return true;
		}

		private bool ConfirmDiscard()
		{
			if (gfx == null || !dirty) return true;
			DialogResult r = MessageBox.Show("Save the changes to " + Path.GetFileName(filePath) + "?", "GFX Icon Editor", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
			if (r == DialogResult.Cancel) return false;
			if (r == DialogResult.Yes) return SaveFile(filePath);
			return true;
		}

		private void openMenuItem_Click(object sender, EventArgs e) { OpenFile(); }

		private void saveMenuItem_Click(object sender, EventArgs e) { if (gfx != null) SaveFile(filePath); }

		private void saveAsMenuItem_Click(object sender, EventArgs e)
		{
			if (gfx == null) return;
			using (SaveFileDialog s = new SaveFileDialog { Filter = "GFX icon file (*.gfx)|*.gfx", FileName = Path.GetFileName(filePath), InitialDirectory = Path.GetDirectoryName(filePath) })
				if (s.ShowDialog() == DialogResult.OK) SaveFile(s.FileName);
		}

		private void closeMenuItem_Click(object sender, EventArgs e)
		{
			if (!ConfirmDiscard()) return;
			gfx = null;
			filePath = "";
			dirty = false;
			ClearPictures();
			RefreshAll(-1);
		}

		private void Tool_GfxIconEditor_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (!ConfirmDiscard()) { e.Cancel = true; return; }
			ClearPictures();
		}

		// ------------------------------------------------------------------ lists

		private void RefreshAll(int selectIcon)
		{
			loading = true;
			icons = gfx == null ? new List<GfxIconFile.Icon>() : gfx.GetIcons();

			textureCombo.Items.Clear();
			texturesGrid.Rows.Clear();
			if (gfx != null)
			{
				foreach (GfxIconFile.Texture t in gfx.Textures)
				{
					textureCombo.Items.Add(t.FileName);
					int row = texturesGrid.Rows.Add(t.FileName, t.Width, t.Height, FindPicture(t) != null ? "Found" : "Not found");
					texturesGrid.Rows[row].Tag = t;
				}
			}
			loading = false;
			FillIconList(selectIcon);
			UpdateState();
		}

		private void FillIconList(int selectIcon)
		{
			loading = true;
			string filter = searchBox.Text.Trim();
			shown.Clear();
			iconList.BeginUpdate();
			iconList.Items.Clear();
			for (int i = 0; i < icons.Count; i++)
			{
				if (filter != "" && icons[i].Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
				shown.Add(i);
				iconList.Items.Add(DisplayName(i));
			}
			iconList.EndUpdate();
			countLabel.Text = filter == "" ? icons.Count + " icons" : shown.Count + " of " + icons.Count + " icons";
			loading = false;
			int at = shown.IndexOf(selectIcon);
			if (at >= 0) iconList.SelectedIndex = at;
			else if (iconList.Items.Count > 0 && selectIcon >= 0) iconList.SelectedIndex = 0;
			else ShowIconFields(null);
		}

		private string DisplayName(int i)
		{
			GfxIconFile.Icon icon = icons[i];
			string name = icon.Name == "" ? "(frame " + (i + 1) + ")" : icon.Name;
			return icon.HasArea ? name : name + "  (no picture)";
		}

		private GfxIconFile.Icon SelectedIcon
		{
			get { int i = iconList.SelectedIndex; return i >= 0 && i < shown.Count ? icons[shown[i]] : null; }
		}

		private void searchBox_TextChanged(object sender, EventArgs e)
		{
			GfxIconFile.Icon sel = SelectedIcon;
			FillIconList(sel == null ? -1 : icons.IndexOf(sel));
		}

		private void iconList_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!loading) ShowIconFields(SelectedIcon);
		}

		private void ShowIconFields(GfxIconFile.Icon icon)
		{
			loading = true;
			if (icon != null)
			{
				nameBox.Text = icon.Name;
				if (icon.HasArea)
				{
					int ti = gfx.Textures.FindIndex(t => t.Id == icon.TextureId);
					if (ti >= 0) textureCombo.SelectedIndex = ti;
					SetArea(icon.X1, icon.Y1, icon.X2 - icon.X1, icon.Y2 - icon.Y1);
					previewTextureId = icon.TextureId;
				}
			}
			loading = false;
			UpdateState();
			previewBox.Invalidate();
		}

		private void SetArea(int x, int y, int w, int h)
		{
			xBox.Value = Clamp(x, xBox);
			yBox.Value = Clamp(y, yBox);
			widthBox.Value = Clamp(w, widthBox);
			heightBox.Value = Clamp(h, heightBox);
		}

		private static decimal Clamp(int v, NumericUpDown box) { return Math.Max(box.Minimum, Math.Min(box.Maximum, v)); }

		private void UpdateState()
		{
			bool open = gfx != null;
			GfxIconFile.Icon icon = SelectedIcon;
			saveMenuItem.Enabled = saveAsMenuItem.Enabled = closeMenuItem.Enabled = open;
			iconGroup.Enabled = textureGroup.Enabled = searchBox.Enabled = open && gfx.Textures.Count > 0;
			saveIconButton.Enabled = icon != null && icon.HasArea;
			deleteButton.Enabled = icon != null && icons.Count > 1;
			Text = open ? "GFX Icon Editor - " + Path.GetFileName(filePath) + (dirty ? " *" : "") : "GFX Icon Editor";
			if (open) statusLabel.Text = Path.GetFileName(filePath) + ": " + icons.Count + " icons, " + gfx.Textures.Count + " textures" + (dirty ? " (not saved)" : "");
			else statusLabel.Text = "Open a GFX icon file (charicon_s.gfx).";
		}

		private void MarkDirty()
		{
			dirty = true;
			UpdateState();
		}

		// ------------------------------------------------------------------ icon buttons

		private int SelectedTextureId { get { int i = textureCombo.SelectedIndex; return i >= 0 ? gfx.Textures[i].Id : -1; } }

		private void saveIconButton_Click(object sender, EventArgs e)
		{
			GfxIconFile.Icon icon = SelectedIcon;
			if (icon == null || SelectedTextureId < 0) return;
			int users = gfx.FramesUsingShape(icon.ShapeId);
			if (users > 1 && MessageBox.Show("This picture is also shown by " + (users - 1) + " other icon(s). They will change too. Continue?", "Save icon", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
			if (!AreaInsideTexture()) return;
			string err = gfx.UpdateIcon(icon, nameBox.Text.Trim(), SelectedTextureId, (int)xBox.Value, (int)yBox.Value, (int)widthBox.Value, (int)heightBox.Value);
			if (err != null) { MessageBox.Show(err, "Save icon", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
			int index = icons.IndexOf(icon);
			MarkDirty();
			RefreshIconsKeep(index);
		}

		private void addIconButton_Click(object sender, EventArgs e)
		{
			if (gfx == null || SelectedTextureId < 0) return;
			if (!AreaInsideTexture()) return;
			string err = gfx.AddIcon(nameBox.Text.Trim(), SelectedTextureId, (int)xBox.Value, (int)yBox.Value, (int)widthBox.Value, (int)heightBox.Value);
			if (err != null) { MessageBox.Show(err, "Add icon", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
			MarkDirty();
			searchBox.Text = "";
			RefreshIconsKeep(gfx.Frames.Count - 1);
		}

		private void deleteButton_Click(object sender, EventArgs e)
		{
			GfxIconFile.Icon icon = SelectedIcon;
			if (icon == null) return;
			if (MessageBox.Show("Delete the icon \"" + icon.Name + "\"? Nothing changes on disk until you save.", "Delete icon", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
			int index = icons.IndexOf(icon);
			gfx.DeleteIcon(icon);
			MarkDirty();
			RefreshIconsKeep(Math.Min(index, gfx.Frames.Count - 1));
		}

		private void RefreshIconsKeep(int index)
		{
			icons = gfx.GetIcons();
			FillIconList(index);
			UpdateState();
		}

		// Warns when the area goes past the edge of its texture.
		private bool AreaInsideTexture()
		{
			GfxIconFile.Texture t = gfx.Textures[textureCombo.SelectedIndex];
			if (xBox.Value + widthBox.Value <= t.Width && yBox.Value + heightBox.Value <= t.Height) return true;
			return MessageBox.Show("The area goes past the edge of " + t.FileName + " (" + t.Width + " x " + t.Height + "). Use it anyway?", "GFX Icon Editor", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
		}

		private void areaBox_ValueChanged(object sender, EventArgs e)
		{
			if (!loading) previewBox.Invalidate();
		}

		private void textureCombo_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (loading || textureCombo.SelectedIndex < 0) return;
			previewTextureId = gfx.Textures[textureCombo.SelectedIndex].Id;
			previewBox.Invalidate();
		}

		// ------------------------------------------------------------------ textures

		private void texturesGrid_SelectionChanged(object sender, EventArgs e)
		{
			if (loading || texturesGrid.SelectedRows.Count == 0) return;
			GfxIconFile.Texture t = texturesGrid.SelectedRows[0].Tag as GfxIconFile.Texture;
			if (t == null) return;
			previewTextureId = t.Id;
			previewBox.Invalidate();
		}

		private void texturesGrid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			DataGridViewRow row = texturesGrid.Rows[e.RowIndex];
			GfxIconFile.Texture t = row.Tag as GfxIconFile.Texture;
			if (t == null) return;
			string text = Convert.ToString(row.Cells[e.ColumnIndex].Value).Trim();
			if (e.ColumnIndex == fileColumn.Index)
			{
				if (text == "" || text.Any(c => c < 0x20 || c > 0x7E) || text.Length > 255)
					MessageBox.Show("Enter a file name using plain letters, numbers and symbols, e.g. charicon_s_I50.dds.", "Textures", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				else if (text != t.FileName)
				{
					gfx.SetTextureFileName(t, text);
					MarkDirty();
				}
			}
			else
			{
				int v;
				if (!int.TryParse(text, out v) || v < 1 || v > 65535)
					MessageBox.Show("Enter a size from 1 to 65535.", "Textures", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				else if (e.ColumnIndex == widthColumn.Index && v != t.Width) { gfx.SetTextureSize(t, v, t.Height); MarkDirty(); }
				else if (e.ColumnIndex == heightColumn.Index && v != t.Height) { gfx.SetTextureSize(t, t.Width, v); MarkDirty(); }
			}
			GfxIconFile.Icon sel = SelectedIcon;
			RefreshAll(sel == null ? -1 : icons.IndexOf(sel));
		}

		private void addTextureButton_Click(object sender, EventArgs e)
		{
			if (gfx == null) return;
			string name = newTextureNameBox.Text.Trim();
			if (name == "")
			{
				MessageBox.Show("Type the new texture's file name in the box above the button, e.g. " + Path.GetFileNameWithoutExtension(filePath) + "_I50.dds.", "Add texture", MessageBoxButtons.OK, MessageBoxIcon.Information);
				newTextureNameBox.Focus();
				return;
			}
			if (!name.EndsWith(".dds", StringComparison.OrdinalIgnoreCase)) name += ".dds";
			if (name.Any(c => c < 0x21 || c > 0x7E) || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.Length > 255)
			{
				MessageBox.Show("Use only letters, numbers and symbols that are allowed in file names (no spaces).", "Add texture", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			if (gfx.Textures.Any(x => string.Equals(x.FileName, name, StringComparison.OrdinalIgnoreCase)))
			{
				MessageBox.Show("This file already has a texture called " + name + ".", "Add texture", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			GfxIconFile.Texture first = gfx.Textures.FirstOrDefault();
			gfx.AddTexture(name, first != null ? first.Width : 1024, first != null ? first.Height : 1024);
			newTextureNameBox.Text = "";
			MarkDirty();
			GfxIconFile.Icon sel = SelectedIcon;
			RefreshAll(sel == null ? -1 : icons.IndexOf(sel));
			texturesGrid.CurrentCell = texturesGrid.Rows[texturesGrid.Rows.Count - 1].Cells[0];
			previewTextureId = gfx.Textures[gfx.Textures.Count - 1].Id;
			previewBox.Invalidate();
			MessageBox.Show("Added " + name + ". Put the picture in the game as " + Path.ChangeExtension(name, ".xfbin") + " next to " + Path.GetFileName(filePath) + ".", "Add texture", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		// ------------------------------------------------------------------ preview

		private GfxIconFile.Texture PreviewTexture
		{
			get { return gfx == null ? null : gfx.Textures.FirstOrDefault(t => t.Id == previewTextureId); }
		}

		// Looks for the atlas next to the GFX: the .dds itself, or the xfbin of the same name that wraps it.
		private Bitmap FindPicture(GfxIconFile.Texture t)
		{
			string key = t.FileName;
			Bitmap bmp;
			if (pictures.TryGetValue(key, out bmp)) return bmp;
			string dir = Path.GetDirectoryName(filePath) ?? "";
			foreach (string candidate in new[] { Path.Combine(dir, key), Path.Combine(dir, Path.ChangeExtension(key, ".xfbin")) })
			{
				try
				{
					if (!File.Exists(candidate)) continue;
					bmp = DecodeDds(File.ReadAllBytes(candidate));
					if (bmp != null) break;
				}
				catch (Exception) { bmp = null; }
			}
			pictures[key] = bmp;
			return bmp;
		}

		// Decodes the first DDS in the data (DXT1/3/5 or 32-bit uncompressed).
		private static Bitmap DecodeDds(byte[] b)
		{
			int at = -1;
			for (int i = 0; i + 128 <= b.Length; i++)
				if (b[i] == 'D' && b[i + 1] == 'D' && b[i + 2] == 'S' && b[i + 3] == ' ' && BitConverter.ToInt32(b, i + 4) == 124) { at = i; break; }
			if (at < 0) return null;
			int height = BitConverter.ToInt32(b, at + 12), width = BitConverter.ToInt32(b, at + 16);
			if (width <= 0 || height <= 0 || width > 16384 || height > 16384) return null;
			string four = Encoding.ASCII.GetString(b, at + 84, 4);
			int bits = BitConverter.ToInt32(b, at + 88);
			int data = at + 128;
			byte[] pixels;
			if (four == "DXT1") pixels = Microsoft.Xna.Framework.Graphics.DxtUtil.DecompressDxt1(Slice(b, data, width * height / 2), width, height);
			else if (four == "DXT3") pixels = Microsoft.Xna.Framework.Graphics.DxtUtil.DecompressDxt3(Slice(b, data, width * height), width, height);
			else if (four == "DXT5") pixels = Microsoft.Xna.Framework.Graphics.DxtUtil.DecompressDxt5(Slice(b, data, width * height), width, height);
			else if (bits == 32 && data + width * height * 4 <= b.Length) pixels = Slice(b, data, width * height * 4);
			else return null;
			Bitmap bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);
			BitmapData bd = bmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, bmp.PixelFormat);
			Marshal.Copy(pixels, 0, bd.Scan0, width * height * 4);
			bmp.UnlockBits(bd);
			return bmp;
		}

		private static byte[] Slice(byte[] b, int at, int count)
		{
			byte[] o = new byte[count];
			Array.Copy(b, at, o, 0, Math.Max(0, Math.Min(count, b.Length - at)));
			return o;
		}

		private void ClearPictures()
		{
			foreach (Bitmap bmp in pictures.Values) if (bmp != null) bmp.Dispose();
			pictures.Clear();
		}

		// Where the texture is drawn in the preview, keeping its shape.
		private RectangleF TextureRect(GfxIconFile.Texture t)
		{
			Size c = previewBox.ClientSize;
			float scale = Math.Min((c.Width - 8f) / t.Width, (c.Height - 8f) / t.Height);
			if (scale <= 0) scale = 0.01f;
			float w = t.Width * scale, h = t.Height * scale;
			return new RectangleF((c.Width - w) / 2, (c.Height - h) / 2, w, h);
		}

		private RectangleF ToScreen(RectangleF area, GfxIconFile.Texture t, RectangleF tr)
		{
			float s = tr.Width / t.Width;
			return new RectangleF(tr.X + area.X * s, tr.Y + area.Y * s, area.Width * s, area.Height * s);
		}

		private Point ToTexture(Point p, GfxIconFile.Texture t)
		{
			RectangleF tr = TextureRect(t);
			float s = t.Width / tr.Width;
			int x = (int)Math.Round((p.X - tr.X) * s), y = (int)Math.Round((p.Y - tr.Y) * s);
			return new Point(Math.Max(0, Math.Min(t.Width, x)), Math.Max(0, Math.Min(t.Height, y)));
		}

		private void previewBox_Paint(object sender, PaintEventArgs e)
		{
			GfxIconFile.Texture t = PreviewTexture;
			if (t == null) return;
			Graphics g = e.Graphics;
			RectangleF tr = TextureRect(t);
			Bitmap bmp = FindPicture(t);
			string title = "Texture: " + t.FileName + " (" + t.Width + " x " + t.Height + ")";
			if (previewGroup.Text != title) previewGroup.Text = title;
			if (bmp != null)
			{
				using (HatchBrush checker = new HatchBrush(HatchStyle.LargeCheckerBoard, Color.FromArgb(70, 70, 70), Color.FromArgb(56, 56, 56)))
					g.FillRectangle(checker, tr);
				g.InterpolationMode = InterpolationMode.HighQualityBilinear;
				g.DrawImage(bmp, tr);
			}
			else
			{
				g.FillRectangle(Brushes.DimGray, tr);
				TextRenderer.DrawText(g, "Picture not found next to the GFX file:\n" + Path.ChangeExtension(t.FileName, ".xfbin"), Font, Rectangle.Round(tr), Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
			}
			g.SmoothingMode = SmoothingMode.None;
			using (Pen thin = new Pen(Color.FromArgb(150, 255, 255, 255)))
				foreach (GfxIconFile.Icon icon in icons)
					if (icon.HasArea && icon.TextureId == t.Id)
						g.DrawRectangle(thin, Rectangle.Round(ToScreen(new RectangleF(icon.X1, icon.Y1, icon.X2 - icon.X1, icon.Y2 - icon.Y1), t, tr)));
			if (SelectedTextureId == t.Id)
			{
				RectangleF area = ToScreen(new RectangleF((float)xBox.Value, (float)yBox.Value, (float)widthBox.Value, (float)heightBox.Value), t, tr);
				using (Pen sel = new Pen(Color.Orange, 2)) g.DrawRectangle(sel, Rectangle.Round(area));
			}
			if (dragging)
			{
				Rectangle r = DragRect();
				using (Pen band = new Pen(Color.DeepSkyBlue, 2) { DashStyle = DashStyle.Dash })
					g.DrawRectangle(band, Rectangle.Round(ToScreen(r, t, tr)));
			}
		}

		private Rectangle DragRect()
		{
			return Rectangle.FromLTRB(Math.Min(dragStart.X, dragNow.X), Math.Min(dragStart.Y, dragNow.Y), Math.Max(dragStart.X, dragNow.X), Math.Max(dragStart.Y, dragNow.Y));
		}

		private void previewBox_MouseDown(object sender, MouseEventArgs e)
		{
			GfxIconFile.Texture t = PreviewTexture;
			if (t == null || e.Button != MouseButtons.Left || !iconGroup.Enabled) return;
			dragging = true;
			dragStart = dragNow = ToTexture(e.Location, t);
		}

		private void previewBox_MouseMove(object sender, MouseEventArgs e)
		{
			GfxIconFile.Texture t = PreviewTexture;
			if (!dragging || t == null) return;
			dragNow = ToTexture(e.Location, t);
			previewBox.Invalidate();
		}

		private void previewBox_MouseUp(object sender, MouseEventArgs e)
		{
			GfxIconFile.Texture t = PreviewTexture;
			if (!dragging || t == null) return;
			dragging = false;
			dragNow = ToTexture(e.Location, t);
			Rectangle r = DragRect();
			if (r.Width < 3 && r.Height < 3)
			{
				// A click: select the smallest icon under the cursor.
				GfxIconFile.Icon hit = icons.Where(i => i.HasArea && i.TextureId == t.Id && dragNow.X >= i.X1 && dragNow.X < i.X2 && dragNow.Y >= i.Y1 && dragNow.Y < i.Y2)
					.OrderBy(i => (i.X2 - i.X1) * (i.Y2 - i.Y1)).FirstOrDefault();
				if (hit != null)
				{
					int index = icons.IndexOf(hit);
					if (!shown.Contains(index)) searchBox.Text = "";
					iconList.SelectedIndex = shown.IndexOf(index);
				}
			}
			else
			{
				int ti = gfx.Textures.IndexOf(t);
				loading = true;
				textureCombo.SelectedIndex = ti;
				SetArea(r.X, r.Y, Math.Max(1, r.Width), Math.Max(1, r.Height));
				loading = false;
			}
			previewBox.Invalidate();
		}
	}
}
