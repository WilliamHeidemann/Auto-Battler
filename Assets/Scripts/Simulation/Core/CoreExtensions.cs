using System.Collections.Generic;
using UnityEngine;

namespace Simulation.Core;

public static class CoreExtensions
{
    public static T RandomElement<T>(this T[] array) => array[UnityEngine.Random.Range(0, array.Length)];
    public static T RandomElement<T>(this List<T> list) => list[UnityEngine.Random.Range(0, list.Count)];
    public static Vector2 Min(this Vector2 first, Vector2 other) => first.sqrMagnitude <= other.sqrMagnitude ? first : other;
    public static Vector2 Max(this Vector2 first, Vector2 other) => first.sqrMagnitude > other.sqrMagnitude ? first : other;
}