using Xunit;

// The model keeps the settings of a run in one place on purpose, so the tests that start a run must
// not execute at the same time as each other; otherwise a seed set by one test is read by another.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
