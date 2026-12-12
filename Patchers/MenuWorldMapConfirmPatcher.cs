using BepInEx.Bootstrap;
using System.Reflection;

namespace Freedom_Planet_2_Archipelago.Patchers
{
    internal class MenuWorldMapConfirmPatcher
    {
        // Reference to the Wait For Menu state, as its private.
        private static readonly MethodInfo SettingsWaitForMenu = typeof(MenuWorldMapConfirm).GetMethod("State_WaitForMenu", BindingFlags.NonPublic | BindingFlags.Instance);

        /// <summary>
        /// Forces the Battlesphere to go to the Arena Menu.
        /// </summary>
        [HarmonyPrefix]
        [HarmonyPatch(typeof(MenuWorldMapConfirm), "Start")]
        static void RedirectArena(MenuWorldMapConfirm __instance) => __instance.arenaSceneClassicIncomplete = __instance.arenaSceneClassic;

        /// <summary>
        /// Enables the extra item boxes if we have those slots unlocked.
        /// </summary>
        [HarmonyPrefix]
        [HarmonyPatch(typeof(MenuWorldMapConfirm), "Start")]
        static void ExpandItemDisplay(MenuWorldMapConfirm __instance)
        {
            // Activate the unused Item 3 and 4 boxes if we've unlocked them.
            __instance.pfItemBox[2].SetActive(FPSaveManager.itemSlotExpansionLevel >= 1);
            __instance.pfItemBox[3].SetActive(FPSaveManager.itemSlotExpansionLevel >= 2);

            // If the Potion Seller mod (which this code comes from) isn't installed, then replicate its adjustment of the stage info's position.
            if (!Chainloader.PluginInfos.ContainsKey("com.eps.plugin.fp2.potion-seller"))
            {
                Offset("StageIcon", 22);
                Offset("StageName", 22);
                Offset("HideFromDialog/StageInfo", 22);
                Offset("HideFromDialog/HubInfo", 12);

                void Offset(string name, int offset)
                {
                    Transform transform = __instance.transform.Find(name).transform;
                    Vector3 position = transform.localPosition;
                    position.x = position.x + offset;
                    transform.localPosition = position;
                }
            }
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(MenuWorldMapConfirm), "Start")]
        static void LockLocationsButton(MenuWorldMapConfirm __instance)
        {
            // If the stage ID is somehow less than 1 (Dragon Valley), is 31 (the basic tutorial) or is higher than 32 (Bakunawa Chase) then lock the tracker button.
            if (__instance.selectedStageID < 1 || __instance.selectedStageID == 31 || __instance.selectedStageID > 32)
                __instance.menuOptions[3].locked = true;

            // Also lock the tracker button if we're at our goal stage (either Weapon's Core or Merga).
            if ((__instance.selectedStageID == 30) || (__instance.selectedStageID == 29 && ((long)Plugin.slotData["goal"] == 0)))
                __instance.menuOptions[3].locked = true;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(MenuWorldMapConfirm), "State_Main")]
        static void SpawnTrackerPanel(MenuWorldMapConfirm __instance)
        {
            // If the stage ID is somehow less than 1 (Dragon Valley), is 31 (the basic tutorial) or is higher than 32 (Bakunawa Chase) then don't do anything with the tracker button.
            if (__instance.selectedStageID < 1 || __instance.selectedStageID == 31 || __instance.selectedStageID > 32) return;

            // Also don't do anything with the button if we're going into Weapon's Core (or Merga if the goal is set to her).
            if (__instance.selectedStageID == 30) return;
            if (__instance.selectedStageID == 29 && ((long)Plugin.slotData["goal"] == 0)) return;

            // Create the tracker menu when the button is selected.
            if (__instance.menuSelection == 3 && (FPStage.menuInput.confirm || FPStage.menuInput.cancel))
            {
                GameObject trackerMenu = GameObject.Instantiate(Plugin.apAssetBundle.LoadAsset<GameObject>("MenuArchipelagoLocations"));
                MenuArchipealgoTracker trackerMenuScript = trackerMenu.AddComponent<MenuArchipealgoTracker>();
                trackerMenuScript.sourceMenu = __instance;
                __instance.targetMenu = trackerMenu;
                __instance.state = (FPObjectState)Delegate.CreateDelegate(typeof(FPObjectState), __instance, SettingsWaitForMenu);
                FPAudio.PlayMenuSfx(2);
            }
        }
    }
}
