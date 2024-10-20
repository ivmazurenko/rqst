using System;

namespace kitten.Models
{
    public class SelectedRequestContext : ISelectedRequestContext
    {
        private Request? _value;

        public Request? Value
        {
            get => _value;
            set
            {
                _value = value;
                Changed?.Invoke(value);
            }
        }

        public event Action<Request?>? Changed;
    }
}