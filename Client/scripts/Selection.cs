using System;

class Selectable<T> where T : struct, IEquatable<T>
{
	public T? Field;
	public event Action<T> OnSelect, OnDeselect;
	public bool Empty => !Field.HasValue;

	public Diff Cmp(T value)
	{
		if (Empty)
			return Diff.Add;
		else if (value.Equals(Field.Value))
			return Diff.None;
		else //if (value != Field)
			return Diff.Mod;
	}

	public void Deselect()
	{
		if (!Field.HasValue) return;
		OnDeselect(Field.Value);
		Field = null;
	}

	public void Select(T value)
	{
		OnSelect(value);
		Field = value;
	}

	public void Set(T value)
	{
		Deselect();
		Select(value);
	}
}

enum Diff
{
	Add, // null -> obj
	None, // obj1 -> obj1
	Mod, // obj1 -> obj2
}
