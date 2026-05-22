using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Control_Work
{
    public class ExpensiveQuestFilter : IFilter<Quest>
    {
        public bool IsMatch(Quest quest)
        {
            if (quest.Reward >= 200)
            {
                return true;
            }
            else
                return false;
        }
    }
}
