using System;
using System.IO;
using System.Security.Cryptography;

class Program
{
    static void Main()
    {
        using var rsa = RSA.Create(2048);

        File.WriteAllText("rsa.pem", rsa.ExportPkcs8PrivateKeyPem());
        File.WriteAllText("rsa_pkcs1.pem", rsa.ExportRSAPrivateKeyPem());
        File.WriteAllText("rsapublic.pem", rsa.ExportRSAPublicKeyPem());
        File.WriteAllText("rsapublic_pkcs1.pem", rsa.ExportSubjectPublicKeyInfoPem());

        using var csp = new RSACryptoServiceProvider();
        csp.ImportParameters(rsa.ExportParameters(false));

        string publicBlob = Convert.ToBase64String(csp.ExportCspBlob(false));
        File.WriteAllText("bgiaablob.txt", publicBlob);
    }
}