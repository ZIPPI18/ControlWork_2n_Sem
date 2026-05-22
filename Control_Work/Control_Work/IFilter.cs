using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Control_Work
{
    public interface IFilter<T>
    {
        bool IsMatch(T item);
    }
}