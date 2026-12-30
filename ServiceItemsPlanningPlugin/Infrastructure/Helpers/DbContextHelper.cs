// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace ServiceItemsPlanningPlugin.Infrastructure.Helpers;

using Microting.ItemsPlanningBase.Infrastructure.Data;
using Microting.ItemsPlanningBase.Infrastructure.Data.Factories;

public class DbContextHelper
{
    private string ConnectionString { get;}

    public DbContextHelper(string connectionString)
    {
        ConnectionString = connectionString;
    }

    public ItemsPlanningPnDbContext GetDbContext()
    {
        ItemsPlanningPnContextFactory contextFactory = new ItemsPlanningPnContextFactory();

        return contextFactory.CreateDbContext(new[] { ConnectionString });
    }
}