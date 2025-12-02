using System;
using System.Collections.Generic;

namespace ShadowCat.Core.Interfaces.Services
{
    public interface ICryptoService
    {
       
        Ed25519KeyPair GenerateIdentityKeyPair();     
        X25519KeyPair GenerateSignedPreKeyPair();        
        List<X25519KeyPair> GenerateOneTimePreKeys(int count); 

      
        byte[] SignData(byte[] privateKeySeed, byte[] data);
        bool VerifySignature(byte[] publicKey, byte[] data, byte[] signature);

       
        byte[] CalculateSharedSecret(byte[] privateKey, byte[] publicKey);

        
        string KeyToString(byte[] key);
        byte[] StringToKey(string keyString);
    }

  
    public class Ed25519KeyPair
    {
        public byte[] PublicKey { get; set; } = new byte[32];
        public byte[] PrivateKey { get; set; } = new byte[32]; 
    }

   
    public class X25519KeyPair
    {
        public byte[] PublicKey { get; set; } = new byte[32]; 
        public byte[] PrivateKey { get; set; } = new byte[32]; 
        public int KeyId { get; set; }
    }
}
