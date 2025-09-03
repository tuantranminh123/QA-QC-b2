using Microsoft.VisualStudio.TestTools.UnitTesting;
using QC;

namespace QCTest2
{
    [TestClass]
    public class Test1
    {
        private readonly Class1 quadratic = new Class1();

        [TestMethod]
        public void TestVoSoNghiem()
        {
            string result = quadratic.Solve(0, 0, 0);
            Assert.AreEqual("Phương trình có vô số nghiệm", result);
        }

        [TestMethod]
        public void TestVoNghiem()
        {
            string result = quadratic.Solve(0, 0, 5);
            Assert.AreEqual("Phương trình vô nghiệm", result);
        }

        [TestMethod]
        public void TestBacNhat()
        {
            string result = quadratic.Solve(0, 2, 4);
            Assert.AreEqual("Phương trình bậc nhất có nghiệm: x = -2", result);
        }

        [TestMethod]
        public void TestVoNghiemThuc()
        {
            string result = quadratic.Solve(1, 0, 1);
            Assert.AreEqual("Phương trình vô nghiệm thực", result);
        }

        [TestMethod]
        public void TestNghiemKep()
        {
            string result = quadratic.Solve(1, 2, 1);
            Assert.AreEqual("Phương trình có nghiệm kép: x = -1", result);
        }

        [TestMethod]
        public void TestHaiNghiemPhanBiet()
        {
            string result = quadratic.Solve(1, -5, 6);
            Assert.AreEqual("Phương trình có hai nghiệm phân biệt: x₁ = 3, x₂ = 2", result);
        }
    }
}
