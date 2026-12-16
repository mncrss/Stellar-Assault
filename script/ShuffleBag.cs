using System.Collections.Generic;
using UnityEngine;

public class ShuffleBag<T>
{
    private List<T> items = new List<T>();
    private List<T> bag = new List<T>();

    public ShuffleBag(IEnumerable<T> source)
    {
        items.AddRange(source);
    }

    public T Next()
    {
        if (items.Count == 0) return default(T);

        if (bag.Count == 0)
        {
            bag.AddRange(items);
        }

        int i = Random.Range(0, bag.Count);
        T value = bag[i];
        bag.RemoveAt(i);
        return value;
    }
}