# 3d-unity-people

The people of a simulator: one light prefab of soft shapes, painted in many looks. They know nothing about the business.

### Install

In Unity open Window > Package Manager > + > Add package from git URL and enter the URL with the version tag:

```text
https://github.com/IT-Kamianets/3d-unity-people.git#v<version>
```

or add it to `Packages/manifest.json` of the game (pin a tag, never a branch):

```json
{
  "dependencies": {
    "com.itkamianets.3d-unity-people": "https://github.com/IT-Kamianets/3d-unity-people.git#v0.1.0"
  }
}
```

The versions are listed on the [releases page](https://github.com/IT-Kamianets/3d-unity-people/releases) with their changelog. Unity needs 6000.7 or newer.

### Logic

- `PersonView`: `Walk` along points (also on stairs and other floors), `Sit`, `Place`, `Face`, and switches for what the hands do (`Working`, `Pointing`, `Texting`, `Carrying`, `Tired`). Nobody stands like a statue.
- `Dress(material, number, staff, apron)`: a look from a number, so the same person looks the same tomorrow.
- `PersonBuilder` (editor): makes the prefab with the shapes of `3d-unity-street`.

### Status

Used by Coffee Shop Business Simulator.
