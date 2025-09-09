using System;
using LibrarySystem;

LibraryManager library = new LibraryManager();

library.AddItem(new Novel(1, "The Great Gatsby", "F. Scott Fitzgerald"));
library.AddItem(new Novel(4, "To Kill a Mockingbird", "Harper Lee"));
library.AddItem(new Magazine(2, "National Geographic", 150));
library.AddItem(new TextBook(3, "Introduction to Algorithms", "MIT Press"));

Member alice = new Member("Alice");

Member bob = new Member("Bob");

library.RegisterMember(alice);
library.RegisterMember(bob);

library.ShowCatalog();

LibraryItem? item = library.FindItemById(1);

if (item != null)
{
    Console.WriteLine(alice.BorrowItem(item));
}

item = library.FindItemById(2);
if (item != null)
{
    Console.WriteLine(alice.BorrowItem(item));
}

item = library.FindItemById(3);
if (item != null)
{
    Console.WriteLine(alice.BorrowItem(item));
}

item = library.FindItemById(4);

if (item != null)
{
    Console.WriteLine(alice.BorrowItem(item));
}
