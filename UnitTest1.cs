using System.ComponentModel.DataAnnotations;

namespace nUnitdemo
{
    //unit testing happens here
    public class Tests
    {
         [Test]
        public void Deposit_IncreasesBalance()
        {

            var account = new BankAccount("Alice", 100m);
           
            account.Deposit(50m);

            
            Assert.That(account.Balance, Is.EqualTo(150m));
        }

        [Test]
        public void Withdraw_DecreasesBalance()
        {
            
            var account = new BankAccount("Bob", 200m);

            account.Withdraw(50m);

           
            Assert.That(account.Balance, Is.EqualTo(150m));
        }

        [Test]
        public void Withdraw_BeyondBalance_ThrowsException()
        {
            var account = new BankAccount("Charlie", 100m);

            
            Assert.Throws<InvalidOperationException>(() => account.Withdraw(200m));
        }
        [Test]
        public void testpalin()
        {
            Mycode ob = new Mycode();
            // bool ans = ob.IsPalindrome("madam");
            // bool ans = ob.IsPalindrome("welcome");
            bool ans = ob.IsPalindrome("");
            Assert.That(ans, Is.True);

        }
        [Test]
       
        public void TestDay_IsWeekend()
        {
            Mycode ms = new Mycode();
            DateTime dt = new DateTime(2026, 1, 24); 
            bool day = ms.IsWeekend(dt);
            Assert.That(day, Is.True);
        }

        [Test]
        [TestCase(20)]         
        
        public void testeven(int n)
        {
            Mycode ob = new Mycode();
            bool res = ob.IsEven(n);
            Assert.That(res, Is.True);
        }

        [Test]
        [TestCase(10)]

        public void testage(int n)
        {
            Mycode ob = new Mycode();
            var ex=Assert.Throws<ArgumentException>(() => ob.CheckAge(n));
            Assert.That(ex.Message, Is.EqualTo("Age must be 18 or older"));
        }
        




















        [Test]
       public void testadd()
        {
            //A A A(Arrange,Act,Assert)are the steps to be followed
            //Arrange is where we set up the variable and object for the test
            Mycode ob=new Mycode();         //initialise object for the class which contains method to test
            int a = 10;
            int b = 20;
            //Act is where we execute the method
            int res=ob.addnums(a,b);
            //assert is where we check the results of testing
            Assert.That(30, Is.EqualTo(res));                   //30 IS EXPECTED OUTPUT
                    
        }
       
        [Test]
        public void testgreat()
        {
            Mycode ob=new Mycode();
            int a = 30;
            int b = 20;
            int res=ob.greatest(a,b);
            Assert.That(30,Is.EqualTo(res));
        }
        /*   [TestCase(10,20,30)]         //(num1,num2,expected output)
           [TestCase(-10, -20, -30)]
           [TestCase(-10, 20, 10)]
           [TestCase(10, -20, -10)] */

        
        [Test]
        [TestCaseSource(nameof(GetDataForGreatest))]
        public void testadd1(int a,int b,int exp)
        {
            Mycode ob= new Mycode();
            int res= ob.addnums(a,b);
            Assert.That(exp,Is.EqualTo(res));
        }

        public static IEnumerable<TestCaseData>GetDataForGreatest()
        {
            //using yield allow us to return multple values
            yield return new TestCaseData(10,20,30);
            yield return new TestCaseData(-10, -20, -30);
            yield return new TestCaseData(10, -20, -10);
            yield return new TestCaseData(-10, 20, 10);

        }
        [Test]
        [TestCaseSource(nameof(GetDatafromcsv))]
        public void testadd2(int a, int b, int exp)
        {
            Mycode ob = new Mycode();
            int res = ob.addnums(a, b);
            Assert.That(exp, Is.EqualTo(res));
        }
        static IEnumerable<object[]>GetDatafromcsv()
        {
            foreach(var line in File.ReadLines("c:\\1201\\VALUES.csv"))
            {
                var parts=line.Split(',');
                yield return new object[]
                    {
                    int.Parse(parts[0]),
                    int.Parse(parts[1]),
                    int.Parse(parts[2]),
                    

                    };

            }
        }
        [Test]
        public void testdivide()
        {
            
                Mycode ob = new Mycode();
                Assert.Throws<DivideByZeroException>(() => ob.divide(1, 0));
            

        }
        [Test]
        [TestCase("sams")]         //(num1,num2,expected output)
        [TestCase("success")]
        public void showstring(string s)
        {
            Mycode ob = new Mycode();
            string res = ob.show(s);
            Assert.That(res, Does.StartWith("s"));
            Assert.That(res, Does.EndWith("s"));
        }
        [Test]
        public void testshowcountries()
        {
            Mycode ob=new Mycode();
            List<string>res = ob.showcountries();
            Assert.That(res, Does.Contain("India"));
            Assert.That(res.Count,Is.EqualTo(5));
            Assert.That(res, Is.Not.Empty);

            

        }
    }
}