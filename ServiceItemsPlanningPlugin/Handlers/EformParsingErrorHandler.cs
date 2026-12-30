// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Linq;
using System.Threading.Tasks;
using Microting.ItemsPlanningBase.Infrastructure.Data;
using Microting.ItemsPlanningBase.Infrastructure.Data.Entities;
using Rebus.Handlers;
using ServiceItemsPlanningPlugin.Infrastructure.Helpers;
using ServiceItemsPlanningPlugin.Messages;

namespace ServiceItemsPlanningPlugin.Handlers;

public class EformParsingErrorHandler : IHandleMessages<EformParsingError>
{
    private readonly ItemsPlanningPnDbContext _dbContext;

    public EformParsingErrorHandler(DbContextHelper dbContextHelper)
    {
        _dbContext = dbContextHelper.GetDbContext();
    }

#pragma warning disable 1998
    public async Task Handle(EformParsingError message)
    {
        PlanningCaseSite planningCaseSite = _dbContext.PlanningCaseSites.FirstOrDefault(x => x.MicrotingSdkCaseId == message.CaseId);
        if (planningCaseSite is { Status: < 110 })
        {
            planningCaseSite.Status = 110;
            await planningCaseSite.Update(_dbContext);
        }
    }
}