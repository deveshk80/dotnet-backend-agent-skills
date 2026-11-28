# Testing DI lifetimes

Read this when adding a regression test for a lifetime defect, reviewing why a
test did not catch a defect, or validating a fix.

## 1. Build the real registration path

Test the same extension method or composition root the application uses:

```csharp
var services = new ServiceCollection();
services.AddLogging();
services.AddReporting(); // the production registration

using var provider = services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateScopes = true,
    ValidateOnBuild = true,
});
```

Do not rebuild a hand-written subset. A test that registers `ReportCache` but not
`ReportingDbContext`, or registers both as scoped, cannot catch the defect.

## 2. What the options do

| Option | Effect |
|---|---|
| `ValidateScopes = true` | Rejects scoped services resolved from the root and scoped dependencies of singletons |
| `ValidateOnBuild = true` | Validates all registrations when the provider is built, even if the test never resolves them |

Both are useful together. `ValidateOnBuild` turns a latent defect into an
immediate test failure. `ValidateScopes` also protects resolution paths.

## 3. Fail-before / pass-after

A regression test must fail against the defective code:

1. Run the test on the fixture before the fix; record the failure.
2. Apply the fix.
3. Run the same test; record the pass.
4. Run the broader suite to catch regressions.

If the test passes before the fix, it does not cover the defect. If it fails
after the fix, the fix is incomplete or the test encodes the wrong expectation.

## 4. Behavior guard

Pair the lifetime test with a behavior test:

```csharp
[Fact]
public void Summary_is_still_correct_inside_a_scope()
{
    using var provider = BuildProvider(validateOnBuild: false);
    using var scope = provider.CreateScope();

    var cache = scope.ServiceProvider.GetRequiredService<ReportCache>();
    var summary = cache.GetSummary();

    Assert.Equal(3, summary.OrderCount);
    Assert.Equal(2, summary.PendingCount);
    Assert.Equal(245.75m, summary.TotalAmount);
}
```

Without this, “fixing” the lifetime by deleting the feature could pass the
validation test.

## 5. Hosted-service tests

Validation catches constructor capture:

```csharp
[Fact]
public void Worker_registration_passes_scope_validation()
{
    using var provider = BuildProvider(validateOnBuild: true);
    Assert.NotNull(provider);
}
```

Resolution checks that the worker is still registered and constructible from the
root:

```csharp
[Fact]
public void Worker_is_resolvable_from_root()
{
    using var provider = BuildProvider(validateOnBuild: false);
    var workers = provider.GetServices<IHostedService>().OfType<OutboxWorker>();
    Assert.Single(workers);
}
```

Do not start the real loop in a unit test unless the loop is designed to stop
quickly. Extract the per-iteration work and test that method with a fake scoped
dependency.

## 6. Test isolation

- Create a fresh `ServiceCollection` and provider per test.
- Do not share a mutable root provider between tests; scoped state leaks.
- Dispose the provider and every scope.
- Do not depend on environment variables or `ASPNETCORE_ENVIRONMENT` for
  validation. Set the options explicitly.
- Avoid sleeping for real time; use cancellation tokens and short delays.
- If a test requires a database, keep the lifetime assertion in a separate
  registration test so it runs without infrastructure.

## 7. Integration tests

`WebApplicationFactory<TEntryPoint>` (ASP.NET Core) and `HostFactoryResolver`
build the real host. They are useful for end-to-end checks, but:

- the host may apply environment-specific validation;
- overriding services can hide the original registration;
- a slow integration test is not a substitute for a focused registration test.

Use integration tests to confirm behavior, and a registration test to prove the
lifetime invariant.

## 8. Common false positives

| Observation | Is it a defect? |
|---|---|
| Scoped service depends on singleton | No; the dependency lives longer |
| Transient service depends on scoped service, resolved within a scope | No, but confirm it does not outlive the scope |
| Singleton depends on transient non-disposable stateless service | Allowed, but the transient becomes process-lifetime; verify intent |
| Singleton depends on `IServiceScopeFactory` | No; that is the supported pattern |
| Singleton depends on `IOptionsMonitor<T>` | No; monitor is singleton |
| Singleton depends on `IOptionsSnapshot<T>` | Yes; snapshot is scoped |
| Scoped service resolved from root in a test | Yes; use a scope |
| `ValidateScopes` disabled in Production | Not automatically a defect, but the test must enable it explicitly |

## 9. Checklist

- [ ] The test uses the production registration path.
- [ ] `ValidateScopes` is enabled.
- [ ] `ValidateOnBuild` is enabled where practical.
- [ ] The test fails before the fix (recorded).
- [ ] The test passes after the fix (recorded).
- [ ] A behavior test guards against feature deletion.
- [ ] Hosted-service tests do not start a long-running loop.
- [ ] The provider and all scopes are disposed.
