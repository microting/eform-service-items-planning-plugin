// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ServiceItemsPlanningPlugin.Scheduler;

using System;
using System.Collections.Generic;
using System.Threading;
using Jobs;

public class SchedulerService
{
    private readonly List<Timer> _timers = new List<Timer>();
    public void ScheduleTask(double interval, IJob job)
    {
        var timer = new Timer(x =>
        {
            Console.WriteLine("info: SchedulerService.Time got called");
            job.Execute();
        }, null, TimeSpan.Zero, TimeSpan.FromMinutes(interval));
        _timers.Add(timer);
    }
}