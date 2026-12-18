using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

// Data model for the skill effect editor (_x.xfbin). Each nuccChunkBinary in an _x file holds
// one Shift_JIS <Skill> XML document. Everything below follows ccSkillParser in Storm 4 1.07
// (sub_1407FE7CC and the tag handlers it calls): the tags and attributes listed here are the
// only ones the game reads, and the length limits are the sizes of the buffers it copies into.
namespace NSUNS4_Character_Manager
{
    internal static class SkillXml
    {
        internal static readonly Encoding ShiftJis = Encoding.GetEncoding(932);

        internal static int ByteLength(string text) { return ShiftJis.GetByteCount(text ?? ""); }

        internal static string Get(XmlElement element, string name)
        {
            return element != null && element.HasAttribute(name) ? element.GetAttribute(name) : "";
        }

        internal static IEnumerable<XmlElement> Elements(XmlNode parent, string name = null)
        {
            if (parent == null) return Enumerable.Empty<XmlElement>();
            return parent.ChildNodes.OfType<XmlElement>().Where(x => name == null || x.Name == name).ToList();
        }

        internal static XmlElement First(XmlNode parent, string name) { return Elements(parent, name).FirstOrDefault(); }

        // Indentation and line break of a node, taken from the whitespace in front of it.
        private static string LeadingWhitespace(XmlNode node)
        {
            XmlNode previous = node == null ? null : node.PreviousSibling;
            if (previous != null && (previous.NodeType == XmlNodeType.Whitespace || previous.NodeType == XmlNodeType.SignificantWhitespace))
                return previous.Value;
            return null;
        }

        private static string LineBreak(XmlDocument document)
        {
            string text = document.OuterXml;
            if (text.Contains("\r\n")) return "\r\n";
            if (text.Contains("\r")) return "\r";
            return "\n";
        }

        private static string ChildIndent(XmlElement parent)
        {
            XmlElement child = Elements(parent).LastOrDefault();
            string existing = LeadingWhitespace(child);
            if (existing != null) return existing;
            string own = LeadingWhitespace(parent) ?? LineBreak(parent.OwnerDocument);
            return own + "\t";
        }

        // Adds a child after the last element child (or after 'after'), keeping the file's indentation.
        internal static XmlElement Add(XmlElement parent, string name, XmlNode after = null)
        {
            XmlElement element = parent.OwnerDocument.CreateElement(name);
            Insert(parent, element, after);
            return element;
        }

        internal static void Insert(XmlElement parent, XmlNode node, XmlNode after = null)
        {
            XmlDocument document = parent.OwnerDocument;
            string indent = ChildIndent(parent);
            XmlNode reference = after ?? Elements(parent).LastOrDefault();
            if (reference == null)
            {
                string closing = LeadingWhitespace(parent) ?? LineBreak(document);
                parent.AppendChild(document.CreateWhitespace(indent));
                parent.AppendChild(node);
                parent.AppendChild(document.CreateWhitespace(closing));
                return;
            }
            XmlNode whitespace = document.CreateWhitespace(indent);
            parent.InsertAfter(whitespace, reference);
            parent.InsertAfter(node, whitespace);
        }

        internal static void Remove(XmlNode node)
        {
            XmlNode parent = node.ParentNode;
            if (parent == null) return;
            XmlNode previous = node.PreviousSibling;
            if (previous != null && previous.NodeType == XmlNodeType.Whitespace) parent.RemoveChild(previous);
            parent.RemoveChild(node);
        }

        // Moves an element above (-1) or below (+1) its neighbouring element of the same parent.
        internal static bool Move(XmlElement element, int direction)
        {
            XmlElement parent = element.ParentNode as XmlElement;
            if (parent == null) return false;
            List<XmlElement> siblings = Elements(parent).ToList();
            int index = siblings.IndexOf(element);
            int target = index + direction;
            if (index < 0 || target < 0 || target >= siblings.Count) return false;
            XmlNode whitespace = element.PreviousSibling != null && element.PreviousSibling.NodeType == XmlNodeType.Whitespace ? element.PreviousSibling : null;
            if (whitespace != null) parent.RemoveChild(whitespace);
            parent.RemoveChild(element);
            XmlElement other = siblings[target];
            if (direction < 0)
            {
                XmlNode anchor = other.PreviousSibling != null && other.PreviousSibling.NodeType == XmlNodeType.Whitespace ? other.PreviousSibling : other;
                if (whitespace != null) parent.InsertBefore(whitespace, anchor);
                parent.InsertBefore(element, anchor);
            }
            else
            {
                parent.InsertAfter(element, other);
                if (whitespace != null) parent.InsertAfter(whitespace, other);
            }
            return true;
        }

