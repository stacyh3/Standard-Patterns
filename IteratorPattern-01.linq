<Query Kind="Program">
</Query>

// ============================================================================
// ITERATOR PATTERN (Behavioral)
// ============================================================================
// Intent:  Provide a way to access the elements of an aggregate object
//          sequentially without exposing its underlying representation.
//
// When to use:
//   - You need to traverse a collection without exposing its internal structure.
//   - You want multiple traversal strategies (forward, reverse, filtered).
//   - You want a uniform interface for traversing different data structures.
//
// Key participants:
//   Iterator          – defines the interface for traversal (MoveNext, Current)
//   ConcreteIterator  – implements traversal for a specific aggregate
//   Aggregate         – defines the interface for creating an Iterator
//   ConcreteAggregate – implements CreateIterator() / GetEnumerator()
//
// C# note: This pattern is DEEPLY integrated into C#:
//   - IEnumerable<T> / IEnumerator<T> are the standard iterator interfaces
//   - foreach compiles to iterator usage
//   - yield return makes writing iterators trivial
//   - LINQ is built entirely on iterators
//
// This demo shows BOTH the classic pattern AND modern C# yield-based iterators.
// ============================================================================

void Main()
{
	"Iterator Pattern – Collection Traversal Demo".Dump();
	"".Dump();

	// ── 1) Classic Iterator (manual implementation) ──
	"── 1) Classic Iterator: Binary Tree In-Order Traversal ──".Dump();
	var tree = new BinaryTree<int>();
	tree.Insert(50);
	tree.Insert(30);
	tree.Insert(70);
	tree.Insert(20);
	tree.Insert(40);
	tree.Insert(60);
	tree.Insert(80);

	"In-order (sorted):".Dump();
	var inOrder = tree.CreateInOrderIterator();
	var results = new List<int>();
	while (inOrder.MoveNext())
		results.Add(inOrder.Current);
	results.Dump();

	"".Dump();

	// ── 2) Modern C# with yield return ──
	"── 2) Yield-based iterators (modern C#) ──".Dump();

	"Pre-order traversal (via yield return):".Dump();
	tree.PreOrder().Dump();

	"Post-order traversal (via yield return):".Dump();
	tree.PostOrder().Dump();

	"".Dump();

	// ── 3) foreach works because of IEnumerable ──
	"── 3) foreach integration ──".Dump();
	"Using foreach on our tree (defaults to in-order):".Dump();
	var items = new List<string>();
	foreach (var value in tree)
		items.Add(value.ToString());
	string.Join(" → ", items).Dump();

	"".Dump();

	// ── 4) LINQ works because of IEnumerable ──
	"── 4) LINQ integration (built on iterators) ──".Dump();
	tree.Where(v => v > 40).Select(v => new { Value = v, Label = "greater than 40" }).Dump();
}

// ──────────────────────────────────────────────
// Classic Iterator interface
// ──────────────────────────────────────────────
public interface ITreeIterator<T>
{
	T Current { get; }
	bool MoveNext();
	void Reset();
}

// ──────────────────────────────────────────────
// Tree Node
// ──────────────────────────────────────────────
public class TreeNode<T> where T : IComparable<T>
{
	public T Value { get; set; }
	public TreeNode<T>? Left { get; set; }
	public TreeNode<T>? Right { get; set; }

	public TreeNode(T value) => Value = value;
}

// ──────────────────────────────────────────────
// Aggregate – the collection (binary search tree)
// Implements IEnumerable<T> for foreach/LINQ support
// ──────────────────────────────────────────────
public class BinaryTree<T> : IEnumerable<T> where T : IComparable<T>
{
	private TreeNode<T>? _root;

	public void Insert(T value)
	{
		_root = Insert(_root, value);
	}

	private TreeNode<T> Insert(TreeNode<T>? node, T value)
	{
		if (node == null) return new TreeNode<T>(value);
		if (value.CompareTo(node.Value) < 0)
			node.Left = Insert(node.Left, value);
		else
			node.Right = Insert(node.Right, value);
		return node;
	}

	// Classic iterator factory method
	public ITreeIterator<T> CreateInOrderIterator()
		=> new InOrderIterator<T>(_root);

	// Modern yield-based iterators
	public IEnumerable<T> PreOrder() => PreOrderTraversal(_root);
	public IEnumerable<T> PostOrder() => PostOrderTraversal(_root);

	private IEnumerable<T> InOrderTraversal(TreeNode<T>? node)
	{
		if (node == null) yield break;
		foreach (var v in InOrderTraversal(node.Left)) yield return v;
		yield return node.Value;
		foreach (var v in InOrderTraversal(node.Right)) yield return v;
	}

	private IEnumerable<T> PreOrderTraversal(TreeNode<T>? node)
	{
		if (node == null) yield break;
		yield return node.Value;
		foreach (var v in PreOrderTraversal(node.Left)) yield return v;
		foreach (var v in PreOrderTraversal(node.Right)) yield return v;
	}

	private IEnumerable<T> PostOrderTraversal(TreeNode<T>? node)
	{
		if (node == null) yield break;
		foreach (var v in PostOrderTraversal(node.Left)) yield return v;
		foreach (var v in PostOrderTraversal(node.Right)) yield return v;
		yield return node.Value;
	}

	// IEnumerable<T> – defaults to in-order for foreach/LINQ
	public IEnumerator<T> GetEnumerator() => InOrderTraversal(_root).GetEnumerator();
	System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}

// ──────────────────────────────────────────────
// Classic Concrete Iterator – in-order traversal using a stack
// ──────────────────────────────────────────────
public class InOrderIterator<T> : ITreeIterator<T> where T : IComparable<T>
{
	private readonly TreeNode<T>? _root;
	private readonly Stack<TreeNode<T>> _stack = new();
	private TreeNode<T>? _current;

	public InOrderIterator(TreeNode<T>? root)
	{
		_root = root;
		PushLeft(root);
	}

	public T Current => _current != null ? _current.Value : throw new InvalidOperationException();

	public bool MoveNext()
	{
		if (_stack.Count == 0) return false;
		_current = _stack.Pop();
		PushLeft(_current.Right);
		return true;
	}

	public void Reset()
	{
		_stack.Clear();
		_current = null;
		PushLeft(_root);
	}

	private void PushLeft(TreeNode<T>? node)
	{
		while (node != null)
		{
			_stack.Push(node);
			node = node.Left;
		}
	}
}
