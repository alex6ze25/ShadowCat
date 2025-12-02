
﻿using System;

using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Macs;

using Org.BouncyCastle.Crypto.Prng;
using ShadowCat.Core.Interfaces.Services;

namespace ShadowCat.Business.Services
{
    public class CryptoService : ICryptoService
    {
        private readonly SecureRandom _rng = new SecureRandom();

       
        public Ed25519KeyPair GenerateIdentityKeyPair()
        {
            var priv = new Ed25519PrivateKeyParameters(_rng);
            var pub = priv.GeneratePublicKey();

            return new Ed25519KeyPair
            {
                PublicKey = pub.GetEncoded(),   
                PrivateKey = priv.GetEncoded() 
            };
        }

        public X25519KeyPair GenerateSignedPreKeyPair()
        {
            var priv = new X25519PrivateKeyParameters(_rng);
            var pub = priv.GeneratePublicKey();

            return new X25519KeyPair
            {
                PublicKey = pub.GetEncoded(),  
                PrivateKey = priv.GetEncoded(),
                KeyId = GenerateKeyId()
            };
        }

        public List<X25519KeyPair> GenerateOneTimePreKeys(int count)
        {
            var list = new List<X25519KeyPair>(count);
            for (int i = 0; i < count; i++)
            {
                var kp = GenerateSignedPreKeyPair();
                kp.KeyId = i + 1; 
                list.Add(kp);
            }
            return list;
        }

        // ----- Signature (Ed25519) -----
        // privateKeySeed must be 32 bytes (Ed25519 seed)
        public byte[] SignData(byte[] privateKeySeed, byte[] data)
        {
            if (privateKeySeed is null) throw new ArgumentNullException(nameof(privateKeySeed));
            if (data is null) throw new ArgumentNullException(nameof(data));
            if (privateKeySeed.Length != 32) throw new ArgumentException("Ed25519 private key seed must be 32 bytes.", nameof(privateKeySeed));

            var priv = new Ed25519PrivateKeyParameters(privateKeySeed, 0);
            var signer = new Ed25519Signer();
            signer.Init(true, priv);
            signer.BlockUpdate(data, 0, data.Length);
            return signer.GenerateSignature(); 
        }

        public bool VerifySignature(byte[] publicKey, byte[] data, byte[] signature)
        {
            try
            {
                if (publicKey is null) throw new ArgumentNullException(nameof(publicKey));
                if (data is null) throw new ArgumentNullException(nameof(data));
                if (signature is null) throw new ArgumentNullException(nameof(signature));
                if (publicKey.Length != 32) throw new ArgumentException("Ed25519 public key must be 32 bytes.", nameof(publicKey));

                var pub = new Ed25519PublicKeyParameters(publicKey, 0);
                var verifier = new Ed25519Signer();
                verifier.Init(false, pub);
                verifier.BlockUpdate(data, 0, data.Length);
                return verifier.VerifySignature(signature);
            }
            catch
            {
                return false;
            }
        }

        // ----- ECDH (X25519) -----
        // privateKey and publicKey must be 32 bytes raw keys
        // returns 32 bytes derived key (HKDF-SHA256 output)
        public byte[] CalculateSharedSecret(byte[] privateKey, byte[] publicKey)
        {
            if (privateKey is null) throw new ArgumentNullException(nameof(privateKey));
            if (publicKey is null) throw new ArgumentNullException(nameof(publicKey));
            if (privateKey.Length != 32) throw new ArgumentException("X25519 private key must be 32 bytes.", nameof(privateKey));
            if (publicKey.Length != 32) throw new ArgumentException("X25519 public key must be 32 bytes.", nameof(publicKey));

            var priv = new X25519PrivateKeyParameters(privateKey, 0);
            var pub = new X25519PublicKeyParameters(publicKey, 0);

            var rawShared = new byte[X25519PrivateKeyParameters.SecretSize]; // 32
            priv.GenerateSecret(pub, rawShared, 0);

            // Use HKDF-SHA256 to derive a symmetric key from rawShared
            var hkdf = new HkdfBytesGenerator(new Sha256Digest());
            // No salt (null) is acceptable but in production pass a proper salt
            byte[] salt = null;
            byte[] info = Encoding.UTF8.GetBytes("ShadowCat X25519 HKDF"); // context info
            var hkdfParams = new HkdfParameters(rawShared, salt, info);
            hkdf.Init(hkdfParams);

            var okm = new byte[32]; // output keying material length (32 bytes)
            hkdf.GenerateBytes(okm, 0, okm.Length);
            return okm;
        }


        public string KeyToString(byte[] key)
        {
            if (key is null) throw new ArgumentNullException(nameof(key));
            return Convert.ToBase64String(key);
        }

        public byte[] StringToKey(string keyString)
        {
            if (keyString is null) throw new ArgumentNullException(nameof(keyString));
            return Convert.FromBase64String(keyString);
        }


        private int GenerateKeyId()
        {
            var bytes = new byte[4];
            _rng.NextBytes(bytes);
            var id = Math.Abs(BitConverter.ToInt32(bytes, 0));
            return id == 0 ? 1 : id;
        }
    }
}
