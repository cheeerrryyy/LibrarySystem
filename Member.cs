using System;
using System.Collections.Generic;

namespace LibrarySystem
{
    public class Member
    {
        private readonly string name;
        private List<LibraryItem> borrowedItems;
        public string Name { get { return name; } }
        public Member(string name)
        {
            this.name = name;
            this.borrowedItems = new List<LibraryItem>();
        }
        public string BorrowItem(LibraryItem item)
        {
            if (borrowedItems.Count >= 3)
            {
                return "You cannot borrow more than 3 items.";
            }
            else
            {
                borrowedItems.Add(item);
                return $"Item '{item.Title}' has been added to {name}'s borrowed books list.";
            }
        }
        public string ReturnItem(LibraryItem item)
        {
            if (borrowedItems.Contains(item))
            {
                borrowedItems.Remove(item);
                return $"Item '{item.Title}' has been successfully returned.";
            }
            else
            {
                return "The item was not in the list of borrowed items.";
            }
        }
        public List<LibraryItem> GetBorrowedItems()
        {
            return borrowedItems;
        }
    }
}