//need to include following packages
using System;
using System.Security.Cryptography;
using System.Text;
using System.IO;

class Program
{
    static void Main()
    {
        // A Menu that shows options to get started
        while (true)
        {
            Console.WriteLine("Choose an option:");
            Console.WriteLine("1. Encrypt a message");
            Console.WriteLine("2. Decrypt a message");
            Console.WriteLine("3. Exit");
            string? choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.WriteLine("enter a message to encrypt");
                    string? message = Console.ReadLine();
                    Console.WriteLine("Enter 16 digit key");
                    string keyEncrypt = Console.ReadLine();
                    string encrypted = Encrypt(message, keyEncrypt);
                    Console.WriteLine($"Encrypted the text: {encrypted}");

                    break;
                case "2":
                    // DecryptMessage();
                    Console.WriteLine("enter the decrypted message");
                    string? encryptText = Console.ReadLine();
                    Console.WriteLine("Enter 16 digit key");
                    string keyDecrypt = Console.ReadLine();
                    string decrypted = Decrypt(encryptText, keyDecrypt);
                    Console.WriteLine($"Decrypted the text: {decrypted}");

                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Invalid choice, please try again.");
                    break;
            }
        }
    }
    static string Encrypt(string PlainText, string key)
    {
        //Here we can use any algorithm
        using Aes aes = Aes.Create();
        aes.Key = Encoding.UTF8.GetBytes(key); //Encoding all char in a sequence of bytes

        var iv = aes.IV; //Initialization vector

        using var encryptor = aes.CreateEncryptor();
        using var ms = new MemoryStream();
        ms.Write(iv, 0, iv.Length); //Write the IV to the beginning of the stream
        using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
        {
            using var sw = new StreamWriter(cs);
            sw.Write(PlainText);
        }
        return Convert.ToBase64String(ms.ToArray()); //Convert the stream to a base64 string


    }

    static string Decrypt(string cipherText, string key)
    {
        //Here we can use any algorithm
        //step-1: convert the encrypted text to byte 
        var fullBytes = Convert.FromBase64String(cipherText);
        using Aes aes = Aes.Create();
        aes.Key = Encoding.UTF8.GetBytes(key); //Encoding all char in a sequence of bytes

        //step-2:create es object and set the key
        byte[] iv = new byte[16]; // AES block size is 16 bytes
        Array.Copy(fullBytes, 0, iv,0,16); // Copy the IV from the beginning of the byte array
        //step-3:extract and set initialization vector
        using var decryptor = aes.CreateDecryptor();
        //step-4:create decryptor object
        using var ms = new MemoryStream(fullBytes, 16, fullBytes.Length - 16); // Create a memory stream excluding the IV

        //step-5:create a memory stream for encrypted data
                
        //step-6:wrap crypto stream and read the decrypted data

        //step-:return the decrypted plain text
        return ReadDecryptedData(ms, decryptor);
    }
}

