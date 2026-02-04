using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace nUnitdemo
{
    internal class lifecycle
    {
        //test lifecycle
      /*  [SetUp]                             //logic will be runned before running any test
        [TearDown]                          //runs the logic after running each test                       
        [OneTimeSetUp]                      //runs the logic before running all test
        [OneTimeTearDown]   */    //runs the logic after running all test
        [OneTimeSetUp]
        public void method1()
        { //best place to connect to database
            //best place for shared resources
            var res=File.AppendText("c:\\1201\\Lifecycle.txt");
            res.WriteLine("one time setup called");
            res.Dispose();            //if not diclosed,other cant access this
           
            
        }
        [OneTimeTearDown]
        public void method2()
        {
            //best place for closing database connection
            //dispose all unused object can be done here
            var res = File.AppendText("c:\\1201\\Lifecycle.txt");
            res.WriteLine("one time teardown called");
            res.Dispose();            
          

        }
        [SetUp]
        public void method3()
        {
            //best place for validate user or authentication code goes here
            var res = File.AppendText("c:\\1201\\Lifecycle.txt");
            res.WriteLine("setup called");
            res.Dispose();
           

        }
        [TearDown]
        public void method4()
        {
            //best place for closing methodlevel connection,disposing method level file
            //storing data in cache memory
            var res = File.AppendText("c:\\1201\\Lifecycle.txt");
            res.WriteLine("teardown called");
            res.Dispose();
            

        }
        [Test]
        public void method5()
        {
            var res = File.AppendText("c:\\1201\\Lifecycle.txt");
            res.WriteLine("test 1 called");
            res.Dispose();
            Assert.Pass();

        }
        [Test]
        public void method6()
        {
            var res = File.AppendText("c:\\1201\\Lifecycle.txt");
            res.WriteLine("test 2 called");
            res.Dispose();
            Assert.Pass();

        }
    }
}
