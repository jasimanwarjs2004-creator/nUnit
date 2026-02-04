using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nUnitdemo
{
    internal class unitest2
    {
       //skipping method
        [Test]
             
        public void method7()
        {
            Assert.Pass();
        }
        [Test]
        [Ignore("incomplete")]
        public void method8()
        {
            Assert.Pass();
        }








        [Test]
        [Category("Admin")]         //creating category(for grouped testing) select traits while run test
        public void method()
        {
            Assert.Pass();
        }
        [Test]
        [Category("Admin")]
        public void method2()
        {
            Assert.Pass();
        }
        [Test]
        [Category("HR")]
        public void method3()
        {
            Assert.Pass();
        }
        [Test]
        [Category("HR")]
        public void method4()
        {
            Assert.Pass();
        }
        [Test]
        [Category("sales")]
        public void method5()
        {
            Assert.Pass();
        }
        [Test]
        [Category("sales")]
        public void method6()
        {
            Assert.Pass();
        }
    }
}
