using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Server.HttpSys;
using ServiceRegistry.DomainModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceRegistry.Data
{
    /// <summary>
    /// This class simulates network storage
    /// </summary>
    public class FileStorageClient : IStorageClient
    {
        private readonly string _location;

        private readonly Random _randomNetworkLatencySimulator;

        public FileStorageClient(string location)
        {
            _location = location;
            _randomNetworkLatencySimulator = new Random();
        }

        public async Task<IReadOnlyList<Registration>> ReadDataAsync()
        {
            int attempts = 0;
            
            const int responseThresholdMs = 500;
            
            const int maxAttempts = 3;

            // Simulate network latency with retries to target less than 500ms response time
            do
            {
                var startTime = DateTime.UtcNow;

                await Task.Delay(_randomNetworkLatencySimulator.Next(2000));

                var json = await File.ReadAllTextAsync(_location);

                var data = System.Text.Json.JsonSerializer.Deserialize(json, typeof(List<Registration>)) as List<Registration>;

                if (data == null)
                {
                    throw new Exception("The file data failed to deserialize.");
                }

                var elapsedTimeMs = (DateTime.UtcNow - startTime).TotalMilliseconds;

                if (elapsedTimeMs > responseThresholdMs)
                {
                    attempts++;
                }
                else
                {
                    return data;
                }

            } while (attempts < maxAttempts);
            
            throw new HttpRequestException("Internal server error: 500");
        }

        public async Task WriteDataAsync(IReadOnlyList<Registration> data)
        {

            var json = System.Text.Json.JsonSerializer.Serialize(data);

            await File.WriteAllTextAsync(_location, json);
        }
    }
}