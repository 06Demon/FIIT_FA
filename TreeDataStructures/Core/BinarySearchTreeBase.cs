using System.Collections;
using System.Diagnostics.CodeAnalysis;
using TreeDataStructures.Interfaces;

namespace TreeDataStructures.Core;

public abstract class BinarySearchTreeBase<TKey, TValue, TNode>(IComparer<TKey>? comparer = null) 
    : ITree<TKey, TValue>
    where TNode : Node<TKey, TValue, TNode>
{
    protected TNode? Root;
    public IComparer<TKey> Comparer { get; protected set; } = comparer ?? Comparer<TKey>.Default; // use it to compare Keys

    public int Count { get; protected set; }
    
    public bool IsReadOnly => false;

    public ICollection<TKey> Keys
    {
        get
        {
            var keys = new List<TKey>(Count);
            foreach (var entry in InOrder())
                keys.Add(entry.Key);
            return keys;
        }
    }

    public ICollection<TValue> Values
    {
        get
        {
            var values = new List<TValue>(Count);
            foreach (var entry in InOrder())
                values.Add(entry.Value);
            return values;
        }
    }

    public virtual void Add(TKey key, TValue value)
    {
        TNode newNode = CreateNode(key, value);

        if (Root == null)
        {
            Root = newNode;
            Count++;
            OnNodeAdded(newNode);
            return;
        }

        TNode current = Root!;
        TNode? parent = null;
        int cmp = 0;

        while (current != null)
        {
            parent = current;
            cmp = Comparer.Compare(key, current.Key);

            if (cmp == 0)
            {
                current.Value = value;
                return;
            }

            current = cmp < 0 ? current.Left : current.Right;
        }

        if (cmp < 0)
        {
            parent!.Left = newNode;
        }
        else
        {
            parent!.Right = newNode;
        }

        newNode.Parent = parent;
        Count++;
        OnNodeAdded(newNode);
    }

    
    public virtual bool Remove(TKey key)
    {
        TNode? node = FindNode(key);
        if (node == null) { return false; }

        RemoveNode(node);
        this.Count--;
        return true;
    }
    
    
    protected virtual void RemoveNode(TNode node)
    {
        TNode? parent = node.Parent;

        if (node.Left == null)
        {
            Transplant(node, node.Right);
            OnNodeRemoved(parent, node.Right);
        }
        else if (node.Right == null)
        {
            Transplant(node, node.Left);
            OnNodeRemoved(parent, node.Left);
        }
        else
        {
            TNode minimal = node.Right;
            while (minimal.Left != null)
                minimal = minimal.Left;

            TNode? minimalParent = minimal.Parent;

            if (minimalParent != node)
            {
                Transplant(minimal, minimal.Right);
                minimal.Right = node.Right;
                node.Right!.Parent = minimal;
            }

            Transplant(node, minimal);
            minimal.Left = node.Left;
            node.Left!.Parent = minimal;

            OnNodeRemoved(parent, minimal);
        }
    }

    public virtual bool ContainsKey(TKey key) => FindNode(key) != null;
    
    public virtual bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
    {
        TNode? node = FindNode(key);
        if (node != null)
        {
            value = node.Value;
            return true;
        }
        value = default;
        return false;
    }

    public TValue this[TKey key]
    {
        get => TryGetValue(key, out TValue? val) ? val : throw new KeyNotFoundException();
        set => Add(key, value);
    }

    
    #region Hooks
    
    /// <summary>
    /// Вызывается после успешной вставки
    /// </summary>
    /// <param name="newNode">Узел, который встал на место</param>
    protected virtual void OnNodeAdded(TNode newNode) { }
    
    /// <summary>
    /// Вызывается после удаления. 
    /// </summary>
    /// <param name="parent">Узел, чей ребенок изменился</param>
    /// <param name="child">Узел, который встал на место удаленного</param>
    protected virtual void OnNodeRemoved(TNode? parent, TNode? child) { }
    
    #endregion
    
    
    #region Helpers
    protected abstract TNode CreateNode(TKey key, TValue value);
    
    
    protected TNode? FindNode(TKey key)
    {
        TNode? current = Root;
        while (current != null)
        {
            int cmp = Comparer.Compare(key, current.Key);
            if (cmp == 0) { return current; }
            current = cmp < 0 ? current.Left : current.Right;
        }
        return null;
    }

    protected void RotateLeft(TNode x)
    {
        if (x?.Right == null) {
            Console.WriteLine("Right child null");
            return;
        }

        TNode y = x.Right;
        x.Right = y.Left;
        if (y.Left != null) y.Left.Parent = x;

        y.Parent = x.Parent;
        if (x.Parent == null)
            Root = y;
        else if (x.IsLeftChild)
            x.Parent.Left = y;
        else
            x.Parent.Right = y;

        y.Left = x;
        x.Parent = y;
    }

    protected void RotateRight(TNode y)
    {
        if (y?.Left == null) {
            Console.WriteLine("Right child null");
            return;
        }

        TNode x = y.Left!;
        y.Left = x.Right;
        if (x.Right != null) x.Right.Parent = y;

        x.Parent = y.Parent;
        if (y.Parent == null)
            Root = x;
        else if (y.IsLeftChild)
            y.Parent.Left = x;
        else
            y.Parent.Right = x;

        x.Right = y;
        y.Parent = x;
    }
    
    protected void RotateBigLeft(TNode x)
    {
        RotateRight(x.Left!);
        RotateLeft(x);
    }

    protected void RotateBigRight(TNode y)
    {
        RotateLeft(y.Right!);
        RotateRight(y);
    }

    protected void RotateDoubleLeft(TNode x) => RotateBigLeft(x);

    protected void RotateDoubleRight(TNode y) => RotateBigRight(y);

    protected void Transplant(TNode u, TNode? v)
    {
        if (u.Parent == null)
        {
            Root = v;
        }
        else if (u.IsLeftChild)
        {
            u.Parent.Left = v;
        }
        else
        {
            u.Parent.Right = v;
        }
        v?.Parent = u.Parent;
    }
    #endregion

    public IEnumerable<TreeEntry<TKey, TValue>> InOrder() => new TreeIterator(Root, TraversalStrategy.InOrder);
    public IEnumerable<TreeEntry<TKey, TValue>> PreOrder() => new TreeIterator(Root, TraversalStrategy.PreOrder);
    public IEnumerable<TreeEntry<TKey, TValue>> PostOrder() => new TreeIterator(Root, TraversalStrategy.PostOrder);
    public IEnumerable<TreeEntry<TKey, TValue>> InOrderReverse() => new TreeIterator(Root, TraversalStrategy.InOrderReverse);
    public IEnumerable<TreeEntry<TKey, TValue>> PreOrderReverse() => new TreeIterator(Root, TraversalStrategy.PreOrderReverse);
    public IEnumerable<TreeEntry<TKey, TValue>> PostOrderReverse() => new TreeIterator(Root, TraversalStrategy.PostOrderReverse);

    /// <summary>
    /// Внутренний класс-итератор. 
    /// Реализует паттерн Iterator вручную, без yield return (ban).
    /// </summary>
    private struct TreeIterator : 
        IEnumerable<TreeEntry<TKey, TValue>>,
        IEnumerator<TreeEntry<TKey, TValue>>
    {
        private readonly TNode? _root;
        private readonly TraversalStrategy _strategy;
        private readonly bool _reverse;
        private TNode? _currentNode;
        private TNode? _prevNode;
        private TreeEntry<TKey, TValue> _entry;

        public TreeIterator(TNode? root, TraversalStrategy strategy)
        {
            _root = root;
            _strategy = strategy;
            _currentNode = _root;
            _prevNode = null;
            _entry = default;

            switch (_strategy)
            {
                case TraversalStrategy.InOrder:
                    _reverse = false;
                    break;
                case TraversalStrategy.InOrderReverse:
                    _reverse = true;
                    break;
                case TraversalStrategy.PreOrder:
                    _reverse = false;
                    break;
                case TraversalStrategy.PreOrderReverse:
                    _reverse = true;
                    break;
                case TraversalStrategy.PostOrder:
                    _reverse = false;
                    break;
                case TraversalStrategy.PostOrderReverse:
                    _reverse = true;
                    break;
                default:
                    _reverse = false;
                    break;
            }
        }

        public TreeEntry<TKey, TValue> Current => _entry;
        object IEnumerator.Current => Current;

        public bool MoveNext()
        {
            while (_currentNode != null)
            {
                TNode node = _currentNode;

                TNode? first = _reverse ? node.Right : node.Left;
                TNode? second = _reverse ? node.Left : node.Right;

                if (_prevNode == node.Parent)
                {
                    if (_strategy == TraversalStrategy.PreOrder)
                    {
                        _entry = newEntry(node);

                        _prevNode = node;
                        _currentNode = first ?? second ?? node.Parent;

                        return true;
                    }

                    if (first != null)
                    {
                        _prevNode = node;
                        _currentNode = first;
                        continue;
                    }

                    if (_strategy == TraversalStrategy.InOrder)
                    {
                        _entry = newEntry(node);

                        _prevNode = node;
                        _currentNode = second ?? node.Parent;
                        return true;
                    }

                    if (second == null)
                    {
                        _entry = newEntry(node);

                        _prevNode = node;
                        _currentNode = node.Parent;
                        return true;
                    }

                    _prevNode = node;
                    _currentNode = second;
                    continue;
                }

                if (_prevNode == first)
                {
                    if (_strategy == TraversalStrategy.InOrder)
                    {
                        _entry = newEntry(node);

                        _prevNode = node;
                        _currentNode = second ?? node.Parent;
                        return true;
                    }

                    if (second != null)
                    {
                        _prevNode = node;
                        _currentNode = second;
                        continue;
                    }

                    if (_strategy == TraversalStrategy.PostOrder)
                    {
                        _entry = newEntry(node);

                        _prevNode = node;
                        _currentNode = node.Parent;
                        return true;
                    }

                    _prevNode = node;
                    _currentNode = node.Parent;
                    continue;
                }

                if (_strategy == TraversalStrategy.PostOrder)
                {
                    _entry = newEntry(node);

                    _prevNode = node;
                    _currentNode = node.Parent;
                    return true;
                }

                _prevNode = node;
                _currentNode = node.Parent;
            }

            return false;
        }

        public void Reset()
        {
            _currentNode = _root;
            _prevNode = null;
            _entry = default;
        }


        public void Dispose()
        {
            // TODO release managed resources here
        }
        public IEnumerator<TreeEntry<TKey, TValue>> GetEnumerator() => this;
        IEnumerator IEnumerable.GetEnumerator() => this;
        private TreeEntry<TKey, TValue> newEntry(TNode node) => new TreeEntry<TKey, TValue>(node.Key, node.Value, node.Height);
    }


    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        return InOrder().Select(element => new KeyValuePair<TKey, TValue>(element.Key, element.Value)).GetEnumerator();
    }
    
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private enum TraversalStrategy { InOrder, PreOrder, PostOrder, InOrderReverse, PreOrderReverse, PostOrderReverse }
    public void Add(KeyValuePair<TKey, TValue> item) => Add(item.Key, item.Value);
    public void Clear() { Root = null; Count = 0; }
    public bool Contains(KeyValuePair<TKey, TValue> item) => ContainsKey(item.Key);
    public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
    {
        if (array == null){
            Console.WriteLine("arr null");
            return ;
        }
        if (arrayIndex < 0 || arrayIndex > array.Length) {
            Console.WriteLine("idx problem or idx in out of range");
            return ;
        }
        if (array.Length - arrayIndex < Count) {
            Console.WriteLine("arr low");
            return ;
        }

        foreach (var entry in InOrder())
        {
            array[arrayIndex++] = new KeyValuePair<TKey, TValue>(entry.Key, entry.Value);
        }
    }

    public bool Remove(KeyValuePair<TKey, TValue> item) => Remove(item.Key);
}