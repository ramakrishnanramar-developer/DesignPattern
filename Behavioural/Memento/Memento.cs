using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Behavioural
{
    public class Editor
    {
        public string Text { get; set; }
        public EditorMemento Save() => new EditorMemento(Text);
        public void Restore(EditorMemento m) => Text = m.Text;
    }

    public class EditorMemento
    {
        public string Text { get; }
        public EditorMemento(string text) => Text = text;
    }
    public class History
    {
        private Stack<EditorMemento> _undos = new Stack<EditorMemento>();

        public void Push(EditorMemento state) => _undos.Push(state);
        public EditorMemento Pop() => _undos.Pop();
    }
}
