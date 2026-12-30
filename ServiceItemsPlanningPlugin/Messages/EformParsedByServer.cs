// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace ServiceItemsPlanningPlugin.Messages;

public class EformParsedByServer
{
    public int CaseId { get; protected set; }

    public EformParsedByServer(int caseId)
    {
        CaseId = caseId;
    }
}