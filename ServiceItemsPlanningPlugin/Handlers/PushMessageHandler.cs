// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microting.eForm.Infrastructure;
using Microting.eForm.Infrastructure.Constants;
using Microting.eForm.Infrastructure.Data.Entities;
using Microting.eFormApi.BasePn.Infrastructure.Helpers;
using Microting.ItemsPlanningBase.Infrastructure.Data;
using Microting.ItemsPlanningBase.Infrastructure.Data.Entities;
using Rebus.Handlers;
using ServiceItemsPlanningPlugin.Infrastructure.Helpers;
using ServiceItemsPlanningPlugin.Messages;

namespace ServiceItemsPlanningPlugin.Handlers;

public class PushMessageHandler : IHandleMessages<PushMessage>
{
    private readonly eFormCore.Core _sdkCore;
    private readonly ItemsPlanningPnDbContext _dbContext;

    public PushMessageHandler(eFormCore.Core sdkCore, DbContextHelper dbContextHelper)
    {
        _dbContext = dbContextHelper.GetDbContext();
        _sdkCore = sdkCore;
    }

    public async Task Handle(PushMessage message)
    {
        Console.WriteLine("info: ItemsPlanningService PushMessageHandler.Handle : PushMessage");
        Planning planning = await _dbContext.Plannings.FirstOrDefaultAsync(x => x.Id == message.PlanningId);
        if (planning != null)
        {
            Console.WriteLine("info: ItemsPlanningService PushMessageHandler.Handle : Planning found in DB : " + planning.Id);
            await using MicrotingDbContext microtingDbContext = _sdkCore.DbContextHelper.GetDbContext();
            List<PlanningSite> planningSites =
                await _dbContext.PlanningSites.Where(x => x.PlanningId == message.PlanningId && x.WorkflowState != Constants.WorkflowStates.Removed).ToListAsync();

            foreach (PlanningSite planningSite in planningSites)
            {
                Site site = await microtingDbContext.Sites.FirstOrDefaultAsync(x => x.Id == planningSite.SiteId);
                if (site != null)
                {
                    Console.WriteLine($"info: ItemsPlanningService PushMessageHandler.Handle : Site found in DB : {site.Id} - {site.Name}");
                    PlanningNameTranslation planningNameTranslation =
                        await _dbContext.PlanningNameTranslation.FirstAsync(x =>
                            x.PlanningId == planning.Id
                            && x.LanguageId == site.LanguageId);

                    var folder = await GetTopFolderName((int)planning.SdkFolderId!, microtingDbContext);
                    string body = "";
                    if (folder != null)
                    {
                        planning.SdkFolderId = microtingDbContext.Folders.First(y => y.Id == planning.SdkFolderId).Id;
                        FolderTranslation folderTranslation =
                            await microtingDbContext.FolderTranslations.FirstAsync(x =>
                                x.FolderId == folder.Id && x.LanguageId == site.LanguageId);
                        body = $"{folderTranslation.Name} ({site.Name};{DateTime.Now:dd.MM.yyyy})";
                    }

                    PlanningCaseSite planningCaseSite = await _dbContext.PlanningCaseSites.FirstOrDefaultAsync(x =>
                        x.PlanningId == planningSite.PlanningId
                        && x.MicrotingSdkSiteId == planningSite.SiteId
                        && x.Status != 100
                        && x.WorkflowState == Constants.WorkflowStates.Created);
                    Log.LogEvent($"info: ItemsPlanningService PushMessageHandler.Handle : Sending push message body: {body}, title : {planningNameTranslation.Name} to site.id : {site.Id}");
                    Case @case =
                        await microtingDbContext.Cases.FirstAsync(x =>
                            x.Id == planningCaseSite.MicrotingSdkCaseId);
                    await _sdkCore.SendPushMessage(site.Id, planningNameTranslation.Name, body, (int)@case.MicrotingUid!);
                }
            }

            planning.PushMessageSent = true;
            await planning.Update(_dbContext);
        }
    }

    private async Task<Folder> GetTopFolderName(int folderId, MicrotingDbContext dbContext)
    {
        var result = await dbContext.Folders.FirstAsync(y => y.Id == folderId);
        if (result.ParentId != null)
        {
            result = await GetTopFolderName((int)result.ParentId, dbContext);
        }
        return result;
    }
}