using System;
using System.Collections.Generic;

namespace NSUNS4_Character_Manager.Misc
{
    internal enum Nus3FieldKind { Float, Int }

    /// <summary>One editable 4-byte value inside a NUS3BANK sound (TONE) entry.</summary>
    internal sealed class Nus3ToneField
    {
        public string Group = "";
        public string Name = "";
        public string Description = "";
        public Nus3FieldKind Kind;
        public bool Known = true;
        public bool ReadOnly;
        public int Offset;

        public string Format(byte[] record)
        {
            if (Kind == Nus3FieldKind.Float)
                return BitConverter.ToSingle(record, Offset).ToString("0.######", System.Globalization.CultureInfo.InvariantCulture);
            return BitConverter.ToInt32(record, Offset).ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        public bool TryWrite(byte[] record, string text)
        {
            text = (text ?? "").Trim().Replace(',', '.');
            if (Kind == Nus3FieldKind.Float)
            {
                float f;
                if (!float.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out f))
                    return false;
                Array.Copy(BitConverter.GetBytes(f), 0, record, Offset, 4);
                return true;
            }
            int i;
            if (!int.TryParse(text, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out i))
                return false;
            Array.Copy(BitConverter.GetBytes(i), 0, record, Offset, 4);
            return true;
        }
    }

    /// <summary>
    /// Reads the values of a NUS3BANK sound entry. An entry starts with a template index and
    /// one or more bit masks; each set bit adds one value, in the order the game's tone reader
    /// (Storm 4 1.07, sub_140E5CFE0) reads them. Meanings come from the game's playback code.
    /// </summary>
    internal static class Nus3ToneRecord
    {
        private const string GroupLevel = "Volume and pitch";
        private const string GroupFilter = "Filters";
        private const string GroupOutput = "Speaker output";
        private const string GroupTiming = "Timing";
        private const string GroupRouting = "Routing";
        private const string GroupData = "Sound data info";
        private const string GroupOther = "Other (purpose not identified)";
        private const string GroupUnused = "Unused";

        private const string NotIdentified = "The game reads this value, but what it changes was not identified. Saved as entered.";
        private const string NotUsed = "The game reads past this value without using it. Saved as entered.";

        private sealed class Def
        {
            public string Group, Name, Description;
            public Nus3FieldKind Kind;
            public bool Known = true;
            public Def(string group, string name, Nus3FieldKind kind, string description, bool known = true)
            {
                Group = group; Name = name; Kind = kind; Description = description; Known = known;
            }
        }

        private static readonly Dictionary<int, Def> Mask0 = new Dictionary<int, Def>
        {
            { 2, new Def(GroupLevel, "Volume (dB)", Nus3FieldKind.Float, "Volume in decibels. 0 plays the sound as recorded; -6 is about half as loud. Same value as Volume on the Sound tab.") },
            { 3, new Def(GroupUnused, "Volume offset (not applied)", Nus3FieldKind.Float, "The game only reports this value in its sound status; it never changes playback. Saved as entered.", false) },
            { 4, new Def(GroupLevel, "Pitch (cents)", Nus3FieldKind.Float, "100 cents = 1 semitone. -1200 plays one octave lower, 1200 one octave higher. 0 = unchanged.") },
            { 5, new Def(GroupFilter, "Low-pass filter (0-1)", Nus3FieldKind.Float, "1 = off. Lower values cut high frequencies (muffled sound): 0.5 cuts above about 630 Hz.") },
            { 6, new Def(GroupFilter, "High-pass filter (0-1)", Nus3FieldKind.Float, "1 = off. Lower values cut low frequencies (thin sound).") },
            { 7, new Def(GroupOutput, "Extra speaker level (dB)", Nus3FieldKind.Float, "Level used in the speaker panning step. -90 = off (stock value). Which speaker it feeds was not confirmed.") },
            { 8, new Def(GroupOutput, "Pan", Nus3FieldKind.Float, "Panning position passed to the speaker mix. 0 = centre (stock value).") },
            { 9, new Def(GroupOutput, "Pan amount (0-1)", Nus3FieldKind.Float, "How strongly Pan is applied, limited to 0-1. Stock value 1.") },
            { 10, new Def(GroupTiming, "Fade in (ms)", Nus3FieldKind.Int, "Fade-in time when the sound starts, in milliseconds. Stock value 0.") },
            { 11, new Def(GroupTiming, "Fade out (ms)", Nus3FieldKind.Int, "Fade-out time when the sound is stopped, in milliseconds. Stock value 20.") },
            { 12, new Def(GroupTiming, "Start delay (ms)", Nus3FieldKind.Int, "Waits this many milliseconds before the sound starts. Stock value 0.") },
            { 13, new Def(GroupOther, "Mode (1-5)", Nus3FieldKind.Int, "The game stores this minus 1 (values outside 1-5 become 2). " + NotIdentified + " Stock value 3.", false) },
            { 16, new Def(GroupOther, "Group ID", Nus3FieldKind.Int, NotIdentified + " Stock values 9 and 10.", false) },
            { 17, new Def(GroupUnused, "Unused", Nus3FieldKind.Float, NotUsed + " Stock value 1.", false) },
            { 18, new Def(GroupLevel, "Doppler amount", Nus3FieldKind.Float, "How much the pitch changes when the sound moves (Doppler effect). 1 = normal, 0 = none.") },
            { 21, new Def(GroupOther, "Control set", Nus3FieldKind.Int, "-1 = none. Otherwise the game gives the sound its own set of live adjustments. Stock values 0-12.", false) },
            { 26, new Def(GroupOther, "Value 26", Nus3FieldKind.Int, NotIdentified + " Stock value -1.", false) },
        };

