using ITKamianets.Engine.Street.EditorTools;
using UnityEditor;
using UnityEngine;

namespace ITKamianets.Engine.People.EditorTools
{
	/// <summary>Builds the one person that everybody is a copy of.</summary>
	public static class PersonBuilder
	{
		/// <summary>Makes <c>Person.prefab</c> in the folder of the generated shapes.</summary>
		/// <param name="work">The colour of the apron and the cap; <see cref="PersonView.Wear"/> changes it for each role.</param>
		public static PersonView Build(Color work)
		{
			var root = new GameObject("Person");
			var view = root.AddComponent<PersonView>();
			view.Body = ShapeKit.Group(root.transform, "Body");
			var top = PeopleColours.Tops[0];
			var skin = PeopleColours.Skin[0];
			var hair = PeopleColours.Hair[0];
			var trousers = PeopleColours.Trousers[0];

			var torso = ShapeKit.Soft(view.Body, "Torso", new Vector3(0f, 0.86f, 0f), new Vector3(0.46f, 0.56f, 0.3f), top, 0.13f);
			view.Head = ShapeKit.Group(view.Body, "Head", new Vector3(0f, 1.36f, 0f));
			var face = ShapeKit.Ball(view.Head, "Face", Vector3.zero, new Vector3(0.4f, 0.42f, 0.4f), skin);
			var crown = ShapeKit.Ball(view.Head, "Hair", new Vector3(0f, 0.06f, -0.035f), new Vector3(0.44f, 0.42f, 0.42f), hair);
			var bun = ShapeKit.Ball(view.Head, "Bun", new Vector3(0f, 0.12f, -0.22f), Vector3.one * 0.17f, hair);
			foreach (var x in new[] { -0.075f, 0.075f }) ShapeKit.Ball(view.Head, "Eye", new Vector3(x, -0.01f, 0.187f), new Vector3(0.045f, 0.06f, 0.03f), PeopleColours.Dark);
			var nose = ShapeKit.Ball(view.Head, "Nose", new Vector3(0f, -0.05f, 0.205f), Vector3.one * 0.06f, skin);

			view.Cap = ShapeKit.Group(view.Head, "Cap").gameObject;
			var capTop = ShapeKit.Ball(view.Cap.transform, "Top", new Vector3(0f, 0.13f, -0.01f), new Vector3(0.46f, 0.3f, 0.46f), work);
			var peak = ShapeKit.Soft(view.Cap.transform, "Peak", new Vector3(0f, 0.13f, 0.24f), new Vector3(0.3f, 0.035f, 0.18f), work, 0.015f);

			view.Apron = ShapeKit.Group(view.Body, "Apron").gameObject;
			var bib = ShapeKit.Soft(view.Apron.transform, "Bib", new Vector3(0f, 0.86f, 0.14f), new Vector3(0.32f, 0.46f, 0.05f), work, 0.02f);
			var skirt = ShapeKit.Soft(view.Apron.transform, "Skirt", new Vector3(0f, 0.56f, 0.13f), new Vector3(0.42f, 0.3f, 0.06f), work, 0.025f);

			view.LeftLeg = Limb(view.Body, "LeftLeg", new Vector3(-0.115f, 0.62f, 0f), 0.52f, 0.17f, trousers, out var leftLeg);
			view.RightLeg = Limb(view.Body, "RightLeg", new Vector3(0.115f, 0.62f, 0f), 0.52f, 0.17f, trousers, out var rightLeg);
			foreach (var leg in new[] { view.LeftLeg, view.RightLeg }) ShapeKit.Soft(leg, "Shoe", new Vector3(0f, -0.57f, 0.04f), new Vector3(0.16f, 0.1f, 0.27f), PeopleColours.Dark, 0.045f);
			view.LeftArm = Limb(view.Body, "LeftArm", new Vector3(-0.29f, 1.06f, 0f), 0.38f, 0.125f, top, out var leftArm);
			view.RightArm = Limb(view.Body, "RightArm", new Vector3(0.29f, 1.06f, 0f), 0.38f, 0.125f, top, out var rightArm);
			var leftHand = ShapeKit.Ball(view.LeftArm, "Hand", new Vector3(0f, -0.42f, 0f), Vector3.one * 0.13f, skin);
			var rightHand = ShapeKit.Ball(view.RightArm, "Hand", new Vector3(0f, -0.42f, 0f), Vector3.one * 0.13f, skin);

			view.Cup = ShapeKit.Group(view.RightArm, "Cup", new Vector3(0f, -0.48f, 0.05f)).gameObject;
			// The arm is held forward, so the cup is turned back to stand upright.
			view.Cup.transform.localRotation = Quaternion.Euler(62f, 0f, 0f);
			ShapeKit.Round(view.Cup.transform, "Paper", new Vector3(0f, 0.04f, 0f), 0.12f, 0.19f, PeopleColours.Shirt);
			ShapeKit.Round(view.Cup.transform, "Band", new Vector3(0f, 0.03f, 0f), 0.127f, 0.07f, work);
			ShapeKit.Round(view.Cup.transform, "Lid", new Vector3(0f, 0.145f, 0f), 0.13f, 0.025f, PeopleColours.Dark);

			view.SkinParts = Renderers(face, nose, leftHand, rightHand);
			view.HairParts = Renderers(crown, bun);
			view.TopParts = Renderers(torso, leftArm, rightArm);
			view.TrouserParts = Renderers(leftLeg, rightLeg);
			view.ApronParts = Renderers(bib, skirt, capTop, peak);

			var prefab = PrefabUtility.SaveAsPrefabAsset(root, ShapeKit.Folder + "/Person.prefab");
			Object.DestroyImmediate(root);
			return prefab.GetComponent<PersonView>();
		}

		static Transform Limb(Transform parent, string name, Vector3 joint, float length, float width, Color colour, out GameObject shape)
		{
			var limb = ShapeKit.Group(parent, name, joint);
			shape = ShapeKit.Soft(limb, "Shape", new Vector3(0f, -length / 2f, 0f), new Vector3(width, length + width * 0.5f, width), colour, width * 0.45f);
			return limb;
		}

		static Renderer[] Renderers(params GameObject[] shapes)
		{
			var list = new Renderer[shapes.Length];
			for (var i = 0; i < shapes.Length; i++) list[i] = shapes[i].GetComponent<Renderer>();
			return list;
		}
	}
}
