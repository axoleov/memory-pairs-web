using System;
using System.Buffers.Binary;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using MemoryPairs.Models;

namespace MemoryPairs.Services;

public sealed class StageGenerator : IStageGenerator
{
	private sealed class ReplayRandom(int stage, CardTheme theme) : RandomNumberGenerator
	{
		private readonly byte[] key = SHA256.HashData(Encoding.UTF8.GetBytes(FormattableString.Invariant($"Meadow-v1/{stage}/{(int)theme}")));

		private ulong counter;

		public override void GetBytes(byte[] data)
		{
			GetBytes(data.AsSpan());
		}

		public override void GetBytes(Span<byte> data)
		{
			Span<byte> span = stackalloc byte[8];
			while (!data.IsEmpty)
			{
				BinaryPrimitives.WriteUInt64BigEndian(span, counter++);
				byte[] array = HMACSHA256.HashData(key, span);
				int num = Math.Min(data.Length, array.Length);
				array.AsSpan(0, num).CopyTo(data);
				data = data.Slice(num);
			}
		}
	}

	public static int Pairs(int stage)
	{
		return Math.Min(18, 1 + Math.Min(17, stage));
	}

	public static int Columns(int pairs)
	{
		return (int)Math.Ceiling(Math.Sqrt(2 * pairs));
	}

	public static bool Bonus(int stage)
	{
		return stage % 5 == 0;
	}

	public static int PeekDuration(int stage)
	{
		return Math.Max(600, 3000 - Math.Min(stage - 1, 60) * 40);
	}

	public Round Create(int stage, CardTheme theme)
	{
		ArgumentOutOfRangeException.ThrowIfLessThan(stage, 1, "stage");
		ReplayRandom rng = new ReplayRandom(stage, theme);
		try
		{
			int count = Pairs(stage);
			int count2 = Math.Min(7, 1 + Math.Max(0, stage - 17) / 2 + (Bonus(stage) ? 1 : 0));
			string[][] groups = Enumerable.Range(0, count2).Select((int i) =>
			{
				string[] array3 = Catalog.Faces((CardTheme)((int)(theme + i) % 7));
				Shuffle(array3, rng);
				return array3;
			}).ToArray();
			string[] array = Enumerable.Range(0, 18).SelectMany((int i) => groups.Select((string[] group) => group[i])).Distinct()
				.Take(count)
				.ToArray();
			int num = Math.Min(4, Math.Max(0, stage - 18) / 4);
			if (num > 0)
			{
				array = Catalog.Faces(theme).TakeLast(num + 1).Concat(array)
					.Distinct()
					.Take(count)
					.ToArray();
			}
			string[] array2 = array.Concat(array).ToArray();
			Shuffle(array2, rng);
			Round round = new Round();
			round.Stage = stage;
			round.Theme = theme;
			round.Deck = array2;
			round.Matched = new bool[array2.Length];
			round.Peek = true;
			round.RevealMs = PeekDuration(stage);
			return round;
		}
		finally
		{
			if (rng != null)
			{
				((IDisposable)rng).Dispose();
			}
		}
	}

	public static void Shuffle<T>(T[] values, RandomNumberGenerator? stream = null)
	{
		Span<byte> span = stackalloc byte[4];
		for (int num = values.Length - 1; num > 0; num--)
		{
			int num2;
			if (stream == null)
			{
				num2 = RandomNumberGenerator.GetInt32(num + 1);
			}
			else
			{
				uint num3 = (uint)(num + 1);
				uint num4 = (0 - num3) % num3;
				uint num5;
				do
				{
					stream.GetBytes(span);
					num5 = BinaryPrimitives.ReadUInt32LittleEndian(span);
				}
				while (num5 < num4);
				num2 = (int)(num5 % num3);
			}
			int num6 = num;
			int num7 = num2;
			T val = values[num2];
			T val2 = values[num];
			values[num6] = val;
			values[num7] = val2;
		}
	}
}
