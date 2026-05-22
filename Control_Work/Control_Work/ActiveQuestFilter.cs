using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Control_Work
{
    public class ActiveQuestFilter : IFilter<Quest>
    {
        public bool IsMatch(Quest quest)
        {
            if (quest.Status == "Active")
            {
                return true;
            }
            else
                return false;
        }
    }
}
