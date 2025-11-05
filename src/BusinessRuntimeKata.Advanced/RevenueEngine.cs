using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BusinessRuntimeKata.Advanced
{
    /// <summary>
    /// Advanced "business"
    /// - unit confusion (percent vs fraction)
    /// - priority of error handling (argument null vs timeout)
    /// - stateful cache with stale/refresh race
    /// - aggregation off-by-one logic
    /// </summary>
    public class RevenueEngine
    {
       
        
        public decimal ApplyDiscount(decimal price, decimal discountRate)
        {
            
            if (discountRate > 1m)
                discountRate = discountRate / 100m; // inconsistent branch; causes off-by-100 errors for some inputs
            return Math.Round(price * (1 - discountRate), 2);
        }

     
        
        public async Task<CustomerProfile> LoadCustomerProfileAsync(string? id, IProfileClient client, TimeSpan timeout)
        {
            
            var task = client.FetchProfileAsync(id, CancellationToken.None);
            var delay = Task.Delay(timeout);
            var completed = await Task.WhenAny(task, delay);
            if (completed == delay) throw new TimeoutException("Profile load timed out");
            var profile = await task;
            if (id is null) throw new ArgumentNullException(nameof(id)); // too late: test expects early throw
            return profile;
        }

       
        private readonly ConcurrentDictionary<string, string> _cache = new();
        public string GetOrRefreshReport(string key, Func<string> refreshFunc)
        {
           
            if (_cache.TryGetValue(key, out var val))
                return val;
            var newVal = refreshFunc();
            _cache[key] = newVal; 
            return newVal;
        }

        
        public double AggregateOrderValues(List<int> values)
        {
           
            if (values == null || values.Count == 0) return double.NaN;
            double sum = 0;
            for (int i = 0; i < values.Count - 1; i++)
                sum += values[i];
            return sum / (values.Count); 
        }
    }

    public record CustomerProfile(string Id, string Name);

    public interface IProfileClient
    {
        Task<CustomerProfile> FetchProfileAsync(string? id, CancellationToken ct);
    }

    public class FakeProfileClient : IProfileClient
    {
        private readonly Dictionary<string,int> _delays;
        private readonly Dictionary<string,CustomerProfile> _payloads;
        public FakeProfileClient(Dictionary<string,int>? delays = null, Dictionary<string,CustomerProfile>? payloads = null)
        {
            _delays = delays ?? new();
            _payloads = payloads ?? new();
        }

        public async Task<CustomerProfile> FetchProfileAsync(string? id, CancellationToken ct)
        {
            int d = _delays.TryGetValue(id ?? "null", out var ms) ? ms : 100;
            await Task.Delay(d, ct);
            if (!_payloads.TryGetValue(id ?? "null", out var p))
                return new CustomerProfile(id ?? "null", "Anonymous");
            return p;
        }
    }
}