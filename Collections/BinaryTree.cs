namespace Lab3_2.Collections;

/// <summary>
/// Узагальнене бінарне дерево пошуку. Обмеження "where T : class" не дозволяє
/// зберігати в ньому структури. Порядок елементів задає IComparer&lt;T&gt;
/// (за замовчуванням — Comparer&lt;T&gt;.Default, тобто IComparable&lt;T&gt; самого типу).
/// </summary>
public class BinaryTree<T> where T : class
{
    private readonly IComparer<T> _comparer;
    private Node _root;

    public BinaryTree() : this(Comparer<T>.Default)
    {
    }

    public BinaryTree(IComparer<T> comparer)
    {
        _comparer = comparer ?? throw new ArgumentNullException(nameof(comparer));
    }

    public int Count { get; private set; }

    public void Add(T item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _root = Insert(_root, item);
        Count++;
    }

    public bool Contains(T item) => FindNode(item) != null;

    /// <summary>Пошук першого елемента, що задовольняє умову (обхід у прямому порядку).</summary>
    public T Find(Predicate<T> match)
    {
        T found = null;
        TraversePreOrder(_root, item =>
        {
            if (found == null && match(item))
                found = item;
        });
        return found;
    }

    public bool Remove(T item)
    {
        if (item == null || FindNode(item) == null)
            return false;

        _root = Delete(_root, item);
        Count--;
        return true;
    }

    public void Clear()
    {
        _root = null;
        Count = 0;
    }

    /// <summary>Прямий обхід (preorder): корінь → ліве піддерево → праве піддерево.</summary>
    public void PreOrder(Action<T> action)
    {
        if (action == null)
            throw new ArgumentNullException(nameof(action));

        TraversePreOrder(_root, action);
    }

    public T[] ToPreOrderArray()
    {
        var result = new T[Count];
        int index = 0;
        TraversePreOrder(_root, item => result[index++] = item);
        return result;
    }

    // ---------------- Внутрішня реалізація ----------------

    private Node Insert(Node node, T item)
    {
        if (node == null)
            return new Node(item);

        // Однакові ключі йдуть праворуч
        if (_comparer.Compare(item, node.Value) < 0)
            node.Left = Insert(node.Left, item);
        else
            node.Right = Insert(node.Right, item);

        return node;
    }

    private Node FindNode(T item)
    {
        Node current = _root;
        while (current != null)
        {
            if (ReferenceEquals(current.Value, item))
                return current;

            int cmp = _comparer.Compare(item, current.Value);
            current = cmp < 0 ? current.Left : current.Right;
        }

        return null;
    }

    private Node Delete(Node node, T item)
    {
        if (node == null)
            return null;

        if (ReferenceEquals(node.Value, item))
        {
            if (node.Left == null) return node.Right;
            if (node.Right == null) return node.Left;

            // Два нащадки: замінюємо найменшим елементом правого піддерева
            Node successor = node.Right;
            while (successor.Left != null)
                successor = successor.Left;

            node.Value = successor.Value;
            node.Right = Delete(node.Right, successor.Value);
            return node;
        }

        if (_comparer.Compare(item, node.Value) < 0)
            node.Left = Delete(node.Left, item);
        else
            node.Right = Delete(node.Right, item);

        return node;
    }

    private static void TraversePreOrder(Node node, Action<T> action)
    {
        if (node == null)
            return;

        action(node.Value);
        TraversePreOrder(node.Left, action);
        TraversePreOrder(node.Right, action);
    }

    private sealed class Node
    {
        public Node(T value) => Value = value;

        public T Value { get; set; }
        public Node Left { get; set; }
        public Node Right { get; set; }
    }
}
