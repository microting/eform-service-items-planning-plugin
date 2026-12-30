// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ServiceItemsPlanningPlugin.Handlers;

using System.Linq;
using System.Threading.Tasks;
using Infrastructure.Helpers;
using Messages;
using Microsoft.EntityFrameworkCore;
using Microting.ItemsPlanningBase.Infrastructure.Data;
using Rebus.Bus;
using Rebus.Handlers;
using Constants = Microting.eForm.Infrastructure.Constants.Constants;
using Microting.eFormApi.BasePn.Infrastructure.Helpers;

public class ScheduledItemExecutedHandler(
    DbContextHelper dbContextHelper,
    IBus bus,
    eFormCore.Core sdkCore)
    : IHandleMessages<ScheduledItemExecuted>
{
    private readonly ItemsPlanningPnDbContext _dbContext = dbContextHelper.GetDbContext();
    private readonly eFormCore.Core _sdkCore = sdkCore;

    public async Task Handle(ScheduledItemExecuted message)
    {
        var planning = await _dbContext.Plannings
            .Where(x => x.WorkflowState != Constants.WorkflowStates.Removed)
            .FirstOrDefaultAsync(x => x.Id == message.PlanningId);

        var siteIds = _dbContext.PlanningSites
            .Where(x => x.WorkflowState != Constants.WorkflowStates.Removed
                        && x.PlanningId == planning.Id)
            .Select(x => x.SiteId)
            .ToList();
        if (!siteIds.Any())
        {
            Log.LogEvent("info: ScheduledItemExecutedHandler.Task: SiteIds not set");
            return;
        }

        Log.LogEvent($"info: ScheduledItemExecutedHandler.Task: SiteIds {string.Join(", ", siteIds)}");

        if (message.PlanningSiteId.HasValue)
        {
            await bus.SendLocal(new PlanningCaseSingleCreate(planning.Id, planning.RelatedEFormId, message.PlanningSiteId.Value));
        }
        else
        {
            await bus.SendLocal(new PlanningCaseCreate(planning.Id, planning.RelatedEFormId));
        }
    }
}