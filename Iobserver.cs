using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    /// <summary>Observer pattern: anything that wants to hear about duel events implements this.</summary>
    public interface Iobserver
    {
        void Update(string message);
    }
}

