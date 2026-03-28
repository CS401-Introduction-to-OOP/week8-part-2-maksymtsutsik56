using System.ComponentModel;

namespace Week8
{
    internal class ResourceManager<T> where T : Resource
    {
        private List<T> _resources;
        public ResourceManager()
        {
            _resources = new();
        }

        public void Add(T item)
        {
            _resources.Add(item);
        }

        public void OpenAll()
        {
            foreach (T item in _resources)
            {
                item.Open();
            }
        }
        public void CloseAll()
        {
            foreach (T item in _resources)
            {
                item.Close();
            }
        }
    }
}