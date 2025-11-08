using System;
using System.Windows.Forms;

namespace Estructuras_dinámicas_lineales
{
    public partial class Form1 : Form
    {
        private HistoryList<DocState> history;

        public Form1()
        {
            InitializeComponent();
            history = new HistoryList<DocState>(50);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            history.Push(new DocState { Text = "" });
            UpdateButtons();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            history.Push(new DocState { Text = textBox1.Text });
            UpdateButtons();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            var state = history.UndoOrDefault(history.Current.Value);
            textBox1.Text = state.Text;
            UpdateButtons();
        }


        private void button3_Click(object sender, EventArgs e)
        {
            var state = history.RedoOrDefault(history.Current.Value);
            textBox1.Text = state.Text;
            UpdateButtons();
        }


        private void UpdateButtons()
        {
            button2.Enabled = history.CanUndo;
            button3.Enabled = history.CanRedo;
        }
    }




    public class DocState
    {
        public string Text { get; set; }
    }


    public class HistoryNode<T>
    {
        public T Value;
        public HistoryNode<T> Prev;
        public HistoryNode<T> Next;

        public HistoryNode(T value)
        {
            Value = value;
        }
    }


    public class HistoryList<T>
    {
        private int capacity;
        public HistoryNode<T> Head;
        public HistoryNode<T> Current;
        public int Count { get; private set; }

        public HistoryList(int capacity = 20)
        {
            this.capacity = capacity;
        }

        public bool CanUndo => Current != null && Current.Prev != null;
        public bool CanRedo => Current != null && Current.Next != null;

        public void Push(T value)
        {
            var node = new HistoryNode<T>(value);


            if (Head == null)
            {
                Head = node;
                Current = node;
                Count = 1;
                return;
            }


            Current.Next = null;


            node.Prev = Current;
            Current.Next = node;
            Current = node;
            Count++;


            if (Count > capacity)
            {
                Head = Head.Next;
                Head.Prev = null;
                Count--;
            }
        }

        public T UndoOrDefault(T defaultValue)
        {
            if (CanUndo)
            {
                Current = Current.Prev;
                return Current.Value;
            }
            return defaultValue;
        }

        public T RedoOrDefault(T defaultValue)
        {
            if (CanRedo)
            {
                Current = Current.Next;
                return Current.Value;
            }
            return defaultValue;
        }
    }
}
