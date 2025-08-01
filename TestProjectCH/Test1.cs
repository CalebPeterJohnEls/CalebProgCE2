

using prjIndexersICE1Part1;

namespace TestProjectCH
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestHp()
        {
            Characters ch = new Characters(200, "Jeff", "support", "Nom Nom");
            ch[0] = 200;
            Assert.AreEqual(ch[0], 200);
        }

        [TestMethod]
        public void TestUlt()
        {
            Characters ch = new Characters(200, "Jeff", "support", "Nom Nom");
            ch[4] = "Nom Nom";
            Assert.AreEqual(ch[4], "Nom Nom");
        }
        [TestMethod]
        public void TestName()
        {
            Characters ch = new Characters(200, "Jeff", "support", "Nom Nom");
            ch[2] = "Mag";
            Assert.AreEqual(ch[2], "Mag");
        }
       

        [TestMethod]
        public void testBreed()

        {
            Characters ch = new Characters(200, "Jeff", "support", "Nom Nom");
            Assert.AreEqual(ch["Class"], "Tank"); // string index

        }

        [TestMethod]
        public void updateAge()

        {

            Characters ch = new Characters(200, "Jeff", "support", "Nom Nom");

            ch["hp"] = 200; // string index

            Assert.AreEqual(ch["hp"], 200);

        }
    }
}
