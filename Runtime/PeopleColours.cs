using System.Collections.Generic;
using UnityEngine;

namespace ITKamianets.Engine.People
{
	/// <summary>How people can look.</summary>
	public static class PeopleColours
	{
		public static readonly Color[] Skin = { Hex(0xF3CDAE), Hex(0xE2AE86), Hex(0xC68A60), Hex(0x8C5A3C) };
		public static readonly Color[] Hair = { Hex(0x3A2A22), Hex(0x6B4328), Hex(0xB98343), Hex(0x24242B), Hex(0x9A4B2C) };
		public static readonly Color[] Tops = { Hex(0xC9673F), Hex(0x5E7F9E), Hex(0xE8B7A0), Hex(0x8FA678), Hex(0xD9A441), Hex(0x8A5A78), Hex(0xE9E0CF) };
		public static readonly Color[] Trousers = { Hex(0x36465C), Hex(0x4A4440), Hex(0x7B6A56) };
		public static readonly Color Shirt = Hex(0xFFF8EC);
		public static readonly Color Dark = Hex(0x2B2A2E);

		// One shared material per colour, so a crowd in seven shirts is still drawn in a few batches.
		static readonly Dictionary<Color, Material> Paints = new Dictionary<Color, Material>();

		/// <summary>A copy of <paramref name="basis"/> in one colour, made once and shared.</summary>
		public static Material Paint(Material basis, Color colour)
		{
			if (Paints.TryGetValue(colour, out var paint) && paint != null) return paint;
			paint = new Material(basis) { color = colour };
			paint.SetColor("_BaseColor", colour);
			Paints[colour] = paint;
			return paint;
		}

		static Color Hex(int rgb) => new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);
	}
}
