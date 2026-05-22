using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Control_Work
{
    public class Quest
    {
        public string Title { get; }
        public string Status { get; }
        public int Reward { get; }

        public Quest(string title, string status, int reward)
        {
            Title = title;
            Status = status;
            Reward = reward;
        }

        public override string ToString()
        {
            return ($"{Title} | {Status} | {Reward}");
        }
    }
}
