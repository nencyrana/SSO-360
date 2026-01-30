using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.CacheManagement.DeleteCache
{
    public class DeleteCacheHandler(ICacheManagementService cacheManagementService, ILogger<DeleteCacheHandler> logger) : 
        IRequestHandler<DeleteCacheCommand, Result>
    {
        public async Task<Result> Handle(DeleteCacheCommand query, CancellationToken cancellationToken)
        {
            var result = await cacheManagementService.DeleteCacheAsync(query, cancellationToken);
            return Result.Success(result);
        }
    }
}
