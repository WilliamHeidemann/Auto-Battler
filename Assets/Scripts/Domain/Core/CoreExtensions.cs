using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Domain.Core;

public static class CoreExtensions
{
    public static T RandomElement<T>(this T[] array) => array[UnityEngine.Random.Range(0, array.Length)];
    public static T RandomElement<T>(this List<T> list) => list[UnityEngine.Random.Range(0, list.Count)];
    public static Vector2 Min(this Vector2 first, Vector2 other) => first.sqrMagnitude <= other.sqrMagnitude ? first : other;
    public static Vector2 Max(this Vector2 first, Vector2 other) => first.sqrMagnitude > other.sqrMagnitude ? first : other;

    public static bool AllEqual<T>(this IEnumerable<T> items)
    {
        using IEnumerator<T> enumerator = items.GetEnumerator();
        
        if (!enumerator.MoveNext())
            return true; // Empty collection

        T first = enumerator.Current;
        EqualityComparer<T> comparer = EqualityComparer<T>.Default;

        while (enumerator.MoveNext())
        {
            if (!comparer.Equals(enumerator.Current, first))
                return false;
        }

        return true;
    }
    
    public static bool AllEqual<T,T1>(this IEnumerable<T> items, Func<T, T1> selector) => items.Select(selector).AllEqual();
}