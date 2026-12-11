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
        static void LocationsButton(MenuWorldMapConfirm __instance)
        {
            // Don't bother spawning the prompt if we're going into Weapon's Core (or Merga if the goal is set to her).
            if (__instance.selectedStageID == 30) return;
            if (__instance.selectedStageID == 29 && ((long)Plugin.slotData["goal"] == 0)) return;

            // Find the Classic Mode menu.
            GameObject classicMenu = UnityEngine.GameObject.Find("ClassicMenu");
            if (classicMenu != null)
            {
                // Find the menu's header object.
                Transform classicHeader = classicMenu.transform.GetChild(0);
                if (classicHeader != null)
                {
                    // Find the Shop Button and Label from the header.
                    Transform classicGuardButton = classicHeader.transform.GetChild(5);
                    Transform classicMenuLabel = classicHeader.transform.GetChild(6);

                    // Duplicate the button and label, moving them into place and parenting them to this menu. Also set the text on the label.
                    if (classicGuardButton != null)
                    {
                        var dupe = GameObject.Instantiate(classicGuardButton);
                        dupe.transform.position = new(464, -688, -4);
                        dupe.transform.parent = __instance.transform;
                    }
                    if (classicMenuLabel != null)
                    {
                        Transform dupe = GameObject.Instantiate(classicMenuLabel);
                        dupe.transform.position = new(496, -688, -4);
                        dupe.transform.parent = __instance.transform;
                        dupe.GetComponent<TextMesh>().text = "Locations";
                    }
                }
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(MenuWorldMapConfirm), "State_Main")]
        static void SpawnTrackerPanel(MenuWorldMapConfirm __instance)
        {
            // Don't bother spawning the prompt if we're going into Weapon's Core (or Merga if the goal is set to her).
            if (__instance.selectedStageID == 30) return;
            if (__instance.selectedStageID == 29 && ((long)Plugin.slotData["goal"] == 0)) return;

            // Create the tracker menu when the guard button is pressed.
            if (FPStage.menuInput.guardPress)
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
