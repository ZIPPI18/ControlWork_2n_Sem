using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Control_Work
{
    public delegate void ItemEventHandler<T>(T item);

    public class Storage<T>
    {
        private readonly List<T> _items = new List<T>();

        public event ItemEventHandler<T> ItemAdded;

        public event ItemEventHandler<T> ItemSelected;

        public void Add(T item)
        {
            _items.Add(item);
            ItemAdded?.Invoke(item);
        }

        public IEnumerable<T> FilterLazy(IFilter<T> filter)
        {
            foreach (var item in _items)
            {
                if (filter.IsMatch(item))
                {
                    ItemSelected?.Invoke(item);

                    yield return item;
                }
            }
        }

        public IReadOnlyList<T> GetAll() => _items.AsReadOnly();
    }
}
