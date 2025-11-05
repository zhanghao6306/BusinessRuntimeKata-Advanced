# BusinessRuntimeKata-Advanced

This advanced package increases difficulty by introducing:
- semantic/unit ambiguity (percent vs fraction)
- error-priority misordering (validation vs network timeout)
- race conditions in cache refresh (concurrency determinism)
- aggregation off-by-one logic bugs

How to use:
1. dotnet test
2. Observe failing tests. Each failing test targets a subtle bug that requires reading both tests and code to determine the correct semantics.
3. Fix code in src/BusinessRuntimeKata.Advanced and re-run tests.

Hints:
- For discount normalization, accept both 0.1 and 10 -> normalize to 0.1 fraction.
- For LoadCustomerProfileAsync, validate arguments *before* initiating remote calls.
- For cache refresh, use a thread-safe GetOrAdd pattern to ensure refreshFunc invoked at most once.
- For aggregation, include all items and divide by count.

Good luck. This is intentionally harder — it's meant to test semantic reasoning, priority, state, and concurrency handling.