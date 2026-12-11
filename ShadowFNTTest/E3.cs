using ShadowFNT;
using System;
using System.IO;
using System.Text;
using Xunit;

namespace ShadowFNTTest {
    public class E3 {
        private static readonly string[] subtitles = { "First\0", "Second line\0", "Third\0" };

        private static byte[] CreateE3File() {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(subtitles.Length);
            int address = 4 + 0x1C * subtitles.Length;
            for (int i = 0; i < subtitles.Length; i++) {
                writer.Write(address);
                writer.Write((i + 1) * 100);
                writer.Write(0xC8);
                writer.Write(60 + i);
                writer.Write(1000 + i);
                writer.Write(7 + i);
                writer.Write(-1 - i);
                address += subtitles[i].Length * 2 + 2;
            }
            foreach (var subtitle in subtitles)
                writer.Write(Encoding.Unicode.GetBytes(subtitle + "\0"));
            writer.Flush();
            return stream.ToArray();
        }

        private static void AssertAddressesMatchExport(FNT fnt) {
            var bytes = fnt.ToBytes();
            for (int i = 0; i < fnt.GetEntryTableCount(); i++) {
                var subtitle = fnt.GetEntrySubtitle(i);
                Assert.Equal(subtitle, Encoding.Unicode.GetString(bytes, fnt.GetEntrySubtitleAddress(i), subtitle.Length * 2));
            }
            Assert.Equal(fnt, FNT.ParseFNTFile("e3.fnt", ref bytes, "", true));
        }

        [Fact]
        public void Real_E3_File_OneToOne() {
            var file = Assets.Assets.STG0201EN_E3();
            Assert.Throws<ArgumentOutOfRangeException>(() => FNT.ParseFNTFile("stg0201_EN.fnt", ref file));

            var fnt = FNT.ParseFNTFile("stg0201_EN.fnt", ref file, "", true);
            Assert.Equal(3, fnt.GetEntryTableCount());
            Assert.Equal(file, fnt.ToBytes());
            fnt.RecomputeAllSubtitleAddresses();
            Assert.Equal(file, fnt.ToBytes());
        }

        [Fact]
        public void Parse_And_Export_OneToOne() {
            var file = CreateE3File();
            var fnt = FNT.ParseFNTFile("e3.fnt", ref file, "", true);
            Assert.True(fnt.IsE3);
            for (int i = 0; i < subtitles.Length; i++) {
                Assert.Equal(subtitles[i], fnt.GetEntrySubtitle(i));
                Assert.Equal((i + 1) * 100, fnt.GetEntryMessageIdBranchSequence(i));
                Assert.Equal(1000 + i, fnt.GetEntryAudioId(i));
                Assert.Equal(7 + i, fnt.GetTableEntry(i).e3Unknown1);
                Assert.Equal(-1 - i, fnt.GetTableEntry(i).e3Unknown2);
            }
            Assert.Equal(file, fnt.ToBytes());
            Assert.Equal(fnt, new FNT("e3.fnt", ref file, true));
        }

        [Fact]
        public void Modify_Keeps_Addresses_Valid() {
            var file = CreateE3File();
            var fnt = FNT.ParseFNTFile("e3.fnt", ref file, "", true);

            Assert.True(fnt.InsertEntry(150));
            AssertAddressesMatchExport(fnt);
            fnt.SetEntrySubtitle(1, "Inserted");
            AssertAddressesMatchExport(fnt);
            fnt.DeleteEntry(0);
            AssertAddressesMatchExport(fnt);

            int expectedAddress = fnt.GetEntrySubtitleAddress(0);
            fnt.RecomputeAllSubtitleAddresses();
            Assert.Equal(expectedAddress, fnt.GetEntrySubtitleAddress(0));
            AssertAddressesMatchExport(fnt);
        }

        [Fact]
        public void Default_Is_Retail_Format() {
            var file = Assets.Assets.STG0100EN_Original();
            var fnt = FNT.ParseFNTFile("stg0100_EN.fnt", ref file);
            Assert.False(fnt.IsE3);
            fnt.RecomputeAllSubtitleAddresses();
            Assert.Equal(4 + 0x14 * fnt.GetEntryTableCount(), fnt.GetEntrySubtitleAddress(0));
            Assert.Equal(file.AsSpan(0, 4).ToArray(), fnt.ToBytes().AsSpan(0, 4).ToArray());
        }
    }
}
