using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    /// <summary>
    /// Small helper so the tests do not depend on which MSTest version is installed.
    /// Expect.Throws&lt;T&gt; passes only if EXACTLY exception type T is thrown.
    /// </summary>
    public static class Expect
    {
        public static T Throws<T>(Action action) where T : Exception
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                T expected = ex as T;
                if (expected != null && ex.GetType() == typeof(T))
                    return expected;

                Assert.Fail("Expected " + typeof(T).Name + " but got " + ex.GetType().Name + ": " + ex.Message);
            }

            Assert.Fail("Expected " + typeof(T).Name + " but no exception was thrown.");
            return null;
        }
    }
}
