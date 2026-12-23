// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MSTest.Performance.Benchmarks;

/// <summary>
/// Measures passing assertions, the path taken by almost every Assert call in a test run.
/// </summary>
[MemoryDiagnoser]
public class AssertionSuccessPathBenchmarks
{
    private readonly int[] _collection = [1, 2, 3, 4, 5];
    private bool _condition;
    private int _number;
    private string _text = null!;
    private object _instance = null!;

    [GlobalSetup]
    public void Setup()
    {
        _condition = true;
        _number = 42;
        _text = "The quick brown fox jumps over the lazy dog";
        _instance = new object();
    }

    [Benchmark]
    public void IsTrue() => Assert.IsTrue(_condition);

    [Benchmark]
    public void IsNotNull() => Assert.IsNotNull(_instance);

    [Benchmark]
    public void AreEqual_Int32() => Assert.AreEqual(42, _number);

    [Benchmark]
    public void AreEqual_String() => Assert.AreEqual("The quick brown fox jumps over the lazy dog", _text);

    [Benchmark]
    public void Contains_String() => Assert.Contains("lazy", _text);

    [Benchmark]
    public void HasCount_Array() => Assert.HasCount(5, _collection);
}
