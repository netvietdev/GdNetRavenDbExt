using Microsoft.Extensions.Logging;
using Raven.Client.Documents;
using Raven.Client.Documents.Indexes;
using Raven.Client.Documents.Operations;
using Raven.Client.Exceptions.Database;
using Raven.Client.ServerWide;
using Raven.Client.ServerWide.Operations;
using System.Reflection;

namespace GdNetRavenDbExt.Extensions;

public static class DocumentStoreExtensions
{
    public static void EnsureDatabaseExists(this IDocumentStore documentStore, ILogger logger, string dbName)
    {
        try
        {
            documentStore.Maintenance.ForDatabase(dbName).Send(new GetStatisticsOperation());
            logger.LogInformation("Database '{DatabaseName}' already exists.", dbName);
        }
        catch (DatabaseDoesNotExistException)
        {
            // Create the database record
            var result = documentStore.Maintenance.Server.Send(new CreateDatabaseOperation(new DatabaseRecord(dbName)));
            logger.LogInformation("Database '{DatabaseName}' did not exist. Just created.", dbName);
        }
    }

    public static void RecreateIndexes(this IDocumentStore documentStore, ILogger logger, string dbName, params Assembly[] assemblies)
    {
        foreach (var asm in assemblies)
        {
            IndexCreation.CreateIndexes(asm, documentStore, database: dbName);
            logger.LogInformation("Indexes from assembly '{AssemblyName}' have been recreated in database '{DatabaseName}'.", asm.FullName, dbName);
        }
    }
}
