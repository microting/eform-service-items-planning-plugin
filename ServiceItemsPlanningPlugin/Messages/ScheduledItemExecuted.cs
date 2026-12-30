// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ServiceItemsPlanningPlugin.Messages;

public class ScheduledItemExecuted
{
    public int PlanningId { get; }
    public int? PlanningSiteId { get; }

    public ScheduledItemExecuted(int planningId, int? planningSiteId = null)
    {
        PlanningId = planningId;
        PlanningSiteId = planningSiteId;
    }
}