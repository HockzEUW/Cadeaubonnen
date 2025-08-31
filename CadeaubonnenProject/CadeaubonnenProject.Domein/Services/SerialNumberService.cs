using System;
using System.Security.Cryptography;
using System.Text;

namespace CadeaubonnenProject.Domein.Services; 
                
public class SerialNumberService {

    private const string _secretKey = "ADmDcqb8KQB/OE1/6VM+kJra6UE0VBcw3uRz4dN268Y7M/UsiSz0FuGSsfNkasmDQFAvJIUUEdB2EBzxtrd0tQ==";

    static string CreatePrivateKey() { //gebruiken als we key zouden opslaan in db
        byte[] secretKey = GenerateRandomCryptographicBytes(64);

        // Convert key to base64 so can easily store it on the database.
        // This key should be kept private.
        var base64Secret = Convert.ToBase64String(secretKey);

        return base64Secret;
    }

    public string CreateLicense() {
        var licenseKey = Guid.NewGuid().ToString().ToUpper().Replace("-", "").Substring(0, 15);

        // Generate a Hmac license using secretkey
        var storedHmacOnDB = CalculateHmac(licenseKey, _secretKey).ToUpper();
        var HMACTruncated = storedHmacOnDB.Substring(0, 15);

        var licenseAndHMAC = InsertHyphen($"{licenseKey}{HMACTruncated}");

        return licenseAndHMAC;
    }

    public bool ValidateLicense(string licenseKey) {
        var tmp = licenseKey.Split('-');

        var license = $"{tmp[0]}{tmp[1]}{tmp[2]}";
        var licenseHmac = $"{tmp[3]}{tmp[4]}{tmp[5]}";

        string calculatedHmac = CalculateHmac(license, _secretKey);
        var HMACTruncated = calculatedHmac.ToUpper().Substring(0, 15);

        bool isValid = licenseHmac.Equals(HMACTruncated, StringComparison.OrdinalIgnoreCase);

        return isValid;
    }

    static string InsertHyphen(string input, int everyNthChar = 5) {
        var sb = new StringBuilder();
        for (int i = 0; i < input.Length; i++) {
            sb.Append(input[i]);
            if ((i + 1) % everyNthChar == 0 && i != input.Length - 1) {
                sb.Append("-");
            }
        }
        return sb.ToString();
    }

    static byte[] GenerateRandomCryptographicBytes(int keyLength) {
        byte[] key = new byte[keyLength];
        using (RandomNumberGenerator rng = RandomNumberGenerator.Create()) {
            rng.GetBytes(key);
        }
        return key;
    }

    static string CalculateHmac(string data, string hashKeyBase64) {
        var byteArray = Convert.FromBase64String(hashKeyBase64);
        return CalculateHmac(data, byteArray);
    }

    static string CalculateHmac(string data, byte[] hashKey) {
        var hmac = new HMACMD5(hashKey);
        byte[] hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
    }
}