// --------------------------------------------------------------------------------------------------------------------
// <copyright file="AesCryptorTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="AesCryptor" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace AesCryptFromStreamExample.Tests;

/// <summary>
/// A class to test the <see cref="AesCryptor"/> class.
/// </summary>
[TestClass]
public class AesCryptorTests
{
    /// <summary>
    /// The file written by version 1.0.8.0 with the old SharpAESCrypt.dll package, without the .aes extension.
    /// </summary>
    private static readonly string LegacyFileName = Path.Combine(AppContext.BaseDirectory, "TestData", "LegacyFormat.txt");

    /// <summary>
    /// The directory the encrypted files of a single test are written to.
    /// </summary>
    private string testDirectory = string.Empty;

    /// <summary>
    /// Creates an empty directory outside of the repository for the files of the running test.
    /// </summary>
    [TestInitialize]
    public void CreateTestDirectory()
    {
        this.testDirectory = Path.Combine(Path.GetTempPath(), $"AesCryptFromStreamExample_{Guid.NewGuid():N}");
        Directory.CreateDirectory(this.testDirectory);
    }

    /// <summary>
    /// Removes the directory of the finished test.
    /// </summary>
    [TestCleanup]
    public void DeleteTestDirectory()
    {
        if (Directory.Exists(this.testDirectory))
        {
            Directory.Delete(this.testDirectory, true);
        }
    }

    /// <summary>
    /// Checks whether the encrypted connections are returned unchanged after decrypting the file again.
    /// </summary>
    [TestMethod]
    public void EncryptAndDecryptReturnsTheSameConnections()
    {
        var fileName = this.GetTestFileName();
        using var aesCryptor = new AesCryptor();

        aesCryptor.EncryptDbConnectionsToFile(fileName, TestDataProvider.GetDatabaseConnections(), TestDataProvider.Password);
        var loadedConnections = aesCryptor.DecryptFileToDatabaseConnections(fileName, TestDataProvider.Password).ToList();

        AssertDatabaseConnections(loadedConnections);
    }

    /// <summary>
    /// Checks whether the .aes extension is appended to the given file name.
    /// </summary>
    [TestMethod]
    public void EncryptAppendsTheAesExtensionToTheFileName()
    {
        var fileName = this.GetTestFileName();
        using var aesCryptor = new AesCryptor();

        aesCryptor.EncryptDbConnectionsToFile(fileName, TestDataProvider.GetDatabaseConnections(), TestDataProvider.Password);

        Assert.IsTrue(File.Exists($"{fileName}.aes"), "The encrypted file was not written.");
        Assert.IsFalse(File.Exists(fileName), "The file name without the extension must not be used.");
    }

    /// <summary>
    /// Checks whether encrypting twice replaces the content of the existing file instead of appending to it.
    /// </summary>
    [TestMethod]
    public void EncryptTwiceReplacesTheExistingFile()
    {
        var fileName = this.GetTestFileName();
        using var aesCryptor = new AesCryptor();
        aesCryptor.EncryptDbConnectionsToFile(fileName, TestDataProvider.GetDatabaseConnections(), TestDataProvider.Password);

        var singleConnection = new List<DbConnection>
        {
            new DbConnection
            {
                ConnectionString = "cloud.asdf3.org:user:password",
                Name = "ASDF cloud3"
            }
        };

        aesCryptor.EncryptDbConnectionsToFile(fileName, singleConnection, TestDataProvider.Password);
        var loadedConnections = aesCryptor.DecryptFileToDatabaseConnections(fileName, TestDataProvider.Password).ToList();

        Assert.AreEqual(1, loadedConnections.Count);
        Assert.AreEqual("ASDF cloud3", loadedConnections[0].Name);
    }

    /// <summary>
    /// Checks whether an empty list survives the roundtrip as an empty list.
    /// </summary>
    [TestMethod]
    public void EncryptAndDecryptAnEmptyListReturnsAnEmptyList()
    {
        var fileName = this.GetTestFileName();
        using var aesCryptor = new AesCryptor();

        aesCryptor.EncryptDbConnectionsToFile(fileName, new List<DbConnection>(), TestDataProvider.Password);
        var loadedConnections = aesCryptor.DecryptFileToDatabaseConnections(fileName, TestDataProvider.Password).ToList();

        Assert.AreEqual(0, loadedConnections.Count);
    }

