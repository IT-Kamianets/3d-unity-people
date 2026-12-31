# AI.md: 3d-unity-people (for coding agents)

`com.itkamianets.3d-unity-people`: assemblies `ITKamianets.Engine.People` (runtime) and `ITKamianets.Engine.People.Editor` (namespace `ITKamianets.Engine.People.EditorTools`). Unity 6000.7.

| File | Public API |
| --- | --- |
| `Runtime/PersonView.cs` | `PersonView`: `Dress`, `Wear`, `Walk`, `Place`, `Face`, `Sit`, `Hide`, static `All` |
| `Runtime/PeopleColours.cs` | `PeopleColours`: skin, hair, clothes, `Paint` |
| `Editor/PersonBuilder.cs` | `PersonBuilder.Build(work)` returns the saved prefab |

## Usage rules

- The view never decides anything: the business says what somebody does, the view shows it.
- Call `ShapeKit.Begin()` before `PersonBuilder.Build`, and build the scene in the same run.
- Take people from a pool: `Hide` and `SetActive(false)` are cheaper than new ones.

## Traps

- A person walks straight from point to point: give the corners and both ends of a stair as points.
- `Sit` needs the height of the floor under the seat, or the person stands up on floor 0.
- `Paint` makes one material for each colour and shares it. Do not change the material of a part in place.
