using System.Diagnostics.CodeAnalysis;
using TreeDataStructures.Core;

namespace TreeDataStructures.Implementations.Treap;

public class Treap<TKey, TValue> : BinarySearchTreeBase<TKey, TValue, TreapNode<TKey, TValue>>
    where TKey : IComparable<TKey>
{
    /// <summary>
    /// Разрезает дерево с корнем <paramref name="root"/> на два поддерева:
    /// Left: все ключи <= <paramref name="key"/>
    /// Right: все ключи > <paramref name="key"/>
    /// </summary>
    protected virtual (TreapNode<TKey, TValue>? Left, TreapNode<TKey, TValue>? Right) Split(TreapNode<TKey, TValue>? root, TKey key)
    {
        if (root == null)
            return (null, null);

        int cmp = Comparer.Compare(key, root.Key);

        if (cmp < 0)
        {
            var (left, right) = Split(root.Left, key);
            root.Left = right;
            if (right != null) right.Parent = root;
            return (left, root);
        }
        else
        {
            var (left, right) = Split(root.Right, key);
            root.Right = left;
            if (left != null) left.Parent = root;
            return (root, right);
        }
    }

    private (TreapNode<TKey, TValue>? Left, TreapNode<TKey, TValue>? Right) SplitLess(TreapNode<TKey, TValue>? root, TKey key)
    {
        if (root == null)
            return (null, null);

        int cmp = Comparer.Compare(key, root.Key);

        if (cmp <= 0)
        {
            var (left, right) = SplitLess(root.Left, key);
            root.Left = right;
            if (right != null) right.Parent = root;
            return (left, root);
        }
        else
        {
            var (left, right) = SplitLess(root.Right, key);
            root.Right = left;
            if (left != null) left.Parent = root;
            return (root, right);
        }
    }

    /// <summary>
    /// Сливает два дерева в одно.
    /// Важное условие: все ключи в <paramref name="left"/> должны быть меньше ключей в <paramref name="right"/>.
    /// Слияние происходит на основе Priority (куча).
    /// </summary>
    protected virtual TreapNode<TKey, TValue>? Merge(TreapNode<TKey, TValue>? left, TreapNode<TKey, TValue>? right)
    {
        if (left == null) return right;
        if (right == null) return left;

        if (left.Priority > right.Priority)
        {
            left.Right = Merge(left.Right, right);
            if (left.Right != null) left.Right.Parent = left;
            return left;
        }
        else
        {
            right.Left = Merge(left, right.Left);
            if (right.Left != null) right.Left.Parent = right;
            return right;
        }
    }

    public override void Add(TKey key, TValue value)
    {
        var (left, right) = Split(Root, key);
        var (left2, mid) = SplitLess(left, key);

        if (mid != null)
        {
            mid.Value = value;
            Root = Merge(Merge(left2, mid), right);
        }
        else
        {
            var newNode = CreateNode(key, value);
            Root = Merge(Merge(left2, newNode), right);
            Count++;
            OnNodeAdded(newNode);
        }
    }

    public override bool Remove(TKey key)
    {
        var (left, right) = Split(Root, key);
        var (left2, mid) = SplitLess(left, key);

        if (mid == null)
        {
            Root = Merge(left2, right);
            return false;
        }
        else
        {
            Root = Merge(left2, right);
            Count--;
            return true;
        }
    }

    protected override TreapNode<TKey, TValue> CreateNode(TKey key, TValue value)
        => new TreapNode<TKey, TValue>(key, value);

    protected override void OnNodeAdded(TreapNode<TKey, TValue> newNode)
    {
        
    }
    
    protected override void OnNodeRemoved(TreapNode<TKey, TValue>? parent, TreapNode<TKey, TValue>? child)
    {
        
    }
    
}