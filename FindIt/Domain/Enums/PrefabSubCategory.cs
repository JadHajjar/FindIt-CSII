using System;

namespace FindIt.Domain.Enums
{
	public enum PrefabSubCategory
	{
		[CategoryIcon("coui://uil/Standard/StarAll.svg")]
		Any = PrefabCategory.Any,

		[CategoryIcon("coui://uil/Colored/StarFilledSmallIso.svg")]
		Favorite = PrefabCategory.Favorite,

		[Obsolete("Use PrefabCategory", true)]
		Buildings = PrefabCategory.Buildings,
		[CategoryIcon("Media/Game/Icons/ZoneResidential.svg")]
		Buildings_Residential,
		[CategoryIcon("coui://findit/ZoneResidentialMixed.svg")]
		Buildings_Mixed,
		[CategoryIcon("Media/Game/Icons/ZoneCommercial.svg")]
		Buildings_Commercial,
		[CategoryIcon("Media/Game/Icons/ZoneIndustrial.svg")]
		Buildings_Industrial,
		[CategoryIcon("Media/Game/Icons/ZoneOffice.svg")]
		Buildings_Office,
		[CategoryIcon("Media/Game/Icons/ZoneExtractors.svg")]
		Buildings_Specialized,
		[CategoryIcon("coui://uil/Colored/ServiceBuilding.svg")]
		Buildings_Services,
		[CategoryIcon("Media/Game/Icons/ZoneAgricultureArea.svg")]
		Buildings_Miscellaneous,

		[Obsolete("Use PrefabCategory", true)]
		ServiceBuildings = PrefabCategory.ServiceBuildings,
		[CategoryIcon("Media/Game/Icons/Parking.svg")]
		ServiceBuildings_Roads,
		[CategoryIcon("Media/Game/Icons/Electricity.svg")]
		ServiceBuildings_Electricity,
		[CategoryIcon("Media/Game/Icons/Water.svg")]
		ServiceBuildings_Water,
		[CategoryIcon("Media/Game/Icons/Healthcare.svg")]
		ServiceBuildings_Health,
		[CategoryIcon("Media/Game/Icons/Police.svg")]
		ServiceBuildings_Police,
		[CategoryIcon("Media/Game/Icons/FireSafety.svg")]
		ServiceBuildings_Fire,
		[CategoryIcon("Media/Game/Icons/Education.svg")]
		ServiceBuildings_EducationResearch,
		[CategoryIcon("Media/Game/Icons/Communications.svg")]
		ServiceBuildings_Communications,
		[CategoryIcon("Media/Game/Icons/Garbage.svg")]
		ServiceBuildings_Garbage,
		[CategoryIcon("Media/Game/Icons/Transportation.svg")]
		ServiceBuildings_Transportation,
		[CategoryIcon("Media/Game/Icons/Landscaping.svg")]
		ServiceBuildings_Landscaping,
		[CategoryIcon("Media/Game/Icons/ParksAndRecreation.svg")]
		ServiceBuildings_Parks,
		[CategoryIcon("Media/Game/Icons/City.svg")]
		ServiceBuildings_Misc,

		[Obsolete("Use PrefabCategory", true)]
		Networks = PrefabCategory.Networks,
		[CategoryIcon("coui://uil/Colored/Road.svg")]
		Networks_Roads,
		[CategoryIcon("coui://uil/Colored/Highway.svg")]
		Networks_Highways,
		[CategoryIcon("coui://uil/Colored/RailTrack.svg")]
		Networks_Tracks,
		[CategoryIcon("coui://uil/Colored/Bridge.svg")]
		Networks_Bridges,
		[CategoryIcon("coui://uil/Colored/Intersection.svg")]
		Networks_Intersections,
		[CategoryIcon("coui://uil/Colored/PedestrianPath.svg")]
		Networks_Paths,
		[CategoryIcon("coui://uil/Colored/Lanes.svg")]
		Networks_Lanes,
		[CategoryIcon("coui://uil/Colored/BusShelter.svg")]
		Networks_Stops,
		[CategoryIcon("coui://uil/Colored/Pillar.svg")]
		Networks_Pillars,
		[CategoryIcon("Media/Game/Icons/Fences/LowWoodenPicketFence.svg")]
		Networks_Fences,

		[Obsolete("Use PrefabCategory", true)]
		Trees = PrefabCategory.Trees,
		[CategoryIcon("coui://uil/Colored/TreeVanilla.svg")]
		Trees_Trees,
		[CategoryIcon("coui://uil/Colored/Bush.svg")]
		Trees_Shrubs,
		[CategoryIcon("Media/Game/Resources/Stone.svg")]
		Trees_Rocks,
		[CategoryIcon("coui://uil/Colored/FlowerPot.svg")]
		Trees_Props,
		[CategoryIcon("coui://uil/Colored/MarkerSpawner.svg")]
		Trees_Spawners,

		[Obsolete("Use PrefabCategory", true)]
		Props = PrefabCategory.Props,
		[CategoryIcon("coui://uil/Colored/FurnitureIso.svg")]
		Props_Misc,
		[CategoryIcon("Media/Game/Icons/LotTool.svg")]
		Props_Surfaces,
		[CategoryIcon("coui://uil/Colored/PropResidential.svg")]
		Props_Residential,
		[CategoryIcon("coui://uil/Colored/PropCommercial.svg")]
		Props_Commercial,
		[CategoryIcon("coui://uil/Colored/PropIndustrial.svg")]
		Props_Industrial,
		[CategoryIcon("coui://uil/Colored/HealthcareServiceProps.svg")]
		Props_Service,
		[CategoryIcon("coui://uil/Colored/FenceIsometric.svg")]
		Props_Fences,
		[CategoryIcon("coui://uil/Colored/BenchAndParkProps.svg")]
		Props_Park,
		[CategoryIcon("coui://uil/Colored/Decals.svg")]
		Props_Decals,
		[CategoryIcon("coui://uil/Colored/LampProps.svg")]
		Props_Lights,
		[CategoryIcon("coui://uil/Colored/Billboard.svg")]
		Props_Branding,
		[CategoryIcon("Media/Game/Icons/Lighting.svg")]
		Props_Road,

		[Obsolete("Use PrefabCategory", true)]
		Vehicles = PrefabCategory.Vehicles,
		[CategoryIcon("coui://findit/GenericVehicle.svg")]
		Vehicles_Residential,
		[CategoryIcon("Media/Game/Icons/Motorbike.svg")]
		Vehicles_Bikes,
		[CategoryIcon("Media/Game/Icons/DeliveryVan.svg")]
		Vehicles_Industrial,
		[CategoryIcon("coui://findit/PoliceCar.svg")]
		Vehicles_Services,
		[CategoryIcon("Media/Game/Icons/Bus.svg")]
		Vehicles_Bus,
		[CategoryIcon("Media/Game/Icons/Train.svg")]
		Vehicles_Train,
		[CategoryIcon("Media/Game/Icons/Ship.svg")]
		Vehicles_Ship,
		[CategoryIcon("Media/Game/Icons/Airplane.svg")]
		Vehicles_Plane,
		[CategoryIcon("Media/Game/Icons/MiningExcavator.svg")]
		Vehicles_Misc,
	}
}
