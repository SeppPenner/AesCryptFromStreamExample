// --------------------------------------------------------------------------------------------------------------------
// <copyright file="XmlServiceTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="XmlService" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace AesCryptFromStreamExample.Tests;

/// <summary>
/// A class to test the <see cref="XmlService"/> class.
/// </summary>
[TestClass]
public class XmlServiceTests
{
    /// <summary>
    /// The XML service under test.
    /// </summary>
    private readonly IXmlService xmlService = new XmlService();

    /// <summary>
    /// Checks whether the root element name given as <see cref="XmlRootAttribute"/> is used and the items are
    /// written as DbConnection elements below it.
    /// </summary>
    [TestMethod]
    public void SerializeToStringWritesTheGivenRootElement()
    {
        var xmlString = this.xmlService.SerializeToString(TestDataProvider.GetDatabaseConnections(), new XmlRootAttribute("DbConnections"));

        StringAssert.Contains(xmlString, "<DbConnections");
        StringAssert.Contains(xmlString, "<DbConnection>");
        StringAssert.Contains(xmlString, "<Name>ASDF cloud</Name>");
        StringAssert.Contains(xmlString, "<ConnectionString>cloud.asdf.org:user:password</ConnectionString>");
    }

    /// <summary>
    /// Checks whether the XML declaration announces the utf-16 encoding. The declaration says that because the
    /// <see cref="XmlSerializer"/> writes into a <see cref="StringWriter"/>, while the bytes on disk are UTF-32.
    /// The <see cref="StringReader"/> used for reading ignores the declaration, which is why the roundtrip works.
    /// </summary>
    [TestMethod]
    public void SerializeToStringDeclaresTheUtf16Encoding()
    {
        var xmlString = this.xmlService.SerializeToString(TestDataProvider.GetDatabaseConnections(), new XmlRootAttribute("DbConnections"));

        StringAssert.StartsWith(xmlString, "<?xml version=\"1.0\" encoding=\"utf-16\"?>");
    }

    /// <summary>
    /// Checks whether the serialized connections are returned unchanged by the deserialization, although both
    /// directions use a different type to describe the same XML.
    /// </summary>
    [TestMethod]
    public void SerializeAndImportReturnsTheSameConnections()
    {
        var xmlString = this.xmlService.SerializeToString(TestDataProvider.GetDatabaseConnections(), new XmlRootAttribute("DbConnections"));
        var databaseConnections = this.xmlService.ImportDbConnectionsFromString(xmlString);

        Assert.AreEqual(2, databaseConnections.Count);
        Assert.AreEqual("ASDF cloud", databaseConnections[0].Name);
        Assert.AreEqual("cloud.asdf.org:user:password", databaseConnections[0].ConnectionString);
        Assert.AreEqual("ASDF cloud2", databaseConnections[1].Name);
        Assert.AreEqual("cloud.asdf2.org:user:password", databaseConnections[1].ConnectionString);
    }

    /// <summary>
    /// Checks whether an empty root element results in an empty list instead of a null reference.
    /// </summary>
    [TestMethod]
    public void ImportDbConnectionsFromStringWithAnEmptyRootReturnsAnEmptyList()
    {
        var databaseConnections = this.xmlService.ImportDbConnectionsFromString("<DbConnections />");

        Assert.AreEqual(0, databaseConnections.Count);
    }

    /// <summary>
    /// Checks whether broken XML is reported instead of being swallowed.
    /// </summary>
    [TestMethod]
    public void ImportDbConnectionsFromStringWithBrokenXmlThrowsAnInvalidOperationException()
    {
        Assert.ThrowsExactly<InvalidOperationException>(() => this.xmlService.ImportDbConnectionsFromString("<DbConnections>"));
    }
}
