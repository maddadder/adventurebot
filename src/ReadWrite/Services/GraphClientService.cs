// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT license.

using AdventureBot.Models;
using Azure.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Graph;

namespace AdventureBot.Services
{
    public class GraphClientService : IGraphClientService
    {
        private GraphServiceClient? _appGraphClient;
        private readonly GraphApiAppConfig _config;
        private readonly ILogger<GraphClientService> _logger;

        public GraphClientService(
            IOptions<GraphApiAppConfig> graphApiAppConfig,
            ILogger<GraphClientService> log)
        {
            _config = graphApiAppConfig.Value;
            _logger = log;
        }
        public GraphServiceClient? GetAppGraphClient()
        {
            if (_appGraphClient == null)
            {
                var tenantId = _config.TenantId;
                var clientId = _config.ClientId;
                var [REDACTED-kv_secret];

                if (string.IsNullOrEmpty(tenantId) ||
                    string.IsNullOrEmpty(clientId) ||
                    string.IsNullOrEmpty([REDACTED-kv_secret]))
                {
                    _logger.LogError("Required settings missing: 'tenantId', 'webhookClientId', and 'webhook[REDACTED-kv_secret]'.");
                    return null;
                }

                var [REDACTED-kv_secret]Credential = new [REDACTED-kv_secret]Credential(
                    tenantId, clientId, [REDACTED-kv_secret]);

                _appGraphClient = new GraphServiceClient([REDACTED-kv_secret]Credential);
            }

            return _appGraphClient;
        }
    }
}
