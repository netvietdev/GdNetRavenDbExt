using Microsoft.Extensions.Logging;
using Raven.Client.Documents;
using Raven.Client.Documents.Indexes;
using Raven.Client.Documents.Operations;
using Raven.Client.Exceptions.Database;
using Raven.Client.ServerWide;
using Raven.Client.ServerWide.Operations;
using System.Reflection;

namespace GdNetRavenDbExt;

public static class DocumentStoreExtensions
{
    public static void EnsureDatabaseExists(this IDocumentStore documentStore, ILogger logger, string dbName)
    {
        try
        {
            documentStore.Maintenance.ForDatabase(dbName).Send(new GetStatisticsOperation());
            logger.LogInformation("Database '{DatabaseName}' does exist.", dbName);
        }
        catch (DatabaseDoesNotExistException)
        {
            // Create the database record
            logger.LogInformation("Database '{DatabaseName}' does not exist. Creating...", dbName);
            documentStore.Maintenance.Server.Send(new CreateDatabaseOperation(new DatabaseRecord(dbName)));
        }
    }

    public static void RecreateIndexes(this IDocumentStore documentStore, ILogger logger, string dbName, params Assembly[] assemblies)
    {
        logger.LogInformation("Creating indexes for database '{DatabaseName}'...", dbName);

        foreach (var asm in assemblies)
        {
            IndexCreation.CreateIndexes(asm, documentStore, database: dbName);
        }
    }
}
