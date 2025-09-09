using System;
using System.Collections.Generic;

namespace LibrarySystem
{
    public enum ItemType { Novels, Magazine, TextBook }

    public abstract class LibraryItem
    {
        private readonly int id;
        private readonly string title;
        public ItemType ItemType { get; }
        public int Id => id;
        public string Title => title;

        protected LibraryItem(int id, string title, ItemType itemType)
        {
            this.id = id;
            this.title = title;
            this.ItemType = itemType;
        }

        public abstract string GetDetails();
    }

    public class Novel : LibraryItem
    {
        private readonly string author;
        public string Author => author;

        public Novel(int id, string title, string author)
            : base(id, title, ItemType.Novels) => this.author = author;

        public override string GetDetails() => $"Novel: {Title}, Author: {Author}";
    }

    public class Magazine : LibraryItem
    {
        private readonly int issueNumber;
        public int IssueNumber => issueNumber;

        public Magazine(int id, string title, int issueNumber)
            : base(id, title, ItemType.Magazine) => this.issueNumber = issueNumber;

        public override string GetDetails() => $"Magazine: {Title}, Issue #{IssueNumber}";
    }

    public class TextBook : LibraryItem
    {
        private readonly string publisher;
        public string Publisher => publisher;

        public TextBook(int id, string title, string publisher)
            : base(id, title, ItemType.TextBook) => this.publisher = publisher;

        public override string GetDetails() => $"TextBook: {Title}, Publisher: {Publisher}";
    }

    public class Member
    {
        private readonly string name;
        public string Name => name;
        private readonly List<LibraryItem> borrowedItems = new();

        public Member(string name) => this.name = name;

        public string BorrowItem(LibraryItem item)
        {
            if (borrowedItems.Count >= 3)
                return "You cannot borrow more than 3 items.";
            borrowedItems.Add(item);
            return $"Item '{item.Title}' has been added to {name}'s list of borrowed books.";
        }

        public string ReturnItem(LibraryItem item)
        {
            if (borrowedItems.Remove(item))
                return $"Item '{item.Title}' has been successfully returned.";
            return $"Item '{item.Title}' was not in the list of borrowed items.";
        }

        public List<LibraryItem> GetBorrowedItems() => borrowedItems;
    }

    public class LibraryManager
    {
        private readonly List<LibraryItem> catalog = new();
        private readonly List<Member> members = new();

        public void AddItem(LibraryItem item) => catalog.Add(item);
        public void RegisterMember(Member member) => members.Add(member);

        public void ShowCatalog()
        {
            foreach (var item in catalog)
                Console.WriteLine(item.GetDetails());
        }

        public LibraryItem? FindItemById(int id) => catalog.Find(i => i.Id == id);
        public Member? FindMemberByName(string name) => members.Find(m => m.Name == name);
    }

    internal class Program
    {
        static void Main()
        {
            LibraryManager library = new();

            library.AddItem(new Novel(1, "1984", "George Orwell"));
            library.AddItem(new Magazine(2, "National Geographic", 202));
            library.AddItem(new TextBook(3, "Physics 101", "Pearson"));

            Member alice = new("alice");
            Member bob = new("bob");
            library.RegisterMember(alice);
            library.RegisterMember(bob);

            Console.WriteLine("=== Library Catalog ===");
            library.ShowCatalog();
            Console.WriteLine();

            var item1 = library.FindItemById(1);
            var item2 = library.FindItemById(2);
            var item3 = library.FindItemById(3);

            Console.WriteLine(alice.BorrowItem(item1!));
            Console.WriteLine(alice.BorrowItem(item2!));
            Console.WriteLine(alice.BorrowItem(item3!));
            Console.WriteLine();

            var newNovel = new Novel(4, "Animal Farm", "George Orwell");
            Console.WriteLine(alice.BorrowItem(newNovel));
            Console.WriteLine();

            Console.WriteLine(alice.ReturnItem(item1!));
            Console.WriteLine(alice.ReturnItem(newNovel));
            Console.WriteLine();

            Console.WriteLine(alice.BorrowItem(newNovel));
            Console.WriteLine();

            Console.WriteLine("=== Alice's current borrowed items ===");
            foreach (var item in alice.GetBorrowedItems())
                Console.WriteLine(item.GetDetails());
        }
    }
}