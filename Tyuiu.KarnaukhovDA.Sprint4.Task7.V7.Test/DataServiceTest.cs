using Tyuiu.KarnaukhovDA.Sprint4.Task7.V7.Lib;
namespace Tyuiu.KarnaukhovDA.Sprint4.Task7.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            int n = 4;
            int m = 2;
            int[,] mtrx = new int[n, m];
            string str = "31415926";

            DataService ds = new DataService();
            int res = ds.Calculate(n, m, str);

            int wait = 5; 

            Assert.AreEqual(wait, res);
        }
    }
}
