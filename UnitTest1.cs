using System.ComponentModel;

namespace xunitdemo
{
    public class UnitTest1
    {
       // [Fact]          //without this keyword it wll not test,works without parmeter only
        [Theory]        //use for methods with parameter
        [MemberData(nameof(TestData))]
        [Trait("UnitTest","jos")]
        public void Test1(int a,int b,int c)
        {
            Class1 ob=new Class1();
            var res = ob.add(a, b);
            Assert.Equal(c,res);
            
        }
       
        
        public void Test2()
        {

        }
        public static IEnumerable<object[]> TestData => new List<object[]>
        {
            new object[]{2,3,5},
            new object[]{4,5,9}
        };
    }
}