        internal static bool IsNumber(string text, bool whole)
        {
            if (whole) { int i; return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out i); }
            double d;
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out d);
        }
    }

    // One <Skill> document (one nuccChunkBinary) of the open file.
    internal sealed class SkillEntry
    {
        public int SourceIndex = -1;         // position among the file's binary chunks; -1 for a skill not saved yet
        public string OriginalChunkName = "";
        public string ChunkName = "";
        public string ChunkPath = "";
        public int Version = 99;
        public int VersionAttribute;
        public byte[] OriginalData;          // the chunk exactly as it was read, written back while untouched
        public string Text = "";             // the XML text as read
        public XmlDocument Document;         // null when the XML could not be read
        public string ReadError = "";
        public bool Dirty;
        public bool UseSpacedEmptyTags;      // the document writes "<Hit />" rather than "<Hit/>"

        public bool Readable { get { return Document != null; } }

        public XmlElement Root { get { return Document == null ? null : Document.DocumentElement; } }

        public string SkillId { get { return SkillXml.Get(Root, "id"); } }

        public static SkillEntry FromChunk(string name, string path, byte[] data, int version, int attribute)
        {
            var entry = new SkillEntry
            {
                OriginalChunkName = name ?? "",
                ChunkName = name ?? "",
                ChunkPath = path ?? "",
                Version = version,
                VersionAttribute = attribute,
                OriginalData = data
            };
            if (data == null || data.Length < 4)
            {
                entry.ReadError = "The chunk is too short to hold an XML document.";
                return entry;
            }
            entry.Text = SkillXml.ShiftJis.GetString(data, 4, data.Length - 4);
            entry.LoadDocument(entry.Text);
            return entry;
        }

        public bool LoadDocument(string text)
        {
            var document = new XmlDocument { PreserveWhitespace = true, XmlResolver = null };
            try
            {
                document.LoadXml(text);
            }
            catch (XmlException ex)
            {
                Document = null;
                ReadError = ex.Message;
                return false;
            }
            if (document.DocumentElement == null || document.DocumentElement.Name != "Skill")
            {
                Document = null;
                ReadError = "The document's top element is not <Skill>.";
                return false;
            }
            Document = document;
            ReadError = "";
            int spaced = Regex.Matches(text, " />").Count;
            int tight = Regex.Matches(text, "[^ ]/>").Count;
            UseSpacedEmptyTags = spaced > tight;
            return true;
        }

        public string CurrentText()
        {
            if (Document == null || !Dirty) return Text;
            string output = Document.OuterXml;
            if (!UseSpacedEmptyTags) output = Regex.Replace(output, "(<[^<>]*?) />", "$1/>");
            return output;
        }

        // The chunk payload: a big-endian byte count followed by the Shift_JIS XML text.
        public byte[] BuildData()
        {
            if (!Dirty && OriginalData != null) return OriginalData;
            byte[] xml = SkillXml.ShiftJis.GetBytes(CurrentText());
            byte[] output = new byte[xml.Length + 4];
            output[0] = (byte)(xml.Length >> 24);
            output[1] = (byte)(xml.Length >> 16);
            output[2] = (byte)(xml.Length >> 8);
            output[3] = (byte)xml.Length;
            Buffer.BlockCopy(xml, 0, output, 4, xml.Length);
            return output;
        }

        public XmlElement Actions { get { return SkillXml.First(Root, "Actions"); } }

        // Keeps <Files num> and <Actions num> equal to the element counts. The game only reads
        // actions when Actions has a num attribute, and loads as many files as Files num says.
        public void SyncCounts()
        {
            if (Root == null) return;
            XmlElement files = SkillXml.First(Root, "Files");
            if (files != null) files.SetAttribute("num", SkillXml.Elements(files, "File").Count().ToString(CultureInfo.InvariantCulture));
            XmlElement actions = Actions;
            if (actions != null) actions.SetAttribute("num", SkillXml.Elements(actions, "Action").Count().ToString(CultureInfo.InvariantCulture));
        }

        public static string NewSkillText(string id)
        {
            return "<?xml version=\"1.0\" encoding=\"Shift_JIS\" standalone=\"yes\"?>\r\n" +
                   "<Skill id=\"" + id + "\" type=\"SKILL_TYPE_EFFECT\">\r\n" +
                   "\t<Files num=\"0\"/>\r\n" +
                   "\t<Actions num=\"1\">\r\n" +
                   "\t\t<Action id=\"0\" type=\"SKILL_ACTION_TYPE_NONE\">\r\n" +
                   "\t\t\t<Event type=\"SKILL_EVENT_TYPE_ANIMATION_END\" command=\"SKILL_EVENT_COMMAND_KILL\" commandParameter=\"0\"/>\r\n" +
                   "\t\t</Action>\r\n" +
                   "\t</Actions>\r\n" +
                   "</Skill>";
        }
    }

    // ---------------------------------------------------------------- dropdown value lists

    // A dropdown of known game values shown as "Plain name (GAME_VALUE)". Anything else can still be
    // typed and is saved as typed, so values the list does not know are never lost.
    internal abstract class SkillCodeConverter : StringConverter
    {
        protected abstract string[][] Items { get; }

        public override bool GetStandardValuesSupported(ITypeDescriptorContext context) { return true; }
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context) { return false; }

        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
        {
            return new StandardValuesCollection(Items.Select(x => x[0]).ToArray());
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == typeof(string) && value is string)
                return Display(Items, (string)value);
            return base.ConvertTo(context, culture, value, destinationType);
        }

        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            var text = value as string;
            if (text == null) return base.ConvertFrom(context, culture, value);
            return Parse(Items, text);
        }

        internal static string Display(string[][] items, string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            string[] match = items.FirstOrDefault(x => x[0] == value);
            if (match == null) return value;
            return match[1].Length == 0 ? value : match[1] + " (" + value + ")";
        }

        internal static string Parse(string[][] items, string text)
        {
            text = (text ?? "").Trim();
            if (text.Length == 0) return "";
            Match m = Regex.Match(text, @"\(([^()]+)\)\s*$");
            if (m.Success && items.Any(x => x[0] == m.Groups[1].Value)) return m.Groups[1].Value;
            string[] byLabel = items.FirstOrDefault(x => string.Equals(x[1], text, StringComparison.OrdinalIgnoreCase));
            return byLabel != null ? byLabel[0] : text;
        }

        internal static bool Known(string[][] items, string value) { return items.Any(x => x[0] == value); }

        // The plain name alone, for tree labels; unknown values are shown as they are.
        internal static string Plain(string[][] items, string value)
        {
            string[] match = items.FirstOrDefault(x => x[0] == value);
            return match == null || match[1].Length == 0 ? value : match[1];
        }
    }

    internal static class SkillCodes
    {
        internal static readonly string[][] SkillTypes =
        {
            new[] { "SKILL_TYPE_EFFECT", "Effect" },
            new[] { "SKILL_TYPE_MOTION", "Motion" },
        };

        internal static readonly string[][] ActionTypes =
        {
            new[] { "SKILL_ACTION_TYPE_NONE", "Stays where it is created" },
            new[] { "SKILL_ACTION_TYPE_ARROW", "Flies forward (projectile)" },
            new[] { "SKILL_ACTION_TYPE_ELEVATOR", "Moves up or down" },
            new[] { "SKILL_ACTION_TYPE_CRAWLER", "Travels along the ground" },
            new[] { "SKILL_ACTION_TYPE_SINCURVE", "Moves in a wave" },
            new[] { "SKILL_ACTION_TYPE_BOUNDBALL", "Bounces" },
            new[] { "SKILL_ACTION_TYPE_LASER", "Laser beam" },
            new[] { "SKILL_ACTION_TYPE_LIGHTNING_CRAWL", "Lightning along the ground" },
        };

        internal static readonly string[][] AttributeTypes =
        {
            new[] { "SKILL_ATTRIBUTE_TYPE_FIRE", "Fire" },
            new[] { "SKILL_ATTRIBUTE_TYPE_WATER", "Water" },
            new[] { "SKILL_ATTRIBUTE_TYPE_THUNDER", "Lightning" },
            new[] { "SKILL_ATTRIBUTE_TYPE_WIND", "Wind" },
            new[] { "SKILL_ATTRIBUTE_TYPE_SOIL", "Earth" },
            new[] { "SKILL_ATTRIBUTE_TYPE_WOOD", "Wood" },
        };

        // The game accepts both spellings; stock files mostly use the misspelt PRIPRITY form.
        internal static readonly string[][] PriorityCategories =
        {
            new[] { "SKILL_PRIPRITY_CATEGORY_ATTACK", "Attack (priority 0)" },
            new[] { "SKILL_PRIPRITY_CATEGORY_SYURIKEN", "Shuriken (priority 100)" },
            new[] { "SKILL_PRIPRITY_CATEGORY_RUSH", "Rush (priority 200)" },
            new[] { "SKILL_PRIPRITY_CATEGORY_CHAKURA_SYURIKEN", "Chakra shuriken (priority 300)" },
            new[] { "SKILL_PRIPRITY_CATEGORY_TOBIDOUGU_WEAK", "Projectile, weak (priority 400)" },
            new[] { "SKILL_PRIPRITY_CATEGORY_TOBIDOUGU_NORMAL", "Projectile, normal (priority 500)" },
            new[] { "SKILL_PRIPRITY_CATEGORY_TOBIDOUGU_STRONG", "Projectile, strong (priority 600)" },
            new[] { "SKILL_PRIORITY_CATEGORY_ATTACK", "Attack, other spelling (priority 0)" },
            new[] { "SKILL_PRIORITY_CATEGORY_SYURIKEN", "Shuriken, other spelling (priority 100)" },
            new[] { "SKILL_PRIORITY_CATEGORY_RUSH", "Rush, other spelling (priority 200)" },
            new[] { "SKILL_PRIORITY_CATEGORY_CHAKURA_SYURIKEN", "Chakra shuriken, other spelling (priority 300)" },
            new[] { "SKILL_PRIORITY_CATEGORY_TOBIDOUGU_WEAK", "Projectile, weak, other spelling (priority 400)" },
            new[] { "SKILL_PRIORITY_CATEGORY_TOBIDOUGU_NORMAL", "Projectile, normal, other spelling (priority 500)" },
            new[] { "SKILL_PRIORITY_CATEGORY_TOBIDOUGU_STRONG", "Projectile, strong, other spelling (priority 600)" },
        };

        internal static readonly string[][] EventTypes =
        {
            new[] { "SKILL_EVENT_TYPE_FRAME_ELAPSED", "After a number of frames" },
            new[] { "SKILL_EVENT_TYPE_FRAME_FIXED", "On a set frame" },
            new[] { "SKILL_EVENT_TYPE_ANIMATION_END", "When the animation ends" },
            new[] { "SKILL_EVENT_TYPE_HIT_CHARACTER_DEFAULT", "Hits a character" },
            new[] { "SKILL_EVENT_TYPE_HIT_CHARACTER_GUARD", "Hits a guarding character" },
            new[] { "SKILL_EVENT_TYPE_HIT_CHARACTER_KAWARIMI", "Hits a substitution" },
            new[] { "SKILL_EVENT_TYPE_HIT_WORLD_DEFAULT", "Hits the stage" },
            new[] { "SKILL_EVENT_TYPE_HIT_WORLD_WATER", "Hits stage water" },
            new[] { "SKILL_EVENT_TYPE_HIT_WORLD_DIRT", "Hits stage dirt" },
            new[] { "SKILL_EVENT_TYPE_HIT_WORLD_STONE", "Hits stage stone" },
            new[] { "SKILL_EVENT_TYPE_HIT_WORLD_GRASS", "Hits stage grass" },
            new[] { "SKILL_EVENT_TYPE_HIT_WORLD_IRONSAND", "Hits stage iron sand" },
            new[] { "SKILL_EVENT_TYPE_HIT_WORLD_SNOW", "Hits stage snow" },
            new[] { "SKILL_EVENT_TYPE_HIT_WORLD_WALL", "Hits a stage wall" },
            new[] { "SKILL_EVENT_TYPE_HIT_WORLD_PLWALL", "Hits the arena edge wall" },
            new[] { "SKILL_EVENT_TYPE_HIT_WORLD_FLOOR", "Hits the stage floor" },
            new[] { "SKILL_EVENT_TYPE_HIT_SKILL_DEFAULT", "Hits another skill" },
            new[] { "SKILL_EVENT_TYPE_HIT_POINT", "Runs out of hits" },
            new[] { "SKILL_EVENT_TYPE_HIT_POINT_ACTION", "Runs out of hits (this action)" },
        };

        internal static readonly string[][] Commands =
        {
            new[] { "SKILL_EVENT_COMMAND_NONE", "Do nothing" },
            new[] { "SKILL_EVENT_COMMAND_CHANGE_ACTION", "Switch to another action" },
            new[] { "SKILL_EVENT_COMMAND_KILL", "Remove the skill" },
            new[] { "SKILL_EVENT_COMMAND_STICK", "Stick to what it hit" },
            new[] { "SKILL_EVENT_COMMAND_SHAKE", "Shake" },
        };

        internal static readonly string[][] ShotTypes =
        {
            new[] { "SKILL_SHOT_TYPE_DEFAULT", "At the skill" },
            new[] { "SKILL_SHOT_TYPE_N_WAY_HORIZONTAL", "Fan out sideways" },
            new[] { "SKILL_SHOT_TYPE_RANDOM_CREATION", "Random spread" },
            new[] { "SKILL_SHOT_TYPE_ENEMY_FOOT", "At the opponent's feet" },
            new[] { "SKILL_SHOT_TYPE_ENEMY_TARGET", "At the opponent" },
            new[] { "SKILL_SHOT_TYPE_HIT", "At the hit position" },
            new[] { "SKILL_SHOT_TYPE_HIT_FOOT", "On the ground under the hit" },
            new[] { "SKILL_SHOT_TYPE_CONST_AXIS_UP", "At the skill, kept upright" },
            new[] { "SKILL_SHOT_TYPE_ENEMY_UP_RANDOM", "Randomly above the opponent" },
        };

        internal static readonly string[][] States =
        {
            new[] { "STATE_NORMAL", "Normal" },
            new[] { "STATE_TRAP_TIME", "Trap, timed" },
            new[] { "STATE_TRAP_HIT", "Trap, set off by a hit" },
        };

        internal static readonly string[][] DecalTypes =
        {
            new[] { "SKILL_DECAL_TYPE_HIT", "Where it hits" },
            new[] { "SKILL_DECAL_TYPE_PASS", "Along its path" },
        };

        // ccSkillObjectFactory::CreateClass: skills with one of these names get special code.
        internal static readonly string[][] Classes =
        {
            new[] { "cmn", "" }, new[] { "RAIDEN", "" }, new[] { "RAIDEN_WIRE", "" }, new[] { "GHOST", "" },
            new[] { "SPSKILL_MUU", "" }, new[] { "7BRX_FARATK_MAIN", "" }, new[] { "7BRX_FARATK_SUB", "" },
            new[] { "B01P01_RYUENHOUKA", "" }, new[] { "B01P01_FALLROCK", "" }, new[] { "B01P01_SLASH", "" },
            new[] { "B01P01_ESCAPE", "" }, new[] { "B01P01_FIRESTORM", "" }, new[] { "B01P02_GOUKAKYU", "" },
            new[] { "B01P02_VERTICAL", "" }, new[] { "B01P02_HORIZONTAL", "" }, new[] { "B01P02_MAGATAMA", "" },
            new[] { "B01P02_ROCK", "" }, new[] { "B01P04_BIJYUDAMA", "" }, new[] { "B03P01_KRL_BJD", "" },
            new[] { "B03P01_JYG_BJD", "" }, new[] { "B03P01_JYG_BJH", "" }, new[] { "B0301_JYG_LASER_BALL", "" },
            new[] { "B04P01_ARROW", "" }, new[] { "B04P02_BJH", "" }, new[] { "B04P02_BJD", "" },
            new[] { "B06P02_TORNADO", "" }, new[] { "B06P02_BRSK_CHA_LAND", "" }, new[] { "B02P01_KIBAKU_KUNAI", "" },
            new[] { "B02_BKKU_BLT", "" }, new[] { "B10P01_THUNDER", "" }, new[] { "B14P01_THROW_HIT", "" },
            new[] { "B14P01_THROW_VOLCANIC", "" }, new[] { "B14P01_THROW_ROCK", "" }, new[] { "B14P02_WEAPON", "" },
            new[] { "B14P02_ANGER_WEAPON", "" }, new[] { "B14P02_WAVE_SKILL", "" }, new[] { "B14P02_ESC_SKILL", "" },
        };


        // Action value tags, in the order of the game's table (index = slot it fills).
        internal static readonly string[] MovementValues =
        {
            "Amplitude_x", "Amplitude_y", "Amplitude_z", "BankRollMax", "BankSpring", "BankStrong",
            "Frequency_x", "Frequency_y", "Frequency_z", "Friction", "Gravity", "Inductivity",
            "RandomDirection", "RandomRoll", "Restitution", "ViewingAngle", "Velocity", "VelocityRandomize", "Rotate_x"
        };

        // Every element the game reads inside <Action>.
        internal static readonly string[] ActionTags =
        {
            "SoundEffect", "CameraQuake", "Animation", "Hit", "Event", "CharacterHitDisable", "WorldHitDisable",
            "NumLimitNum", "NumLimitEnable", "HitAttach", "HitAttach2", "HitAttach3", "HitAttach4", "HitAttach5",
            "FixedUp", "SkillHitMine", "AtkHitMine", "State", "SkillHoming", "SkillDecal"
        };
    }

    internal sealed class SkillTypeConverter : SkillCodeConverter { protected override string[][] Items { get { return SkillCodes.SkillTypes; } } }
    internal sealed class ActionTypeConverter : SkillCodeConverter { protected override string[][] Items { get { return SkillCodes.ActionTypes; } } }
    internal sealed class AttributeTypeConverter : SkillCodeConverter { protected override string[][] Items { get { return SkillCodes.AttributeTypes; } } }
    internal sealed class PriorityConverter : SkillCodeConverter { protected override string[][] Items { get { return SkillCodes.PriorityCategories; } } }
    internal sealed class EventTypeConverter : SkillCodeConverter { protected override string[][] Items { get { return SkillCodes.EventTypes; } } }
    internal sealed class CommandConverter : SkillCodeConverter { protected override string[][] Items { get { return SkillCodes.Commands; } } }
    internal sealed class ShotTypeConverter : SkillCodeConverter { protected override string[][] Items { get { return SkillCodes.ShotTypes; } } }
    internal sealed class StateConverter : SkillCodeConverter { protected override string[][] Items { get { return SkillCodes.States; } } }
    internal sealed class DecalTypeConverter : SkillCodeConverter { protected override string[][] Items { get { return SkillCodes.DecalTypes; } } }
    internal sealed class ClassConverter : SkillCodeConverter { protected override string[][] Items { get { return SkillCodes.Classes; } } }

    // ---------------------------------------------------------------- tree nodes

    // Base for everything shown in the property grid. Setters change the XML directly, so the
    // rest of the document (comments, order, spacing, attributes the game ignores) stays as it was.
    internal abstract class SkillNode
    {
        protected SkillNode(SkillEntry entry, XmlElement element) { Entry = entry; Element = element; }

        [Browsable(false)] public SkillEntry Entry { get; private set; }
        [Browsable(false)] public XmlElement Element { get; private set; }
        [Browsable(false)] public abstract string Label { get; }
        [Browsable(false)] protected virtual string[] KnownAttributes { get { return new string[0]; } }

        [Category("Notes"), DisplayName("Problems"), ReadOnly(true),
         Description("Things in this part of the skill that the game will misread or ignore.")]
        public string ProblemText { get { return string.Join(" ", Problems()); } }

        [Category("Notes"), DisplayName("Ignored by the game"), ReadOnly(true),
         Description("Attributes in the file that the game never reads. They are kept as they are.")]
        public string IgnoredText
        {
            get
            {
                if (Element == null) return "";
                return string.Join(", ", Element.Attributes.Cast<XmlAttribute>()
                    .Where(a => !KnownAttributes.Contains(a.Name))
                    .Select(a => a.Name + "=\"" + a.Value + "\""));
            }
        }

        public virtual IEnumerable<string> Problems() { yield break; }

        protected void Changed() { Entry.Dirty = true; }

        protected string Attr(string name) { return SkillXml.Get(Element, name); }

        protected void SetText(string name, string value, int maxBytes)
        {
            value = (value ?? "").Trim();
            if (maxBytes > 0 && SkillXml.ByteLength(value) > maxBytes)
                throw new ArgumentException("This text can be at most " + maxBytes + " bytes long (" + value.Length + " characters were entered). The game cuts or overflows longer text.");
            if (value.Length == 0) Element.RemoveAttribute(name); else Element.SetAttribute(name, value);
            Changed();
        }

        protected void SetNumber(string name, string value, bool whole)
        {
            value = (value ?? "").Trim();
            if (value.Length > 0 && !SkillXml.IsNumber(value, whole))
                throw new ArgumentException(whole ? "Enter a whole number, or leave it empty." : "Enter a number (use a dot for decimals), or leave it empty.");
            if (value.Length == 0) Element.RemoveAttribute(name); else Element.SetAttribute(name, value);
            Changed();
        }

        protected bool Flag(string name, string trueText) { return Attr(name) == trueText; }

        protected void SetFlag(string name, bool on, string trueText)
        {
            if (on) Element.SetAttribute(name, trueText); else Element.RemoveAttribute(name);
            Changed();
        }

        protected IEnumerable<string> CheckLength(string name, string shown, int maxBytes)
        {
            if (SkillXml.ByteLength(Attr(name)) > maxBytes)
                yield return shown + " is longer than " + maxBytes + " bytes, so the game cuts it or spills it into the next setting.";
        }

        protected IEnumerable<string> CheckCode(string name, string shown, string[][] items, string whenUnknown)
        {
            string value = Attr(name);
            if (value.Length > 0 && !SkillCodeConverter.Known(items, value))
                yield return shown + " \"" + value + "\" is not a value the game knows; " + whenUnknown;
        }

        protected IEnumerable<string> CheckNumber(string name, string shown, bool whole)
        {
            string value = Attr(name);
            if (value.Length > 0 && !SkillXml.IsNumber(value, whole))
                yield return shown + " \"" + value + "\" is not a clean " + (whole ? "whole number" : "number") + "; the game only reads the digits at its start.";
        }
    }

    internal sealed class SkillRootNode : SkillNode
    {
        private readonly Func<SkillEntry, string, string> renameCheck;

        public SkillRootNode(SkillEntry entry, Func<SkillEntry, string, string> renameCheck) : base(entry, entry.Root) { this.renameCheck = renameCheck; }

        public override string Label { get { return "Skill " + Attr("id"); } }
        protected override string[] KnownAttributes { get { return new[] { "id", "type" }; } }

        [Category("\t\tSkill"), DisplayName("Skill ID"),
         Description("The name other files use to create this skill (for example in the character's prm). At most 31 bytes. If the chunk name matched the old ID, the chunk is renamed with it.")]
        public string SkillId
        {
            get { return Attr("id"); }
            set
            {
                string old = Attr("id");
                value = (value ?? "").Trim();
                if (value.Length == 0) throw new ArgumentException("The skill needs an ID.");
                if (SkillXml.ByteLength(value) > 31) throw new ArgumentException("The skill ID can be at most 31 bytes long.");
                if (Entry.ChunkName == old && value != old && renameCheck(Entry, value) == null)
                {
                    Entry.ChunkName = value;
                    if (Entry.ChunkPath.EndsWith("/" + old + ".xml", StringComparison.Ordinal))
                        Entry.ChunkPath = Entry.ChunkPath.Substring(0, Entry.ChunkPath.Length - old.Length - 4) + value + ".xml";
                }
                SetText("id", value, 31);
            }
        }

        [Category("\t\tSkill"), DisplayName("Type"), TypeConverter(typeof(SkillTypeConverter)),
         Description("Effect for normal skill objects. Motion is used by a few skills that only drive an animation.")]
        public string Type { get { return Attr("type"); } set { SetText("type", value, 0); } }

        [Category("\t\tSkill"), DisplayName("Special code"), TypeConverter(typeof(ClassConverter)),
         Description("<Class name>. Gives the skill hard-coded behaviour, such as RAIDEN for Kakashi's Lightning Hound or the boss battle classes (B01P01_...). Leave empty for a normal skill.")]
        public string ClassName
        {
            get { return SkillXml.Get(SkillXml.First(Element, "Class"), "name"); }
            set
            {
                value = (value ?? "").Trim();
                if (SkillXml.ByteLength(value) > 63) throw new ArgumentException("The class name can be at most 63 bytes long.");
                XmlElement cls = SkillXml.First(Element, "Class");
                if (value.Length == 0) { if (cls != null) SkillXml.Remove(cls); }
                else (cls ?? SkillXml.Add(Element, "Class")).SetAttribute("name", value);
                Changed();
            }
        }

        [Category("\tXFBIN chunk"), DisplayName("Chunk name"),
         Description("Name of the chunk that holds this skill in the xfbin. Normally the same as the skill ID.")]
        public string ChunkName
        {
            get { return Entry.ChunkName; }
            set
            {
                value = (value ?? "").Trim();
                if (value.Length == 0) throw new ArgumentException("The chunk needs a name.");
                string error = renameCheck(Entry, value);
                if (error != null) throw new ArgumentException(error);
                Entry.ChunkName = value;
                Changed();
            }
        }

        [Category("\tXFBIN chunk"), DisplayName("Chunk path"),
         Description("Path stored with the chunk, normally Z:/param/skill/e/<skill ID>.xml. The game does not use it to find the skill.")]
        public string ChunkPath
        {
            get { return Entry.ChunkPath; }
            set { Entry.ChunkPath = (value ?? "").Trim(); Changed(); }
        }

        public override IEnumerable<string> Problems()
        {
            foreach (string p in CheckLength("id", "The skill ID", 31)) yield return p;
            foreach (string p in CheckCode("type", "The type", SkillCodes.SkillTypes, "the game reads it as -1.")) yield return p;
            XmlElement actions = Entry.Actions;
            if (actions == null) yield return "There is no <Actions> element, so the skill does nothing.";
            else if (!actions.HasAttribute("num")) yield return "<Actions> has no num attribute, so the game skips every action.";
            XmlElement files = SkillXml.First(Element, "Files");
            if (files != null && !files.HasAttribute("num")) yield return "<Files> has no num attribute, so the game loads none of its files.";
            foreach (XmlElement child in SkillXml.Elements(Element))
                if (child.Name != "Hit" && child.Name != "Files" && child.Name != "Actions" && child.Name != "Class")
                    yield return "<" + child.Name + "> is not read by the game.";
        }
    }

    // <Hit> directly under <Skill>: the skill's own collision and damage.
    internal sealed class SkillHitNode : SkillNode
    {
        public SkillHitNode(SkillEntry entry, XmlElement element) : base(entry, element) { }

        public override string Label { get { return "Skill hit" + (Attr("damageId").Length > 0 ? ": " + Attr("damageId") : ""); } }
        protected override string[] KnownAttributes
        {
            get { return new[] { "radius", "worldHitRadius", "hitLimitV", "hitLimitH", "priorityCategory", "priorityOffset", "damageId", "skillAttributeType", "hitPoint", "hitIntervalFrame", "rigidBody" }; }
        }

        [Category("\t\tSize"), DisplayName("Radius"), Description("radius. Size of the area that hits characters and other skills.")]
        public string Radius { get { return Attr("radius"); } set { SetNumber("radius", value, false); } }

        [Category("\t\tSize"), DisplayName("Stage hit radius"), Description("worldHitRadius. Size of the area that hits the stage (walls, floor, water).")]
        public string WorldHitRadius { get { return Attr("worldHitRadius"); } set { SetNumber("worldHitRadius", value, false); } }

        [Category("\t\tSize"), DisplayName("Vertical hit limit"), Description("hitLimitV. Vertical reach of the hit. -1 means no limit.")]
        public string HitLimitV { get { return Attr("hitLimitV"); } set { SetNumber("hitLimitV", value, false); } }

        [Category("\t\tSize"), DisplayName("Horizontal hit limit"), Description("hitLimitH. Horizontal reach of the hit. -1 means no limit.")]
        public string HitLimitH { get { return Attr("hitLimitH"); } set { SetNumber("hitLimitH", value, false); } }

        [Category("\tPriority"), DisplayName("Priority category"), TypeConverter(typeof(PriorityConverter)),
         Description("priorityCategory. Decides which skill wins when two skills collide. The game stores 100 × the category number plus the offset; both spellings work.")]
        public string PriorityCategory { get { return Attr("priorityCategory"); } set { SetText("priorityCategory", value, 0); } }

        [Category("\tPriority"), DisplayName("Priority offset"), Description("priorityOffset. Added to the category's priority. Only read when the category is a known value.")]
        public string PriorityOffset { get { return Attr("priorityOffset"); } set { SetNumber("priorityOffset", value, true); } }

        [Category("\t\t\tDamage"), DisplayName("Damage ID"),
         Description("damageId. The damageprm entry used when the skill hits. Empty means no damage. At most 63 bytes.")]
        public string DamageId { get { return Attr("damageId"); } set { SetText("damageId", value, 63); } }

        [Category("\t\t\tDamage"), DisplayName("Element"), TypeConverter(typeof(AttributeTypeConverter)),
         Description("skillAttributeType. The skill's element, used when skills of different elements collide.")]
        public string AttributeType { get { return Attr("skillAttributeType"); } set { SetText("skillAttributeType", value, 0); } }

        [Category("\t\t\tDamage"), DisplayName("Hits"), Description("hitPoint. How many hits the skill can land. A negative number means 99.")]
        public string HitPoint { get { return Attr("hitPoint"); } set { SetNumber("hitPoint", value, true); } }

        [Category("\t\t\tDamage"), DisplayName("Frames between hits"), Description("hitIntervalFrame. Frames to wait before the skill can hit again.")]
        public string HitIntervalFrame { get { return Attr("hitIntervalFrame"); } set { SetNumber("hitIntervalFrame", value, true); } }

        [Category("\t\t\tDamage"), DisplayName("Rigid body"),
         Description("rigidBody. The game turns this on whenever the attribute exists, even rigidBody=\"false\".")]
        public bool RigidBody { get { return Element.HasAttribute("rigidBody"); } set { SetFlag("rigidBody", value, "true"); } }

        public override IEnumerable<string> Problems()
        {
            foreach (string name in new[] { "radius", "worldHitRadius", "hitLimitV", "hitLimitH" })
                foreach (string p in CheckNumber(name, name, false)) yield return p;
            foreach (string name in new[] { "priorityOffset", "hitPoint", "hitIntervalFrame" })
                foreach (string p in CheckNumber(name, name, true)) yield return p;
            foreach (string p in CheckLength("damageId", "The damage ID", 63)) yield return p;
            foreach (string p in CheckCode("priorityCategory", "The priority category", SkillCodes.PriorityCategories, "the priority and its offset are not set.")) yield return p;
            foreach (string p in CheckCode("skillAttributeType", "The element", SkillCodes.AttributeTypes, "the game reads it as -1.")) yield return p;
        }
    }

    internal sealed class FilesNode : SkillNode
    {
        public FilesNode(SkillEntry entry, XmlElement element) : base(entry, element) { }

        public override string Label { get { return "Files (" + Paths().Count + ")"; } }
        protected override string[] KnownAttributes { get { return new[] { "num" }; } }

        private List<XmlElement> Paths() { return SkillXml.Elements(Element, "File").ToList(); }

        private string GetPath(int index)
        {
            List<XmlElement> files = Paths();
            return index < files.Count ? SkillXml.Get(files[index], "path") : "";
        }

        private void SetPath(int index, string value)
        {
            value = (value ?? "").Trim();
            if (SkillXml.ByteLength(value) > 255) throw new ArgumentException("A file path can be at most 255 bytes long.");
            List<XmlElement> files = Paths();
            if (index < files.Count)
            {
                if (value.Length == 0) SkillXml.Remove(files[index]);
                else files[index].SetAttribute("path", value);
            }
            else if (value.Length > 0)
            {
                if (index > files.Count) throw new ArgumentException("Fill in the files in order, starting with File 1.");
                SkillXml.Add(Element, "File", files.LastOrDefault()).SetAttribute("path", value);
            }
            Entry.SyncCounts();
            Changed();
        }

        [Category("\tFiles to load"), DisplayName("File 1"), Description("An xfbin the skill needs, such as data/effect/1efb_kkr.xfbin. The game loads it before the skill is used.")]
        public string File1 { get { return GetPath(0); } set { SetPath(0, value); } }

        [Category("\tFiles to load"), DisplayName("File 2"), Description("A second xfbin to load. Leave empty if not needed.")]
        public string File2 { get { return GetPath(1); } set { SetPath(1, value); } }

        [Category("\tFiles to load"), DisplayName("File 3"), Description("A third xfbin to load. The game has room for 3 files.")]
        public string File3 { get { return GetPath(2); } set { SetPath(2, value); } }

        public override IEnumerable<string> Problems()
        {
            int count = Paths().Count;
            if (count > 3) yield return "There are " + count + " files, but the game only has room for 3; the extra paths overwrite other skill data.";
            int num;
            if (int.TryParse(Attr("num"), out num) && num != count) yield return "num says " + num + " but there are " + count + " files; saving any change fixes this.";
        }
    }

    internal sealed class ActionNode : SkillNode
    {
        public ActionNode(SkillEntry entry, XmlElement element) : base(entry, element) { }

        public override string Label
        {
            get { return "Action " + Attr("id") + ": " + SkillCodeConverter.Plain(SkillCodes.ActionTypes, Attr("type")); }
        }
        protected override string[] KnownAttributes { get { return new[] { "id", "type" }; } }

        [Category("\t\t\t\t\t\tAction"), DisplayName("Action ID"),
         Description("0 to 8. The skill starts with action 0; events switch to other actions by this number. Each action needs its own ID.")]
        public string ActionId
        {
            get { return Attr("id"); }
            set
            {
                value = (value ?? "").Trim();
                int id;
                if (!int.TryParse(value, out id) || id < 0 || id > 8) throw new ArgumentException("The action ID must be a whole number from 0 to 8.");
                if (SkillXml.Elements(Element.ParentNode, "Action").Any(a => a != Element && SkillXml.Get(a, "id") == value))
                    throw new ArgumentException("Another action already uses ID " + value + ".");
                Element.SetAttribute("id", value);
                Changed();
            }
        }

        [Category("\t\t\t\t\t\tAction"), DisplayName("Movement"), TypeConverter(typeof(ActionTypeConverter)),
         Description("How the skill object moves during this action. The movement values below tune it.")]
        public string Type { get { return Attr("type"); } set { SetText("type", value, 0); } }

        // ---- value tags: <Tag value="..."/>
        private XmlElement Tag(string name) { return SkillXml.First(Element, name); }

        private string TagValue(string name) { return SkillXml.Get(Tag(name), "value"); }

        private void SetTag(string name, string value)
        {
            XmlElement tag = Tag(name);
            if (string.IsNullOrEmpty(value)) { if (tag != null) SkillXml.Remove(tag); }
            else (tag ?? SkillXml.Add(Element, name, LastValueTag())).SetAttribute("value", value);
            Changed();
        }

        // New value tags go after the existing value tags, before animations and events.
        private XmlNode LastValueTag()
        {
            return SkillXml.Elements(Element).LastOrDefault(e => e.HasAttribute("value") && e.Attributes.Count == 1);
        }

        private bool TagFlag(string name) { return TagValue(name) == "true"; }
        private void SetTagFlag(string name, bool on) { SetTag(name, on ? "true" : null); }

        private void SetTagNumber(string name, string value, bool whole)
        {
            value = (value ?? "").Trim();
            if (value.Length > 0 && !SkillXml.IsNumber(value, whole))
                throw new ArgumentException(whole ? "Enter a whole number, or leave it empty." : "Enter a number (use a dot for decimals), or leave it empty.");
            SetTag(name, value);
        }

        private void SetTagText(string name, string value)
        {
            value = (value ?? "").Trim();
            if (SkillXml.ByteLength(value) > 31) throw new ArgumentException("This name can be at most 31 bytes long.");
            SetTag(name, value);
        }

        [Category("\t\t\t\t\tCollision"), DisplayName("Ignore characters"), Description("CharacterHitDisable. The skill does not hit characters during this action.")]
        public bool CharacterHitDisable { get { return TagFlag("CharacterHitDisable"); } set { SetTagFlag("CharacterHitDisable", value); } }

        [Category("\t\t\t\t\tCollision"), DisplayName("Ignore the stage"), Description("WorldHitDisable. The skill does not hit walls, floor or water during this action.")]
        public bool WorldHitDisable { get { return TagFlag("WorldHitDisable"); } set { SetTagFlag("WorldHitDisable", value); } }

        [Category("\t\t\t\t\tCollision"), DisplayName("Can be hit by skills"), Description("SkillHitMine. Other skills can collide with this one during this action.")]
        public bool SkillHitMine { get { return TagFlag("SkillHitMine"); } set { SetTagFlag("SkillHitMine", value); } }

        [Category("\t\t\t\t\tCollision"), DisplayName("Can be hit by attacks"), Description("AtkHitMine. Character attacks can hit this skill during this action.")]
        public bool AtkHitMine { get { return TagFlag("AtkHitMine"); } set { SetTagFlag("AtkHitMine", value); } }

        [Category("\t\t\t\t\tCollision"), DisplayName("Fixed upright"), Description("FixedUp. Keeps the skill object upright.")]
        public bool FixedUp { get { return TagFlag("FixedUp"); } set { SetTagFlag("FixedUp", value); } }

        [Category("\t\t\t\tLimit"), DisplayName("Limit how many exist"), Description("NumLimitEnable. Turns on the limit below.")]
        public bool NumLimitEnable { get { return TagFlag("NumLimitEnable"); } set { SetTagFlag("NumLimitEnable", value); } }

        [Category("\t\t\t\tLimit"), DisplayName("Most at once"), Description("NumLimitNum. How many copies of this skill can exist at the same time when the limit is on.")]
        public string NumLimitNum { get { return TagValue("NumLimitNum"); } set { SetTagNumber("NumLimitNum", value, true); } }

        [Category("\t\t\t\tLimit"), DisplayName("Trap state"), TypeConverter(typeof(StateConverter)),
         Description("<State state>. Makes the skill a trap: timed, or set off when something hits it.")]
        public string State
        {
            get { return SkillXml.Get(Tag("State"), "state"); }
            set
            {
                value = (value ?? "").Trim();
                XmlElement tag = Tag("State");
                if (value.Length == 0) { if (tag != null) SkillXml.Remove(tag); }
                else (tag ?? SkillXml.Add(Element, "State", LastValueTag())).SetAttribute("state", value);
                Changed();
            }
        }

        [Category("\tHit attach points"), DisplayName("Attach point 1"), Description("HitAttach. A bone or dummy in the effect model that carries a hit area. At most 31 bytes.")]
        public string HitAttach { get { return TagValue("HitAttach"); } set { SetTagText("HitAttach", value); } }

        [Category("\tHit attach points"), DisplayName("Attach point 2"), Description("HitAttach2. A second bone or dummy that carries a hit area.")]
        public string HitAttach2 { get { return TagValue("HitAttach2"); } set { SetTagText("HitAttach2", value); } }

        [Category("\tHit attach points"), DisplayName("Attach point 3"), Description("HitAttach3.")]
        public string HitAttach3 { get { return TagValue("HitAttach3"); } set { SetTagText("HitAttach3", value); } }

        [Category("\tHit attach points"), DisplayName("Attach point 4"), Description("HitAttach4.")]
        public string HitAttach4 { get { return TagValue("HitAttach4"); } set { SetTagText("HitAttach4", value); } }

        [Category("\tHit attach points"), DisplayName("Attach point 5"), Description("HitAttach5.")]
        public string HitAttach5 { get { return TagValue("HitAttach5"); } set { SetTagText("HitAttach5", value); } }

        private const string ByName = " Meaning taken from the setting's name.";

        [Category("\t\t\tMovement values"), DisplayName("Speed"), Description("Velocity. How fast the skill moves. The game adjusts it for the frame rate." + ByName)]
        public string Velocity { get { return TagValue("Velocity"); } set { SetTagNumber("Velocity", value, false); } }

        [Category("\t\t\tMovement values"), DisplayName("Random speed"), Description("VelocityRandomize. Random variation added to the speed. Adjusted for the frame rate." + ByName)]
        public string VelocityRandomize { get { return TagValue("VelocityRandomize"); } set { SetTagNumber("VelocityRandomize", value, false); } }

        [Category("\t\t\tMovement values"), DisplayName("Homing strength"), Description("Inductivity. How strongly the skill turns toward its target. Adjusted for the frame rate." + ByName)]
        public string Inductivity { get { return TagValue("Inductivity"); } set { SetTagNumber("Inductivity", value, false); } }

        [Category("\t\t\tMovement values"), DisplayName("Homing view angle"), Description("ViewingAngle. Angle in which the skill sees its target to home in on it." + ByName)]
        public string ViewingAngle { get { return TagValue("ViewingAngle"); } set { SetTagNumber("ViewingAngle", value, false); } }

        [Category("\t\t\tMovement values"), DisplayName("Random direction"), Description("RandomDirection. Random angle added to the starting direction." + ByName)]
        public string RandomDirection { get { return TagValue("RandomDirection"); } set { SetTagNumber("RandomDirection", value, false); } }

        [Category("\t\t\tMovement values"), DisplayName("Random roll"), Description("RandomRoll. Random roll added when the skill is created." + ByName)]
        public string RandomRoll { get { return TagValue("RandomRoll"); } set { SetTagNumber("RandomRoll", value, false); } }

        [Category("\t\t\tMovement values"), DisplayName("Rotate X"), Description("Rotate_x. Rotation around the X axis." + ByName)]
        public string RotateX { get { return TagValue("Rotate_x"); } set { SetTagNumber("Rotate_x", value, false); } }

        [Category("\t\t\tMovement values"), DisplayName("Gravity"), Description("Gravity. Pull downward, for falling and bouncing skills." + ByName)]
        public string Gravity { get { return TagValue("Gravity"); } set { SetTagNumber("Gravity", value, false); } }

        [Category("\t\t\tMovement values"), DisplayName("Bounce"), Description("Restitution. How much speed is kept after a bounce." + ByName)]
        public string Restitution { get { return TagValue("Restitution"); } set { SetTagNumber("Restitution", value, false); } }

        [Category("\t\t\tMovement values"), DisplayName("Friction"), Description("Friction. How quickly the skill slows on the ground." + ByName)]
        public string Friction { get { return TagValue("Friction"); } set { SetTagNumber("Friction", value, false); } }

        [Category("\t\t\tMovement values"), DisplayName("Bank: most roll"), Description("BankRollMax. Largest tilt when the skill turns." + ByName)]
        public string BankRollMax { get { return TagValue("BankRollMax"); } set { SetTagNumber("BankRollMax", value, false); } }

        [Category("\t\t\tMovement values"), DisplayName("Bank: spring"), Description("BankSpring. How quickly the tilt settles back." + ByName)]
        public string BankSpring { get { return TagValue("BankSpring"); } set { SetTagNumber("BankSpring", value, false); } }

        [Category("\t\t\tMovement values"), DisplayName("Bank: strength"), Description("BankStrong. How strongly turning tilts the skill." + ByName)]
        public string BankStrong { get { return TagValue("BankStrong"); } set { SetTagNumber("BankStrong", value, false); } }

        [Category("\t\tWave movement"), DisplayName("Wave size X"), Description("Amplitude_x. Size of the wave on the X axis, for wave movement." + ByName)]
        public string AmplitudeX { get { return TagValue("Amplitude_x"); } set { SetTagNumber("Amplitude_x", value, false); } }

        [Category("\t\tWave movement"), DisplayName("Wave size Y"), Description("Amplitude_y." + ByName)]
        public string AmplitudeY { get { return TagValue("Amplitude_y"); } set { SetTagNumber("Amplitude_y", value, false); } }

        [Category("\t\tWave movement"), DisplayName("Wave size Z"), Description("Amplitude_z." + ByName)]
        public string AmplitudeZ { get { return TagValue("Amplitude_z"); } set { SetTagNumber("Amplitude_z", value, false); } }

        [Category("\t\tWave movement"), DisplayName("Wave speed X"), Description("Frequency_x. How fast the wave repeats on the X axis." + ByName)]
        public string FrequencyX { get { return TagValue("Frequency_x"); } set { SetTagNumber("Frequency_x", value, false); } }

        [Category("\t\tWave movement"), DisplayName("Wave speed Y"), Description("Frequency_y." + ByName)]
        public string FrequencyY { get { return TagValue("Frequency_y"); } set { SetTagNumber("Frequency_y", value, false); } }

        [Category("\t\tWave movement"), DisplayName("Wave speed Z"), Description("Frequency_z." + ByName)]
        public string FrequencyZ { get { return TagValue("Frequency_z"); } set { SetTagNumber("Frequency_z", value, false); } }

        public override IEnumerable<string> Problems()
        {
            int id;
            string idText = Attr("id");
            if (!int.TryParse(idText, out id) || id < 0 || id > 8) yield return "The action ID must be 0 to 8; the game has 9 action slots.";
            else if (SkillXml.Elements(Element.ParentNode, "Action").Count(a => SkillXml.Get(a, "id") == idText) > 1)
                yield return "Another action uses the same ID, so only the last one is kept.";
            foreach (string p in CheckCode("type", "The movement", SkillCodes.ActionTypes, "the game reads it as -1.")) yield return p;
            string state = SkillXml.Get(Tag("State"), "state");
            if (state.Length > 0 && !SkillCodeConverter.Known(SkillCodes.States, state)) yield return "Trap state \"" + state + "\" is not a value the game knows; it reads it as -1.";
            foreach (string name in new[] { "HitAttach", "HitAttach2", "HitAttach3", "HitAttach4", "HitAttach5" })
                if (SkillXml.ByteLength(TagValue(name)) > 31) yield return name + " is longer than 31 bytes; the game cuts it to 31.";
            foreach (XmlElement child in SkillXml.Elements(Element))
            {
                if (SkillCodes.ActionTags.Contains(child.Name)) continue;
                if (SkillCodes.MovementValues.Contains(child.Name))
                {
                    if (!SkillXml.IsNumber(SkillXml.Get(child, "value"), false)) yield return "<" + child.Name + "> needs a number in value.";
                    continue;
                }
                yield return "<" + child.Name + "> is not a tag the game knows. The game treats it as a movement value: without a value attribute the game crashes, with one it overwrites \"Can be hit by attacks\".";
            }
        }
    }

    internal sealed class AnimationNode : SkillNode
    {
        public AnimationNode(SkillEntry entry, XmlElement element) : base(entry, element) { }
        public override string Label { get { return Flag("inherite", "true") ? "Animation: keep the previous one" : "Animation: " + Attr("chunk"); } }
        protected override string[] KnownAttributes { get { return new[] { "chunk", "coord", "inherite" }; } }

        [Category("\tAnimation"), DisplayName("Animation chunk"),
         Description("chunk. The animation chunk to play, from one of the skill's files. At most 31 bytes when a coord is set, 63 when not.")]
        public string Chunk { get { return Attr("chunk"); } set { SetText("chunk", value, Attr("coord").Length > 0 ? 31 : 63); } }

        [Category("\tAnimation"), DisplayName("Coord"),
         Description("coord. A bone of the animation to attach the skill to, such as spine1. At most 31 bytes.")]
        public string Coord { get { return Attr("coord"); } set { SetText("coord", value, 31); } }

        [Category("\tAnimation"), DisplayName("Keep the previous animation"),
         Description("inherite. Keeps playing the animation of the previous action. When on, the chunk and coord here are ignored.")]
        public bool Inherit { get { return Flag("inherite", "true"); } set { SetFlag("inherite", value, "true"); } }

        public override IEnumerable<string> Problems()
        {
            if (!Flag("inherite", "true") && Attr("chunk").Length == 0) yield return "No animation chunk is set, so nothing plays.";
            int limit = Attr("coord").Length > 0 ? 31 : 63;
            foreach (string p in CheckLength("chunk", "The animation chunk", limit)) yield return p;
            foreach (string p in CheckLength("coord", "The coord", 31)) yield return p;
        }
    }

    internal sealed class SoundNode : SkillNode
    {
        public SoundNode(SkillEntry entry, XmlElement element) : base(entry, element) { }
        public override string Label { get { return "Sound: " + Attr("code"); } }
        protected override string[] KnownAttributes { get { return new[] { "code", "delay", "repeat", "interval", "doppler" }; } }

        [Category("\tSound"), DisplayName("Sound code"),
         Description("code. Name of the sound in the game's sound table, such as S_fire. Unknown names play nothing.")]
        public string Code { get { return Attr("code"); } set { SetText("code", value, 0); } }

        [Category("\tSound"), DisplayName("Delay (frames)"), Description("delay. Frames to wait before the sound plays.")]
        public string Delay { get { return Attr("delay"); } set { SetNumber("delay", value, true); } }

        [Category("\tSound"), DisplayName("Repeat"), Description("repeat. How many times the sound plays.")]
        public string Repeat { get { return Attr("repeat"); } set { SetNumber("repeat", value, true); } }

        [Category("\tSound"), DisplayName("Interval (frames)"), Description("interval. Frames between repeats.")]
        public string Interval { get { return Attr("interval"); } set { SetNumber("interval", value, true); } }

        [Category("\tSound"), DisplayName("Doppler"), Description("doppler. The sound's pitch changes as the skill moves toward or away from the camera.")]
        public bool Doppler { get { return Flag("doppler", "true"); } set { SetFlag("doppler", value, "true"); } }

        public override IEnumerable<string> Problems()
        {
            if (Attr("code").Length == 0) yield return "No sound code is set, so nothing plays.";
            foreach (string name in new[] { "delay", "repeat", "interval" })
                foreach (string p in CheckNumber(name, name, true)) yield return p;
        }
    }

    internal sealed class CameraQuakeNode : SkillNode
    {
        public CameraQuakeNode(SkillEntry entry, XmlElement element) : base(entry, element) { }
        public override string Label { get { return "Camera shake"; } }
        protected override string[] KnownAttributes { get { return new[] { "HeightStrength", "WidthStrength", "QuakeTime", "PerReduction" }; } }

        [Category("\tCamera shake"), DisplayName("Vertical strength"), Description("HeightStrength. Up-and-down shake. Whole numbers only; the game drops decimals.")]
        public string HeightStrength { get { return Attr("HeightStrength"); } set { SetNumber("HeightStrength", value, true); } }

        [Category("\tCamera shake"), DisplayName("Horizontal strength"), Description("WidthStrength. Side-to-side shake. Whole numbers only.")]
        public string WidthStrength { get { return Attr("WidthStrength"); } set { SetNumber("WidthStrength", value, true); } }

        [Category("\tCamera shake"), DisplayName("Length (frames)"), Description("QuakeTime. How long the shake lasts.")]
        public string QuakeTime { get { return Attr("QuakeTime"); } set { SetNumber("QuakeTime", value, true); } }

        [Category("\tCamera shake"), DisplayName("Fade per frame"), Description("PerReduction. Strength kept each frame: 1 does not fade, 0.9 fades quickly.")]
        public string PerReduction { get { return Attr("PerReduction"); } set { SetNumber("PerReduction", value, false); } }

        public override IEnumerable<string> Problems()
        {
            foreach (string name in new[] { "HeightStrength", "WidthStrength", "QuakeTime" })
                foreach (string p in CheckNumber(name, name, true)) yield return p;
        }
    }

    // <Hit> inside an <Action>: an extra hit for that action. Note the different attribute names.
    internal sealed class ActionHitNode : SkillNode
    {
        public ActionHitNode(SkillEntry entry, XmlElement element) : base(entry, element) { }
        public override string Label { get { return "Hit: " + (Attr("damageId").Length > 0 ? Attr("damageId") : "no damage ID"); } }
        protected override string[] KnownAttributes { get { return new[] { "damageId", "hitRadius", "hitLimitV", "hitLimitH", "hitRadiusWorld", "hitPoint", "hitInterval", "rigidBody" }; } }

        [Category("\tHit"), DisplayName("Damage ID"), Description("damageId. The damageprm entry used by this hit, such as DAMAGE_ID_NONE.")]
        public string DamageId { get { return Attr("damageId"); } set { SetText("damageId", value, 63); } }

        [Category("\tHit"), DisplayName("Radius"), Description("hitRadius. Size of the hit area for characters and skills.")]
        public string HitRadius { get { return Attr("hitRadius"); } set { SetNumber("hitRadius", value, false); } }

        [Category("\tHit"), DisplayName("Stage hit radius"), Description("hitRadiusWorld. Size of the hit area for the stage.")]
        public string HitRadiusWorld { get { return Attr("hitRadiusWorld"); } set { SetNumber("hitRadiusWorld", value, false); } }

        [Category("\tHit"), DisplayName("Vertical hit limit"), Description("hitLimitV. -1 means no limit.")]
        public string HitLimitV { get { return Attr("hitLimitV"); } set { SetNumber("hitLimitV", value, false); } }

        [Category("\tHit"), DisplayName("Horizontal hit limit"), Description("hitLimitH. -1 means no limit.")]
        public string HitLimitH { get { return Attr("hitLimitH"); } set { SetNumber("hitLimitH", value, false); } }

        [Category("\tHit"), DisplayName("Hits"), Description("hitPoint. How many times this hit can land.")]
        public string HitPoint { get { return Attr("hitPoint"); } set { SetNumber("hitPoint", value, true); } }

        [Category("\tHit"), DisplayName("Frames between hits"), Description("hitInterval. Frames to wait before hitting again.")]
        public string HitInterval { get { return Attr("hitInterval"); } set { SetNumber("hitInterval", value, true); } }

        [Category("\tHit"), DisplayName("Rigid body"), Description("rigidBody. On whenever the attribute exists, even rigidBody=\"false\".")]
        public bool RigidBody { get { return Element.HasAttribute("rigidBody"); } set { SetFlag("rigidBody", value, "true"); } }

        public override IEnumerable<string> Problems()
        {
            foreach (string p in CheckLength("damageId", "The damage ID", 63)) yield return p;
            foreach (string name in new[] { "hitRadius", "hitRadiusWorld", "hitLimitV", "hitLimitH" })
                foreach (string p in CheckNumber(name, name, false)) yield return p;
            foreach (string name in new[] { "hitPoint", "hitInterval" })
                foreach (string p in CheckNumber(name, name, true)) yield return p;
            if (Element.HasAttribute("radius") || Element.HasAttribute("worldHitRadius"))
                yield return "Inside an action the game reads hitRadius and hitRadiusWorld, not radius and worldHitRadius.";
        }
    }

    internal sealed class EventNode : SkillNode
    {
        public EventNode(SkillEntry entry, XmlElement element) : base(entry, element) { }

        public override string Label
        {
            get
            {
                string when = SkillCodeConverter.Plain(SkillCodes.EventTypes, Attr("type"));
                string what = SkillCodeConverter.Plain(SkillCodes.Commands, Attr("command"));
                if (Attr("command") == "SKILL_EVENT_COMMAND_CHANGE_ACTION") what = "go to action " + Attr("commandParameter");
                return "Event: " + (when.Length > 0 ? when : "?") + " → " + (what.Length > 0 ? what : "nothing");
            }
        }
        protected override string[] KnownAttributes { get { return new[] { "type", "arg", "command", "commandParameter", "loopCount", "effect" }; } }

        [Category("\t\tWhen"), DisplayName("When"), TypeConverter(typeof(EventTypeConverter)), Description("type. What sets the event off.")]
        public string Type { get { return Attr("type"); } set { SetText("type", value, 0); } }

        [Category("\t\tWhen"), DisplayName("Frame"),
         Description("arg. For \"After a number of frames\" and \"On a set frame\", the frame number. Other event types do not use it in stock files. At most 31 bytes.")]
        public string Arg { get { return Attr("arg"); } set { SetText("arg", value, 31); } }

        [Category("\t\tWhen"), DisplayName("Animation loops"),
         Description("loopCount. Only read for \"When the animation ends\": how many times the animation plays first. Empty means 1.")]
        public string LoopCount { get { return Attr("loopCount"); } set { SetNumber("loopCount", value, true); } }

        [Category("\tThen"), DisplayName("Do"), TypeConverter(typeof(CommandConverter)), Description("command. What happens when the event goes off.")]
        public string Command { get { return Attr("command"); } set { SetText("command", value, 0); } }

        [Category("\tThen"), DisplayName("Parameter"),
         Description("commandParameter. For \"Switch to another action\", the action ID to switch to. Stock files mostly use 0 for the other commands. At most 31 bytes.")]
        public string CommandParameter { get { return Attr("commandParameter"); } set { SetText("commandParameter", value, 31); } }

        [Category("\tThen"), DisplayName("Effect (shortcut)"),
         Description("effect. Names one effect to create. When this is set, the game ignores the Effect entries under this event.")]
        public string EffectShortcut { get { return Attr("effect"); } set { SetText("effect", value, 0); } }

        public override IEnumerable<string> Problems()
        {
            foreach (string p in CheckCode("type", "The event type", SkillCodes.EventTypes, "the event never goes off.")) yield return p;
            foreach (string p in CheckCode("command", "The command", SkillCodes.Commands, "the game reads it as -1 and does nothing.")) yield return p;
            foreach (string p in CheckLength("arg", "The frame", 31)) yield return p;
            foreach (string p in CheckLength("commandParameter", "The parameter", 31)) yield return p;
            int effects = SkillXml.Elements(Element, "Effect").Count();
            if (effects > 2) yield return "There are " + effects + " effects, but an event has room for 2; the rest overwrite the next event.";
            if (effects > 0 && Element.HasAttribute("effect")) yield return "The effect shortcut is set, so the " + effects + " effect entries are ignored.";
            if (Element.HasAttribute("loopCount") && Attr("type") != "SKILL_EVENT_TYPE_ANIMATION_END") yield return "Animation loops is only read for \"When the animation ends\".";
            foreach (XmlElement child in SkillXml.Elements(Element))
                if (child.Name != "Effect") yield return "<" + child.Name + "> inside an event is not read by the game.";
        }
    }

    internal sealed class EffectNode : SkillNode
    {
        public EffectNode(SkillEntry entry, XmlElement element) : base(entry, element) { }
        public override string Label { get { return "Effect: " + Attr("name"); } }
        protected override string[] KnownAttributes { get { return new[] { "name", "coord", "shotType", "shotParam1", "shotParam2", "planeDir", "targetDir" }; } }

        [Category("\t\tEffect"), DisplayName("Effect skill"), Description("name. ID of the skill to create, usually from another chunk such as 1efc_e_hitl01. At most 31 bytes.")]
        public string Name { get { return Attr("name"); } set { SetText("name", value, 31); } }

        [Category("\t\tEffect"), DisplayName("Coord"), Description("coord. Bone or dummy to create it at, such as 1efc_dmy01. At most 31 bytes.")]
        public string Coord { get { return Attr("coord"); } set { SetText("coord", value, 31); } }

        [Category("\tPlacement"), DisplayName("Placement"), TypeConverter(typeof(ShotTypeConverter)),
         Description("shotType. Where and how the effect is placed. Unknown values use \"At the skill\".")]
        public string ShotType { get { return Attr("shotType"); } set { SetText("shotType", value, 0); } }

        [Category("\tPlacement"), DisplayName("Count"),
         Description("shotParam1. For \"Fan out sideways\" and \"Random spread\", how many to create (from stock files).")]
        public string ShotParam1 { get { return Attr("shotParam1"); } set { SetNumber("shotParam1", value, true); } }

        [Category("\tPlacement"), DisplayName("Spread"),
         Description("shotParam2. For \"Fan out sideways\", the angle between them; for \"Random spread\", how far apart (from stock files).")]
        public string ShotParam2 { get { return Attr("shotParam2"); } set { SetNumber("shotParam2", value, true); } }

        [Category("\tPlacement"), DisplayName("Flat direction"), Description("planeDir. Points the effect along the ground.")]
        public bool PlaneDir { get { return Flag("planeDir", "true"); } set { SetFlag("planeDir", value, "true"); } }

        [Category("\tPlacement"), DisplayName("Face the target"), Description("targetDir. Points the effect toward the target.")]
        public bool TargetDir { get { return Flag("targetDir", "true"); } set { SetFlag("targetDir", value, "true"); } }

        public override IEnumerable<string> Problems()
        {
            if (Attr("name").Length == 0) yield return "No effect skill is set, so nothing is created.";
            foreach (string p in CheckLength("name", "The effect skill", 31)) yield return p;
            foreach (string p in CheckLength("coord", "The coord", 31)) yield return p;
            foreach (string p in CheckCode("shotType", "The placement", SkillCodes.ShotTypes, "the game uses \"At the skill\".")) yield return p;
        }
    }

    internal sealed class HomingNode : SkillNode
    {
        public HomingNode(SkillEntry entry, XmlElement element) : base(entry, element) { }
        public override string Label { get { return "Homing" + (Attr("skillHomingSkillName").Length > 0 ? ": " + Attr("skillHomingSkillName") : ""); } }
        protected override string[] KnownAttributes { get { return new[] { "skillHomingSkillName", "skillHomingDummy", "skillHomingActionNum", "playerHomingDummy", "useEnemyHoming" }; } }

        [Category("\t\tFollow a skill"), DisplayName("Skill to follow"), Description("skillHomingSkillName. ID of another skill this one follows. At most 31 bytes.")]
        public string SkillName { get { return Attr("skillHomingSkillName"); } set { SetText("skillHomingSkillName", value, 31); } }

        [Category("\t\tFollow a skill"), DisplayName("Its dummy"), Description("skillHomingDummy. Bone or dummy of that skill to follow. At most 31 bytes.")]
        public string SkillDummy { get { return Attr("skillHomingDummy"); } set { SetText("skillHomingDummy", value, 31); } }

        [Category("\t\tFollow a skill"), DisplayName("Its action"), Description("skillHomingActionNum. Action of that skill to follow. -1 in most stock files.")]
        public string ActionNum { get { return Attr("skillHomingActionNum"); } set { SetNumber("skillHomingActionNum", value, false); } }

        [Category("\tFollow the player"), DisplayName("Player dummy"), Description("playerHomingDummy. Bone of the character to follow, such as spine1. At most 31 bytes.")]
        public string PlayerDummy { get { return Attr("playerHomingDummy"); } set { SetText("playerHomingDummy", value, 31); } }

        [Category("\tFollow the player"), DisplayName("Follow the opponent"),
         Description("useEnemyHoming. Follows the opponent instead. The game only accepts True with a capital T.")]
        public bool UseEnemyHoming { get { return Flag("useEnemyHoming", "True"); } set { SetFlag("useEnemyHoming", value, "True"); } }

        public override IEnumerable<string> Problems()
        {
            foreach (string p in CheckLength("skillHomingSkillName", "The skill to follow", 31)) yield return p;
            foreach (string p in CheckLength("skillHomingDummy", "The dummy", 31)) yield return p;
            foreach (string p in CheckLength("playerHomingDummy", "The player dummy", 31)) yield return p;
            if (Attr("useEnemyHoming") == "true") yield return "useEnemyHoming is \"true\"; the game only accepts \"True\", so it is off.";
        }
    }

    internal sealed class DecalNode : SkillNode
    {
        public DecalNode(SkillEntry entry, XmlElement element) : base(entry, element) { }
        public override string Label { get { return "Decal: " + Attr("decalTextureName"); } }
        protected override string[] KnownAttributes { get { return new[] { "skillDecalType", "decalTextureName", "decalHeightScale", "decalWidthScale" }; } }

        [Category("\tDecal"), DisplayName("When"), TypeConverter(typeof(DecalTypeConverter)), Description("skillDecalType. Leave the mark where the skill hits, or along its path.")]
        public string DecalType { get { return Attr("skillDecalType"); } set { SetText("skillDecalType", value, 0); } }

        [Category("\tDecal"), DisplayName("Texture"), Description("decalTextureName. Texture of the mark, such as t01. At most 31 bytes.")]
        public string Texture { get { return Attr("decalTextureName"); } set { SetText("decalTextureName", value, 31); } }

        [Category("\tDecal"), DisplayName("Height scale"), Description("decalHeightScale. Size of the mark front to back.")]
        public string HeightScale { get { return Attr("decalHeightScale"); } set { SetNumber("decalHeightScale", value, false); } }

        [Category("\tDecal"), DisplayName("Width scale"), Description("decalWidthScale. Size of the mark side to side.")]
        public string WidthScale { get { return Attr("decalWidthScale"); } set { SetNumber("decalWidthScale", value, false); } }

        public override IEnumerable<string> Problems()
        {
            foreach (string p in CheckCode("skillDecalType", "The decal type", SkillCodes.DecalTypes, "the game reads it as -1.")) yield return p;
            foreach (string p in CheckLength("decalTextureName", "The texture", 31)) yield return p;
        }
    }

    // Anything the game does not read as its own entry; shown read-only so nothing is hidden.
    internal sealed class OtherElementNode : SkillNode
    {
        public OtherElementNode(SkillEntry entry, XmlElement element) : base(entry, element) { }
        public override string Label { get { return "<" + Element.Name + ">"; } }
        protected override string[] KnownAttributes { get { return Element.Attributes.Cast<XmlAttribute>().Select(a => a.Name).ToArray(); } }

        [Category("\tElement"), DisplayName("XML"), ReadOnly(true), Description("The element as it is in the file. Delete it from the tree if it is not wanted.")]
        public string Xml { get { return Element.OuterXml; } }

        public override IEnumerable<string> Problems()
        {
            XmlElement parent = Element.ParentNode as XmlElement;
            if (parent != null && parent.Name == "Action")
                yield return "The game does not know <" + Element.Name + ">. Inside an action it treats it as a movement value: without a value attribute the game crashes, with one it overwrites \"Can be hit by attacks\".";
            else
                yield return "The game does not read <" + Element.Name + "> here.";
        }
    }
}
