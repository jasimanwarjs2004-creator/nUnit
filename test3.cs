using Mylib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace nUnitdemo
{
    internal class test3
    {

        [Test]
        public void method4()
        {
            Mathclass ob=new Mathclass();
            string res = ob.show();
            double mul = ob.multiply(10.0, 20.0);
            bool che = ob.findchar('a');
            Assert.That("Hello", Is.EqualTo(res));
            Assert.That(200.0, Is.EqualTo(mul));
            Assert.That(true, Is.True);

        }
    }
}
