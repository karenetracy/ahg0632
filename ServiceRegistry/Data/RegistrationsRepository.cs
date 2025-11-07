using ServiceRegistry.DomainModels;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Runtime.InteropServices;
using Polly;
using Polly.Timeout;
using System.Net.Http;

namespace ServiceRegistry.Data
{
    public class RegistrationsRepository : IRegistrationsRepository
    {
        private readonly IStorageClient _dataStorage;
        private readonly IAsyncPolicy _retryPolicy;

        static RegistrationsRepository()
        {
        }

        public RegistrationsRepository(IStorageClient dataStorage, IAsyncPolicy retryPolicy)
        {
            _dataStorage = dataStorage;
            _retryPolicy = retryPolicy;
        }

        public async Task<Registration?> GetAsync(string serviceName)
        {
            var data = await ExecuteWithRetryAsync(async () =>
            {
                return await _dataStorage.ReadDataAsync();
            });

            var item = data
                .FirstOrDefault(r => string.Equals(r.ServiceName, serviceName, StringComparison.OrdinalIgnoreCase));

            return item;
        }

        public async Task<Registration?> GetByVersionAsync(string serviceName, string version)
        {
            var data = await ExecuteWithRetryAsync(async () =>
            {
                return await _dataStorage.ReadDataAsync();
            });

            var item = data
                .Where(r => string.Equals(r.ServiceName, serviceName, StringComparison.OrdinalIgnoreCase))
                .FirstOrDefault(r => string.Equals(r.Version, version, StringComparison.OrdinalIgnoreCase));

            return item;
        }

        public async Task<Registration> CreateAsync(Registration registration)
        {
            await SaveNewItemAsync(registration);

            return registration;
        }

        private async Task SaveNewItemAsync(Registration newItem)
        {
            var readOnlyData = await ExecuteWithRetryAsync(async () =>
            {
                return await _dataStorage.ReadDataAsync();
            });

            var data = readOnlyData.ToList();

            data.Add(newItem);

            await _dataStorage.WriteDataAsync(data);
        }

        private async Task<T> ExecuteWithRetryAsync<T>(Func<Task<T>> action)
        {
            try
            {
                return await _retryPolicy.ExecuteAsync(action);
            }
            catch (TimeoutRejectedException)
            {
                throw new HttpRequestException(
                    "Internal Service Error: 500",
                    null,
                    System.Net.HttpStatusCode.InternalServerError);
            }
            catch (Exception ex)
            {
                throw new HttpRequestException(
                    "Service Unavailable: 503",
                    ex,
                    System.Net.HttpStatusCode.ServiceUnavailable);
            }
        }
    }
}