using System;

namespace DelegateHome.BaseEntity
{
    internal class Category
    {
        private static int _idCounter = 1;

        public int Id { get; private set; }
        public string Name { get; private set; }
        public DateTime CreatedDate { get; private set; }

        public Category(string name)
        {
            Id = _idCounter++;
            Name = name;
            CreatedDate = DateTime.Now;
        }

        public void SetName(string name)
        {
            if (!string.IsNullOrWhiteSpace(name))
                Name = name;
        }
    }
}
