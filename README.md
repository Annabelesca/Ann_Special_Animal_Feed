# Ann's Special Animal Feed

A RimWorld mod (1.6 and 1.7) that adds special kibbles for animals, crafted at the butcher table from raw meat and plants (same ingredients as vanilla kibble, but about 50% more expensive).

| Kibble | Effect (lasts 1-2 days after eating) |
|---|---|
| **Fattening Kibble** | More meat when butchered (x1.25), slower movement (x0.9). Also affects humans. |
| **Trusting Kibble** | Halves the animal's wildness, which raises the taming chance and also the training chance. |
| **Yield Kibble** | Milk, wool and eggs are produced faster (x2 by default). Needs the compiled C# assembly. |
| **Scrap Kibble** | No effect. Cheap kibble made mostly from leftover meat (human and insect meat by default) with a pinch of plants: more rations per craft, but each ration is less nutritious (0.04 vs 0.05). |
| **Warfare Kibble** | Melee damage x1.25, but wildness x1.25 too (harder to tame and train). More expensive than the others. Also affects humans. |

Recipes come in two sizes: normal (20 rations) and bulk (100 rations).

## Translations

Included: English (default), Spanish (Spain) and Spanish (Latin America). Translations live in `Languages/` and only affect displayed text, so they are safe to add or update at any time. Contributions for other languages are welcome.

## Taming priority

Trusting Kibble has `optimalityOffsetFeedingAnimals` set to **200** (the others use 100), so handlers prefer it over vanilla kibble when taming. Side effect: hungry animals in the colony also prefer it over other food.

The mod *Assign Animal Food* adds food policies for animals (including a taming food slot) and could be used for finer control. It is not required, and its support for 1.7 is unconfirmed.

## Building the C# part (Yield Kibble)

1. Open `Source/SpecialAnimalFeed/SpecialAnimalFeed.csproj` and set `RimWorldManaged` to your game's `Managed` folder, or pass it on the command line.
2. Run `dotnet build -c Release` in `Source/SpecialAnimalFeed`.
3. The DLL is written to `Assemblies/SpecialAnimalFeed.dll`.

The boost multiplier can be changed in `Defs/HediffDef/Yield.xml`.
