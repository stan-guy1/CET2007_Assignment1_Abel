using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    /// <summary>Observer that records every duel event in the text log (via the Logger singleton).</summary>
    public class DuelLogObserver : Iobserver
    {
        public void Update(string message)
        {
            Logger.Instance.Log(message);
        }
    }
}
