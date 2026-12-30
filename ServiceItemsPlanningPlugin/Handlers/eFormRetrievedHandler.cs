// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microsoft.EntityFrameworkCore;
using Microting.eForm.Infrastructure;
using Microting.eForm.Infrastructure.Data.Entities;

namespace ServiceItemsPlanningPlugin.Handlers;

using System.Threading.Tasks;
using Infrastructure.Helpers;
using Messages;
using Microting.ItemsPlanningBase.Infrastructure.Data;
using Microting.ItemsPlanningBase.Infrastructure.Data.Entities;
using Rebus.Handlers;

public class EFormRetrievedHandler : IHandleMessages<eFormRetrieved>
{
    private readonly eFormCore.Core _sdkCore;
    private readonly ItemsPlanningPnDbContext _dbContext;

    public EFormRetrievedHandler(eFormCore.Core sdkCore, DbContextHelper dbContextHelper)
    {
        _dbContext = dbContextHelper.GetDbContext();
        _sdkCore = sdkCore;
    }

    public async Task Handle(eFormRetrieved message)
    {
        await using MicrotingDbContext sdkDbContext = _sdkCore.DbContextHelper.GetDbContext();
        Case theCase = await sdkDbContext.Cases.FirstOrDefaultAsync(x => x.MicrotingUid == message.CaseId);
        if (theCase != null)
        {
            PlanningCaseSite planningCaseSite =
                await _dbContext.PlanningCaseSites.FirstOrDefaultAsync(x => x.MicrotingSdkCaseId == theCase.Id);
            if (planningCaseSite is { Status: < 77 })
            {
                planningCaseSite.Status = 77;
                await planningCaseSite.Update(_dbContext);
            }
        }
    }
}