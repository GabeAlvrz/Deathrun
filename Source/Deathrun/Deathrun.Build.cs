// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Deathrun : ModuleRules
{
	public Deathrun(ReadOnlyTargetRules Target) : base(Target)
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
			"Deathrun",
			"Deathrun/Variant_Platforming",
			"Deathrun/Variant_Platforming/Animation",
			"Deathrun/Variant_Combat",
			"Deathrun/Variant_Combat/AI",
			"Deathrun/Variant_Combat/Animation",
			"Deathrun/Variant_Combat/Gameplay",
			"Deathrun/Variant_Combat/Interfaces",
			"Deathrun/Variant_Combat/UI",
			"Deathrun/Variant_SideScrolling",
			"Deathrun/Variant_SideScrolling/AI",
			"Deathrun/Variant_SideScrolling/Gameplay",
			"Deathrun/Variant_SideScrolling/Interfaces",
			"Deathrun/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
