// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace ServiceItemsPlanningPlugin.Messages;

public class eFormCompleted
{
    public int? caseId { get; protected set; }
    public int? MicrotingUId { get; protected set; }
    public int? CheckId { get; protected set; }

    public eFormCompleted(int? caseId, int? MicrotingUId, int? checkId)
    {
        this.caseId = caseId;
        this.MicrotingUId = MicrotingUId;
        this.CheckId = checkId;
    }
}