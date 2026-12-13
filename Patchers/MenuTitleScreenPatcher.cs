namespace Freedom_Planet_2_Archipelago.Patchers
{
    internal class MenuTitleScreenPatcher
    {
        /// <summary>
        /// Swaps out the main menu call with the connection menu instead.
        /// Also puts the version number for the AP mod on the title screen.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(MenuTitleScreen), "Start")]
        static void ReplaceMainMenu(MenuTitleScreen __instance)
        {
            __instance.nextMenu = Plugin.apAssetBundle.LoadAsset<GameObject>("Connection Menu");
            __instance.nextMenu.AddComponent<MenuConnection>();

            // Clone the game's version number object, renaming and moving it.
            GameObject versionNumber = GameObject.Instantiate(__instance.versionNum.gameObject);
            versionNumber.name = "AP Version";
            versionNumber.transform.position = new(32, -336, -9);

            // Get the text mesh, change its anchoring and have it display the mod's version number, suffixed with a d or r depending on if we're in Debug or Release.
            TextMesh text = versionNumber.GetComponent<TextMesh>();
            text.anchor = TextAnchor.MiddleLeft;
            text.alignment = TextAlignment.Left;
#if DEBUG
            text.text = $"{MyPluginInfo.PLUGIN_VERSION}d";
#else
            text.text = $"{MyPluginInfo.PLUGIN_VERSION}r";
#endif

            // Add the AP Logo to the bottom left just above the version number.
            GameObject apLogo = new("AP Logo");
            apLogo.layer = versionNumber.layer;
            apLogo.AddComponent<SpriteRenderer>().sprite = Plugin.apAssetBundle.LoadAssetWithSubAssets<Sprite>("archipelago")[0];
            apLogo.transform.position = new(68, -308, -9);

            // Parent the version number and logo to the title screen object.
            versionNumber.transform.parent = __instance.transform;
            apLogo.transform.parent = __instance.transform;
        }
    }
}
