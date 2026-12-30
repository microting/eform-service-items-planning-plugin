// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace ServiceItemsPlanningPlugin.Messages;

public class eFormRetrieved
{
    public int CaseId { get; protected set; }

    public eFormRetrieved(int caseId)
    {
        this.CaseId = caseId;
    }
}