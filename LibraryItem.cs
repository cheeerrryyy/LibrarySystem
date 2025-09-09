using System;

namespace LibrarySystem
{
    public enum ItemType
    {
        Novels,
        Magazine,
        TextBook
    }

    public class LibraryItem
    {
        private readonly int id;
        private readonly string title;
        public ItemType Type { get; private set; }
        public int Id { get { return id; } }
        public string Title { get { return title; } }
        public LibraryItem(int id, string title, ItemType type)
        {
            this.id = id;
            this.title = title;
            this.Type = type;
        }
          public virtual string GetDetails()
        {
            throw new NotImplementedException();
        }
    }
}