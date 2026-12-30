// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ServiceItemsPlanningPlugin.Scheduler.Jobs;

using System.Threading.Tasks;

public interface IJob
{
    Task Execute();
}