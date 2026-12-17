using GreenFactory.Domain;
using NUnit.Framework;

namespace GreenFactory.Tests.EditMode
{
    public sealed class LogLineTests
    {
        [Test]
        public void Format_CoData_TraVeDungDinhDangMotDong()
        {
            string actual = LogLine.Format("Inv", "press", "ok=true slot=2");

            Assert.That(actual, Is.EqualTo("[GF][Inv] evt=press ok=true slot=2"));
        }

        [Test]
        public void Format_KhongCoData_KhongCoKhoangTrangThua()
        {
            string actual = LogLine.Format("Boot", "ready");

            Assert.That(actual, Is.EqualTo("[GF][Boot] evt=ready"));
        }

        [Test]
        public void Format_DataChuaXuongDong_LamSachThanhMotDong()
        {
            string actual = LogLine.Format("Save", "write_ok", "rev=3\r\nbytes=128\nfallback=false");

            Assert.That(actual, Is.EqualTo("[GF][Save] evt=write_ok rev=3 bytes=128 fallback=false"));
            Assert.That(actual.Contains("\r"), Is.False);
            Assert.That(actual.Contains("\n"), Is.False);
        }

        [Test]
        public void Format_DataChiCoXuongDong_BoQuaData()
        {
            string actual = LogLine.Format("Wave", "rest_start", "\r\n\n");

            Assert.That(actual, Is.EqualTo("[GF][Wave] evt=rest_start"));
        }
    }
}