    /// <summary>
    /// Checks whether the file is written in the AES Crypt file format version 3, which is the default of the
    /// encryption library. Version 1.0.8.0 and earlier wrote version 2.
    /// </summary>
    [TestMethod]
    public void EncryptWritesTheAesCryptFileFormatVersion3()
    {
        var fileName = this.GetTestFileName();
        using var aesCryptor = new AesCryptor();

        aesCryptor.EncryptDbConnectionsToFile(fileName, TestDataProvider.GetDatabaseConnections(), TestDataProvider.Password);
        var fileBytes = File.ReadAllBytes($"{fileName}.aes");

        Assert.AreEqual("AES", Encoding.ASCII.GetString(fileBytes, 0, 3));
        Assert.AreEqual<byte>(3, fileBytes[3]);
    }

    /// <summary>
    /// Checks whether decrypting with a wrong password is reported instead of returning garbage.
    /// </summary>
    [TestMethod]
    public void DecryptWithAWrongPasswordThrowsAWrongPasswordException()
    {
        var fileName = this.GetTestFileName();
        using var aesCryptor = new AesCryptor();
        aesCryptor.EncryptDbConnectionsToFile(fileName, TestDataProvider.GetDatabaseConnections(), TestDataProvider.Password);

        Assert.ThrowsExactly<WrongPasswordException>(() => aesCryptor.DecryptFileToDatabaseConnections(fileName, "WrongPW"));
    }

    /// <summary>
    /// Checks whether a missing file is reported by the file system instead of being treated as empty data.
    /// </summary>
    [TestMethod]
    public void DecryptAMissingFileThrowsAFileNotFoundException()
    {
        var fileName = Path.Combine(this.testDirectory, "DoesNotExist.txt");
        using var aesCryptor = new AesCryptor();

        Assert.ThrowsExactly<FileNotFoundException>(() => aesCryptor.DecryptFileToDatabaseConnections(fileName, TestDataProvider.Password));
    }

    /// <summary>
    /// Checks whether a file written by version 1.0.8.0 can still be read. That version used the package
    /// SharpAESCrypt.dll 1.3.4, which wrote the AES Crypt file format version 2.
    /// </summary>
    [TestMethod]
    public void DecryptAFileWrittenByVersion108ReturnsTheConnections()
    {
        var legacyBytes = File.ReadAllBytes($"{LegacyFileName}.aes");
        Assert.AreEqual<byte>(2, legacyBytes[3], "The test file is not in the old file format any more.");

        using var aesCryptor = new AesCryptor();
        var loadedConnections = aesCryptor.DecryptFileToDatabaseConnections(LegacyFileName, TestDataProvider.Password).ToList();

        AssertDatabaseConnections(loadedConnections);
    }

    /// <summary>
    /// Checks whether the connections are the ones of the <see cref="TestDataProvider"/>.
    /// </summary>
    /// <param name="databaseConnections">The <see cref="List{T}"/> of <see cref="DbConnection"/>s to be checked.</param>
    private static void AssertDatabaseConnections(List<DbConnection> databaseConnections)
    {
        Assert.AreEqual(2, databaseConnections.Count);
        Assert.AreEqual("ASDF cloud", databaseConnections[0].Name);
        Assert.AreEqual("cloud.asdf.org:user:password", databaseConnections[0].ConnectionString);
        Assert.AreEqual("ASDF cloud2", databaseConnections[1].Name);
        Assert.AreEqual("cloud.asdf2.org:user:password", databaseConnections[1].ConnectionString);
    }

    /// <summary>
    /// Gets the file name of the running test, without the .aes extension the cryptor appends.
    /// </summary>
    /// <returns>The file name as <see cref="string"/>.</returns>
    private string GetTestFileName()
    {
        return Path.Combine(this.testDirectory, "Test.txt");
    }
}
