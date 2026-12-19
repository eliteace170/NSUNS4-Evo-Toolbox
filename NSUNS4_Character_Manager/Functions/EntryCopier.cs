using System;
using System.Collections;
using System.Reflection;

namespace NSUNS4_Character_Manager.Functions {
    // Copies one entry between two param editors of the same type.
    // An editor keeps each entry field in its own List; any public List field whose
    // length equals the entry count is treated as an entry field, so fields added to an
    // editor later are carried over too.
    public static class EntryCopier {
        public static int GetEntryCount(object editor, string countField = null) {
            foreach (string name in countField != null ? new[] { countField } : new[] { "EntryCount", "entryCount" }) {
                FieldInfo f = editor.GetType().GetField(name, BindingFlags.Public | BindingFlags.Instance);
                if (f != null && f.FieldType == typeof(int))
                    return (int)f.GetValue(editor);
            }
            throw new InvalidOperationException(editor.GetType().Name + " has no entry count field");
        }

        static void SetEntryCount(object editor, int value, string countField) {
            foreach (string name in countField != null ? new[] { countField } : new[] { "EntryCount", "entryCount" }) {
                FieldInfo f = editor.GetType().GetField(name, BindingFlags.Public | BindingFlags.Instance);
                if (f != null && f.FieldType == typeof(int)) {
                    f.SetValue(editor, value);
                    return;
                }
            }
        }

        // Copies entry srcIndex of src into dst. dstIndex < 0 appends a new entry.
        // Returns the entry's index in dst. For editors with several tables, countField
        // names that table's count and fieldPrefix limits the copy to its lists.
        public static int CopyEntry(object src, int srcIndex, object dst, int dstIndex, string countField = null, string fieldPrefix = null) {
            if (src.GetType() != dst.GetType())
                throw new ArgumentException("Editors must be the same type");
            int srcCount = GetEntryCount(src, countField);
            int dstCount = GetEntryCount(dst, countField);
            bool append = dstIndex < 0;
            foreach (FieldInfo f in src.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance)) {
                if (!typeof(IList).IsAssignableFrom(f.FieldType) || f.FieldType.IsArray)
                    continue;
                if (fieldPrefix != null && !f.Name.StartsWith(fieldPrefix, StringComparison.Ordinal))
                    continue;
                IList s = f.GetValue(src) as IList;
                IList d = f.GetValue(dst) as IList;
                if (s == null || d == null || s.Count != srcCount || d.Count != dstCount)
                    continue;
                object value = CloneValue(s[srcIndex]);
                if (append)
                    d.Add(value);
                else
                    d[dstIndex] = value;
            }
            if (append) {
                SetEntryCount(dst, dstCount + 1, countField);
                return dstCount;
            }
            return dstIndex;
        }

        // Removes every entry for which keep(index) is false, from every per-entry list,
        // so fields added to an editor later stay lined up with their entries.
        public static void KeepEntries(object editor, Func<int, bool> keep, string countField = null, string fieldPrefix = null) {
            int count = GetEntryCount(editor, countField);
            bool[] keepIndex = new bool[count];
            int kept = 0;
            for (int i = 0; i < count; i++) {
                keepIndex[i] = keep(i);
                if (keepIndex[i]) kept++;
            }
            foreach (FieldInfo f in editor.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance)) {
                if (!typeof(IList).IsAssignableFrom(f.FieldType) || f.FieldType.IsArray)
                    continue;
                if (fieldPrefix != null && !f.Name.StartsWith(fieldPrefix, StringComparison.Ordinal))
                    continue;
                IList list = f.GetValue(editor) as IList;
                if (list == null || list.Count != count)
                    continue;
                for (int i = count - 1; i >= 0; i--) {
                    if (!keepIndex[i])
                        list.RemoveAt(i);
                }
            }
            SetEntryCount(editor, kept, countField);
        }

        static object CloneValue(object value) {
            if (value is Array arr)
                return arr.Clone();
            return value;
        }
    }
}
