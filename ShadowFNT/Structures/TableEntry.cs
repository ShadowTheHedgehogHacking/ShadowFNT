namespace ShadowFNT.Structures {
    public struct TableEntry {
        public int subtitleAddress;
        public int messageIdBranchSequence;
        public EntryType entryType;
        public int subtitleActiveTime;
        public int audioId;
        public string subtitle;

        // E3 only
        public int e3Unknown1;
        public int e3Unknown2;

        public override string ToString() {
            if (subtitle.Equals("\0"))
                return "NULL SUBTITLE | Address: " + subtitleAddress.ToString();
            return subtitle;
        }
    }
}
