using System.Collections.Generic;

namespace BattleSimulation;

public static class CoreExtensions
{
    public static T RandomElement<T>(this T[] array) => array[UnityEngine.Random.Range(0, array.Length)];
    public static T RandomElement<T>(this List<T> list) => list[UnityEngine.Random.Range(0, list.Count)];
}