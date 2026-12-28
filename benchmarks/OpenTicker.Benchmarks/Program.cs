using BenchmarkDotNet.Running;
using OpenTicker.Benchmarks;

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
