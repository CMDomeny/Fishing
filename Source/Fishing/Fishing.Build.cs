// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Fishing : ModuleRules
{
	public Fishing(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"Fishing",
			"Fishing/Variant_Platforming",
			"Fishing/Variant_Platforming/Animation",
			"Fishing/Variant_Combat",
			"Fishing/Variant_Combat/AI",
			"Fishing/Variant_Combat/Animation",
			"Fishing/Variant_Combat/Gameplay",
			"Fishing/Variant_Combat/Interfaces",
			"Fishing/Variant_Combat/UI",
			"Fishing/Variant_SideScrolling",
			"Fishing/Variant_SideScrolling/AI",
			"Fishing/Variant_SideScrolling/Gameplay",
			"Fishing/Variant_SideScrolling/Interfaces",
			"Fishing/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
