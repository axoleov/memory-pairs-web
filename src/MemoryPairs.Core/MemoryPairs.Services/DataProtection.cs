using System;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using MemoryPairs.Models;

namespace MemoryPairs.Services;

public static class DataProtection
{
	public const int BackupLimit = 4194304;

	public static byte[] Sign(byte[] data, byte[] key)
	{
		return HMACSHA256.HashData(key, data);
	}

	public static bool Authentic(byte[] data, byte[] tag, byte[] key)
	{
		return CryptographicOperations.FixedTimeEquals(Sign(data, key), tag);
	}

	public static byte[] Export(Meadow meadow, string phrase)
	{
		int length = phrase.Length;
		DataRules.Check(length >= 10 && length <= 128);
		byte[] array = JsonSerializer.SerializeToUtf8Bytes(meadow, MeadowJson.Default.Meadow);
		byte[] bytes = RandomNumberGenerator.GetBytes(16);
		byte[] bytes2 = RandomNumberGenerator.GetBytes(12);
		byte[] array2 = new byte[16];
		byte[] array3 = new byte[array.Length];
		byte[] array4 = Rfc2898DeriveBytes.Pbkdf2(phrase, bytes, 600000, HashAlgorithmName.SHA256, 32);
		try
		{
			using AesGcm aesGcm = new AesGcm(array4, 16);
			aesGcm.Encrypt(bytes2, array, array3, array2);
		}
		finally
		{
			CryptographicOperations.ZeroMemory(array4);
			CryptographicOperations.ZeroMemory(array);
		}
		Backup value = new Backup(1, Convert.ToBase64String(bytes), Convert.ToBase64String(bytes2), Convert.ToBase64String(array2), Convert.ToBase64String(array3));
		byte[] array5 = JsonSerializer.SerializeToUtf8Bytes(value, MeadowJson.Default.Backup);
		DataRules.Check(array5.Length <= 4194304);
		return array5;
	}

	public static Meadow Import(byte[] bytes, string phrase)
	{
		int num = bytes.Length;
		int valid;
		if (num > 0 && num <= 4194304)
		{
			num = phrase.Length;
			valid = ((num >= 10 && num <= 128) ? 1 : 0);
		}
		else
		{
			valid = 0;
		}
		DataRules.Check((byte)valid != 0);
		Backup backup = JsonSerializer.Deserialize(bytes, MeadowJson.Default.Backup) ?? throw new InvalidDataException();
		int valid2;
		if (backup.Version == 1)
		{
			string salt = backup.Salt;
			if (salt != null && salt.Length == 24)
			{
				string nonce = backup.Nonce;
				if (nonce != null && nonce.Length == 16)
				{
					string tag = backup.Tag;
					if (tag != null && tag.Length == 24)
					{
						valid2 = ((backup.Data != null) ? 1 : 0);
						goto IL_00b7;
					}
				}
			}
		}
		valid2 = 0;
		goto IL_00b7;
		IL_00b7:
		DataRules.Check((byte)valid2 != 0);
		byte[] array = Convert.FromBase64String(backup.Salt);
		byte[] array2 = Convert.FromBase64String(backup.Nonce);
		byte[] array3 = Convert.FromBase64String(backup.Tag);
		byte[] array4 = Convert.FromBase64String(backup.Data);
		DataRules.Check(array.Length == 16 && array2.Length == 12 && array3.Length == 16);
		byte[] array5 = new byte[array4.Length];
		byte[] array6 = Rfc2898DeriveBytes.Pbkdf2(phrase, array, 600000, HashAlgorithmName.SHA256, 32);
		try
		{
			using AesGcm aesGcm = new AesGcm(array6, 16);
			aesGcm.Decrypt(array2, array4, array3, array5);
			return DataRules.Read(array5);
		}
		finally
		{
			CryptographicOperations.ZeroMemory(array6);
			CryptographicOperations.ZeroMemory(array5);
		}
	}
}
