global using GiteaTests.Support;

// Fixtures (test classes) run in parallel; tests within a fixture run sequentially.
// Worker count: NUnit.NumberOfTestWorkers in .runsettings.
[assembly: Parallelizable(ParallelScope.Fixtures)]

// One fixture instance per test, so per-test state (Page, AdminApi, Data) can never leak between tests.
[assembly: FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
