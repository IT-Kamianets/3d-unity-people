using NUnit.Framework;
using UnityEngine;

namespace ITKamianets.Engine.People.Tests
{
	public sealed class PeopleTests
	{
		[Test]
		public void Paint_IsShared()
		{
			var basis = new Material(Shader.Find("Hidden/InternalErrorShader"));
			try
			{
				var first = PeopleColours.Paint(basis, Color.magenta);
				Assert.AreSame(first, PeopleColours.Paint(basis, Color.magenta));
				Assert.AreNotSame(first, PeopleColours.Paint(basis, Color.cyan));
			}
			finally { Object.DestroyImmediate(basis); }
		}

		[Test]
		public void Place_TurnsAtOnce()
		{
			var who = new GameObject("Person").AddComponent<PersonView>();
			try
			{
				who.Place(new Vector3(1f, 3.2f, 2f), 90f);
				Assert.AreEqual(3.2f, who.transform.position.y, 0.001f);
				Assert.AreEqual(90f, who.transform.eulerAngles.y, 0.01f);
				Assert.IsFalse(who.Moving);
			}
			finally { Object.DestroyImmediate(who.gameObject); }
		}
	}
}
