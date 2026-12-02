using System.Reflection;

namespace Freedom_Planet_2_Archipelago.Patchers
{
    internal class MenuSettingsPatcher
    {
        // Prefab of the Archipelago Settings menu.
        public static GameObject apMenu;

        // Reference to the Wait For Menu state, as its private.
        private static readonly MethodInfo SettingsWaitForMenu = typeof(MenuSettings).GetMethod("State_WaitForMenu", BindingFlags.NonPublic | BindingFlags.Instance);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(MenuSettings), "State_Main")]
        static void APSettingsButton(MenuSettings __instance, ref float ___genericTimer, ref int ___menuSelection, ref GameObject ___targetMenu)
        {
            // Only do this on the menu we've added the settings button to.
            if (__instance.menuOptions.Length < 6)
                return;

            // Check that the menu's input delay is done.
            if (___genericTimer <= 0f)
            {
                // Check that we're selecting the AP Settings button and that the prefab has actually been loaded.
                if (FPStage.menuInput.confirm && ___menuSelection == 4 && apMenu != null)
                {
                    // Create the AP Settings menu and add the script to it, setting the source menu to the MenuSettings that spawned it.
                    GameObject apMenuObject = UnityEngine.Object.Instantiate(apMenu);
                    MenuArchipelago menuAP = apMenuObject.AddComponent<MenuArchipelago>();
                    menuAP.sourceMenu = __instance;
                    
                    // Set the MenuSettings' target to the AP Settings object, play the sound, swap into the WaitForMenu state and move out of the way.
                    ___targetMenu = menuAP.gameObject;
                    FPAudio.PlayMenuSfx(2);
                    __instance.state = (FPObjectState)Delegate.CreateDelegate(typeof(FPObjectState), __instance, SettingsWaitForMenu);
                    __instance.transform.localPosition = new Vector3(0f, -9999f, 0f);
                }
            }
        }
    }
}
