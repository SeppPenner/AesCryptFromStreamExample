// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TestDataProvider.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to provide the test data used in the tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace AesCryptFromStreamExample.Tests;

/// <summary>
/// A class to provide the test data used in the tests.
/// </summary>
public static class TestDataProvider
{
    /// <summary>
    /// The password used in all tests. It is the same password the demo project uses.
    /// </summary>
    public const string Password = "TestPW";

    /// <summary>
    /// Gets the <see cref="List{T}"/> of <see cref="DbConnection"/>s used in the tests. These are the same
    /// connections the demo project writes, so that the legacy test file can be checked against them.
    /// </summary>
    /// <returns>A <see cref="List{T}"/> of <see cref="DbConnection"/>s.</returns>
    public static List<DbConnection> GetDatabaseConnections()
    {
        return new List<DbConnection>
        {
            new DbConnection
            {
                ConnectionString = "cloud.asdf.org:user:password",
                Name = "ASDF cloud"
            },
            new DbConnection
            {
                ConnectionString = "cloud.asdf2.org:user:password",
                Name = "ASDF cloud2"
            }
        };
    }
}
