using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using origami.Domain.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace origami.Application.Services
{

    public class AssetService : IAssetService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;
        private readonly string _wwwroot;
        private HybridCache _cache;

        public AssetService(IHttpClientFactory httpClientFactory, IConfiguration config, string wwwroot, HybridCache cache)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
            _wwwroot = wwwroot;
            _cache = cache;
        }

        // may need a rewrite?
        public async Task<string?> GetAssetFromId(long id, CancellationToken token)
        {
            string? localString = await GetAssetLocally(id);
            if (localString is not null) return localString;
            var cacheKey = $"{id}";
            var cacheHit = await _cache.GetOrCreateAsync(
               cacheKey,
               async cancel => await Task.FromResult<string>(null!),
               cancellationToken: token
            );
            if (cacheHit is not null ) return cacheHit;
            var handler = new HttpClientHandler
            {
                AllowAutoRedirect = false
            };
            using var client = new HttpClient(handler);
            string? roblosecurity = _config["Roblox:Roblosecurity"];
            if (roblosecurity is null) return null;
            var request = new HttpRequestMessage(HttpMethod.Get, $"https://assetdelivery.roblox.com/v1/asset?id={id}");
            request.Headers.Add("Cookie", $".ROBLOSECURITY={roblosecurity}");
            var response = await client.SendAsync(request);
            if ((int)response.StatusCode >= 300 && (int)response.StatusCode < 400) // wtf was i drunk while writing this? why not check for only the redirect code
            {
                var location = response.Headers.Location?.ToString();
                if (location is not null)
                {
                    await _cache.SetAsync(
                       cacheKey,
                       location,
                       cancellationToken: token
                    );
                }
                return response.Headers.Location?.ToString();
            }
            return null;
        }

        internal async Task<string?> GetAssetLocally(long id) // replace this with a dal PLEASE :))))
        {
            var path = Path.Combine(
                _wwwroot,
                "assets",
                $"{id}"
            );
            if (!File.Exists(path)) return null;
            return $"https://origami.fyi/assets/{id}";
        }
    }
}
