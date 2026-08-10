AesCryptFromStreamExample
====================================

AesCryptFromStreamExample is an assembly/ library to serialize and encrypt data structures from C# as XML string to a file using [AESCrypt](https://www.aescrypt.com/).

[![Build status](https://ci.appveyor.com/api/projects/status/qd124sp96fhwkbgk?svg=true)](https://ci.appveyor.com/project/SeppPenner/aescryptfromstreamexample)
[![GitHub issues](https://img.shields.io/github/issues/SeppPenner/AesCryptFromStreamExample.svg)](https://github.com/SeppPenner/AesCryptFromStreamExample/issues)
[![GitHub forks](https://img.shields.io/github/forks/SeppPenner/AesCryptFromStreamExample.svg)](https://github.com/SeppPenner/AesCryptFromStreamExample/network)
[![GitHub stars](https://img.shields.io/github/stars/SeppPenner/AesCryptFromStreamExample.svg)](https://github.com/SeppPenner/AesCryptFromStreamExample/stargazers)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://raw.githubusercontent.com/SeppPenner/AesCryptFromStreamExample/master/License.txt)
[![Known Vulnerabilities](https://snyk.io/test/github/SeppPenner/AesCryptFromStreamExample/badge.svg)](https://snyk.io/test/github/SeppPenner/AesCryptFromStreamExample)
[![Blogger](https://img.shields.io/badge/Follow_me_on-blogger-orange)](https://franzhuber23.blogspot.de/)
[![Patreon](https://img.shields.io/badge/Patreon-F96854?logo=patreon&logoColor=white)](https://patreon.com/SeppPennerOpenSourceDevelopment)
[![PayPal](https://img.shields.io/badge/PayPal-00457C?logo=paypal&logoColor=white)](https://paypal.me/th070795)

## Basic usage
```csharp
private void Test()
{
    var dbConnections = new List<DbConnection>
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
    using (var aesCryptor = new AesCryptor())
    {
        aesCryptor.EncryptDbConnectionsToFile("Test.txt", dbConnections, "TestPW");
        //File Test.txt.aes created with the encrypted data types
        var dbConnectionsLoaded = aesCryptor.DecryptFileToDatabaseConnections("Test.txt", "TestPW");
        //dbConnectionsLoaded contains the stored data types in the file
    }
}
```

## Additional information
This example only works with the AESCrypt library from [NuGet](https://www.nuget.org/packages/SharpAESCrypt/).

Since version 1.0.9.0 the encrypted files are written in AES Crypt file format version 3, which the
library uses by default. Files written by version 1.0.8.0 and earlier use format version 2 and can
still be read, the other way round does not work.

You can easily customize the services when changing the [DbConnection](https://github.com/SeppPenner/AesCryptFromStreamExample/blob/master/src/AesCryptFromStreamExample/Datatypes/DbConnection.cs) class, the `XmlRootAttribute("DbConnections")`
in the [AESCryptor](https://github.com/SeppPenner/AesCryptFromStreamExample/blob/master/src/AesCryptFromStreamExample/AesCryptor.cs) class and the [DbConnections](https://github.com/SeppPenner/AesCryptFromStreamExample/blob/master/src/AesCryptFromStreamExample/Datatypes/DbConnections.cs) class (Especially the `[XmlRoot("DbConnections")]`) to anything else
(Maybe even a generic way with `T` parameter is possible).

Change history
--------------

See the [Changelog](https://github.com/SeppPenner/AesCryptFromStreamExample/blob/master/Changelog.md).