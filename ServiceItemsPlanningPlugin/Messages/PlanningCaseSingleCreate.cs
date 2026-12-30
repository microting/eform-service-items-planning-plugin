// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace ServiceItemsPlanningPlugin.Messages;

public class PlanningCaseSingleCreate
{
    public int PlanningId { get; }

    public int PlanningSiteId { get; }

    public int RelatedEFormId { get; set; }

    public PlanningCaseSingleCreate(int planningId, int relatedEFormId, int planningSiteId)
    {
        PlanningId = planningId;
        RelatedEFormId = relatedEFormId;
        PlanningSiteId = planningSiteId;
    }
}