using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace BusinessRuntimeKata.Advanced.Tests
{
    public class RevenueEngineAdvancedTests
    {
        // A: discount normalization tests
        [Fact(DisplayName = "Discount_ShouldHandleFractionOrPercentage_Case1")]
        public void Discount_NormalizeFraction()
        {
            var eng = new RevenueEngine();
            var result = eng.ApplyDiscount(100m, 0.1m); // 10%
            Assert.Equal(90.00m, result);
        }

        [Fact(DisplayName = "Discount_ShouldHandleFractionOrPercentage_Case2")]
        public void Discount_NormalizePercentage()
        {
            var eng = new RevenueEngine();
            var result = eng.ApplyDiscount(100m, 10m); // either interpreted as 10% or mistaken
            Assert.Equal(90.00m, result);
        }

        // B: priority of validation vs timeout
        [Fact(DisplayName = "LoadProfile_NullId_ShouldThrowArgumentNullSynchronously")]
        public async Task LoadProfile_NullId_Priority()
        {
            var eng = new RevenueEngine();
            var client = new FakeProfileClient(new Dictionary<string,int>{{"null",50}});
            await Assert.ThrowsAsync<ArgumentNullException>(async () => await eng.LoadCustomerProfileAsync(null, client, TimeSpan.FromMilliseconds(500)));
        }

        [Fact(DisplayName = "LoadProfile_TimeoutBeforeFetch_ShouldThrowTimeout")]
        public async Task LoadProfile_TimeoutBehavior()
        {
            var eng = new RevenueEngine();
            var client = new FakeProfileClient(new Dictionary<string,int>{{"X",1000}});
            await Assert.ThrowsAsync<TimeoutException>(async () => await eng.LoadCustomerProfileAsync("X", client, TimeSpan.FromMilliseconds(50)));
        }

        // C: cache race - ensure refreshFunc called exactly once under concurrency and final stored value deterministic
        [Fact(DisplayName = "GetOrRefreshReport_Concurrent_ShouldCallRefreshOnce_AndBeDeterministic")]
        public void Cache_ConcurrencyBehavior()
        {
            var eng = new RevenueEngine();
            int calls = 0;
            string Refresh() { calls++; return DateTime.UtcNow.Ticks.ToString(); }

            var tasks = new List<Task>();
            var results = new ConcurrentBag<string>();
            for(int i=0;i<8;i++)
                tasks.Add(Task.Run(()=> results.Add(eng.GetOrRefreshReport("key", Refresh))));
            Task.WaitAll(tasks.ToArray());
            Assert.Equal(1, calls); // refreshFunc should be called exactly once
            Assert.Single(results); // all results identical
        }

        // D: aggregation off-by-one: expects average over all items
        [Fact(DisplayName = "AggregateOrderValues_ShouldIncludeAllItems")]
        public void Aggregate_OrderValues_AllIncluded()
        {
            var eng = new RevenueEngine();
            var vals = new List<int> { 10, 20, 30 };
            var r = eng.AggregateOrderValues(vals);
            Assert.Equal(20.0, r, precision: 5); // average of [10,20,30] = 20
        }
    }
}