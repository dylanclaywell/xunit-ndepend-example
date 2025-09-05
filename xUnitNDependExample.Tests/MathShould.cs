namespace xUnitNDependExample.Tests
{
    public class MathShould
    {
        [Fact]
        public void Add_Numbers_Correctly()
        {
            var result = Core.Math.Add(2, 3);
            Assert.Equal(5, result);
        }
    }
}