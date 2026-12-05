// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class NPCCombatSimulation : ModuleRules
{
	public NPCCombatSimulation(ReadOnlyTargetRules Target) : base(Target)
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
			"NPCCombatSimulation",
			"NPCCombatSimulation/Variant_Platforming",
			"NPCCombatSimulation/Variant_Platforming/Animation",
			"NPCCombatSimulation/Variant_Combat",
			"NPCCombatSimulation/Variant_Combat/AI",
			"NPCCombatSimulation/Variant_Combat/Animation",
			"NPCCombatSimulation/Variant_Combat/Gameplay",
			"NPCCombatSimulation/Variant_Combat/Interfaces",
			"NPCCombatSimulation/Variant_Combat/UI",
			"NPCCombatSimulation/Variant_SideScrolling",
			"NPCCombatSimulation/Variant_SideScrolling/AI",
			"NPCCombatSimulation/Variant_SideScrolling/Gameplay",
			"NPCCombatSimulation/Variant_SideScrolling/Interfaces",
			"NPCCombatSimulation/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
