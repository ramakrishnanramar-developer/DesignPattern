using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection.Metadata;
using System.Text;

namespace DesignPattern.Structural
{
    public interface IFileSystem
    {
        void Display();
    }
    public class File : IFileSystem
    {
        public string _name;
        public File(string name)
        {
            _name = name;
        }
        public void Display()
        {
            Console.WriteLine($"File:{_name}");
        }
    }
    public class Folder : IFileSystem
    {
        public string _name;
        private readonly List<IFileSystem> _items = new();
        public Folder(string name)
        {
            _name = name;
        }
        public void Add(IFileSystem fileSystem)
        {
            _items.Add(fileSystem);
        }

        public void Display()
        {
            Console.WriteLine($"Folder:{_name}");
            foreach (var item in _items)
            {
                item.Display();
            }
        }
    }
}
