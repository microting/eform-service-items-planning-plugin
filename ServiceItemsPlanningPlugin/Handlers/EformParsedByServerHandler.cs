// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microting.eForm.Infrastructure;
using Microting.eForm.Infrastructure.Data.Entities;
using Microting.ItemsPlanningBase.Infrastructure.Data;
using Microting.ItemsPlanningBase.Infrastructure.Data.Entities;
using Rebus.Handlers;
using ServiceItemsPlanningPlugin.Infrastructure.Helpers;
using ServiceItemsPlanningPlugin.Messages;

namespace ServiceItemsPlanningPlugin.Handlers;

public class EformParsedByServerHandler : IHandleMessages<EformParsedByServer>
{
    private readonly eFormCore.Core _sdkCore;
    private readonly ItemsPlanningPnDbContext _dbContext;

    public EformParsedByServerHandler(eFormCore.Core sdkCore, DbContextHelper dbContextHelper)
    {
        _dbContext = dbContextHelper.GetDbContext();
        _sdkCore = sdkCore;
    }

    public async Task Handle(EformParsedByServer message)
    {
        await using MicrotingDbContext sdkDbContext = _sdkCore.DbContextHelper.GetDbContext();
        Case theCase = await sdkDbContext.Cases.FirstOrDefaultAsync(x => x.MicrotingUid == message.CaseId);
        if (theCase != null)
        {
            PlanningCaseSite planningCaseSite =
                await _dbContext.PlanningCaseSites.FirstOrDefaultAsync(x => x.MicrotingSdkCaseId == theCase.Id);
            if (planningCaseSite is { Status: < 70 })
            {
                planningCaseSite.Status = 70;
                await planningCaseSite.Update(_dbContext);
            }
        }
    }
}