        private static readonly Dictionary<int, Def> Mask1 = new Dictionary<int, Def>
        {
            { 0, new Def(GroupData, "Sample rate (Hz)", Nus3FieldKind.Int, "Should match the sound data. The game uses it with Length to work out the sound's length.") },
            { 1, new Def(GroupData, "Channels", Nus3FieldKind.Int, "Should match the sound data (1 = mono, 2 = stereo).") },
            { 2, new Def(GroupData, "Length (samples)", Nus3FieldKind.Int, "Should match the sound data. Length in seconds = Length / Sample rate.") },
            { 3, new Def(GroupData, "Loop start (samples)", Nus3FieldKind.Int, "Copy of the loop start stored in the sound data. 0 = no loop.") },
            { 4, new Def(GroupData, "Loop end (samples)", Nus3FieldKind.Int, "Copy of the loop end stored in the sound data.") },
            { 6, new Def(GroupTiming, "Extra start delay", Nus3FieldKind.Int, "Added to the start position the game uses when the delayed sound begins. Rarely used.", false) },
            { 7, new Def(GroupOther, "Value 1-7", Nus3FieldKind.Int, "The game stores this plus 1 and checks it when the sound starts. " + NotIdentified, false) },
        };

        public static List<Nus3ToneField> Parse(byte[] r)
        {
            var fields = new List<Nus3ToneField>();
            int o = 4;
            var masks = new List<uint>();
            while (true)
            {
                if (o + 4 > r.Length) throw new InvalidOperationException("The sound entry ends inside its masks.");
                uint m = BitConverter.ToUInt32(r, o); masks.Add(m); o += 4;
                if ((m & 0x80000000) == 0) break;
            }

            uint m0 = masks[0];
            for (int bit = 0; bit <= 30; bit++)
            {
                if (((m0 >> bit) & 1) == 0) continue;
                if (bit == 0)
                {
                    int len = r[o];
                    o += len == 0xFF ? 4 : (len + 4) & ~3;
                }
                else if (bit == 1)
                {
                    int size = BitConverter.ToInt32(r, o + 4);
                    o += 8 + size;
                }
                else if (bit == 14 || bit == 19)
                {
                    int count = BitConverter.ToInt32(r, o); o += 4;
                    for (int i = 0; i < count; i++, o += 4)
                    {
                        if (bit == 14)
                            Add(fields, r, o, GroupRouting, "Category " + (i + 1), Nus3FieldKind.Int, "Sound category ID. The category's level adjustments are added to this sound's effect sends.", true);
                        else
                            Add(fields, r, o, GroupOther, "List 19 value " + (i + 1), Nus3FieldKind.Int, NotIdentified, false);
                    }
                }
                else if (bit == 15)
                {
                    int count = BitConverter.ToInt32(r, o); o += 4;
                    for (int i = 0; i < count; i++, o += 8)
                    {
                        Add(fields, r, o, GroupRouting, "Effect send " + (i + 1) + ": bus", Nus3FieldKind.Int, "Which effect bus (for example reverb) this send goes to.", true);
                        Add(fields, r, o + 4, GroupRouting, "Effect send " + (i + 1) + ": level (dB)", Nus3FieldKind.Float, "How much of the sound goes to that bus. -90 = off, 0 = full.", true);
                    }
                }
                else
                {
                    Def d;
                    if (!Mask0.TryGetValue(bit, out d))
                        d = new Def(GroupOther, "Value " + bit, Nus3FieldKind.Int, NotIdentified, false);
                    AddDef(fields, r, o, d); o += 4;
                }
            }

            if (masks.Count > 1)
            {
                uint m1 = masks[1];
                for (int bit = 0; bit <= 14; bit++)
                {
                    if (((m1 >> bit) & 1) == 0) continue;
                    if (bit == 8)
                    {
                        int count = BitConverter.ToInt32(r, o);
                        o += 4 + 4 * count;
                        continue;
                    }
                    Def d;
                    if (!Mask1.TryGetValue(bit, out d))
                        d = new Def(GroupOther, "Value 2-" + bit, Nus3FieldKind.Int, NotIdentified, false);
                    AddDef(fields, r, o, d); o += 4;
                }
            }

            if (o != r.Length)
                throw new InvalidOperationException("The sound entry's size does not match its masks.");
            return fields;
        }

        private static void AddDef(List<Nus3ToneField> fields, byte[] r, int offset, Def d)
        {
            Add(fields, r, offset, d.Group, d.Name, d.Kind, d.Description, d.Known);
        }

        private static void Add(List<Nus3ToneField> fields, byte[] r, int offset, string group, string name, Nus3FieldKind kind, string description, bool known)
        {
            if (offset + 4 > r.Length)
                throw new InvalidOperationException("The sound entry ends inside its values.");
            fields.Add(new Nus3ToneField { Group = group, Name = name, Kind = kind, Description = description, Known = known, Offset = offset });
        }
    }
}
