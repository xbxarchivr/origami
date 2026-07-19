using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace origami.Helpers
{
    public class Signing
    {

        private static RSACryptoServiceProvider rsa = new();

        private static readonly string format = "--rbxsig2%{0}%{1}";
        private static readonly string newLine = "\r\n";

        static Signing()
        {
            string? path = "rsa.pem";
            if (path == null) throw new Exception("read the github u fucking baboon");
            rsa.ImportFromPem(File.ReadAllText(path));
        }

        public static string SignString(string stringToSign, bool bUseRbxSig = false)
        {
            if (bUseRbxSig)
            {
                string script = newLine + stringToSign;
                byte[] signature = rsa.SignData(Encoding.Default.GetBytes(script), SHA1.Create());

                return string.Format(format, Convert.ToBase64String(signature), script);
            }
            else
            {
                byte[] signature = rsa!.SignData(Encoding.Default.GetBytes(stringToSign), SHA1.Create());
                return Convert.ToBase64String(signature);
            }
        }
        public static string SignJson(dynamic JSONToSign)
        {
            string script = newLine + JsonConvert.SerializeObject(JSONToSign);
            byte[] signature = rsa.SignData(Encoding.Default.GetBytes(script), SHA1.Create());

            return string.Format(format, Convert.ToBase64String(signature), script);
        }

    }
}
