using Archipelago.MultiClient.Net.Helpers;

namespace Freedom_Planet_2_Archipelago.Patchers
{
    internal class FPStagePatcher
    {
        public static Dictionary<GameObject, Vector2> ItemBoxFallbackPositions = [];

        /// <summary>
        /// Resets the player character ID to undo a swap trap.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(FPStage), "Start")]
        static void ResetCharacter()
        {
            // Only do this if we're not using a random character.
            if (!Plugin.usingRandomCharacter)
                FPSaveManager.character = (FPCharacterID)MenuConnection.characters.ElementAt(MenuConnection.characterIndex).Value;
        }

        /// <summary>
        /// Checks any active Spam Traps and enables their script if they've somehow become disabled. Bit of a hack but seems to work.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(FPStage), "Start")]
        static void SpamTrapDeactivationFixHack()
        {
            // Find any active Spam Traps.
            GameObject[] spamTraps = [.. UnityEngine.Object.FindObjectsOfType<GameObject>().Where(x => x.name.StartsWith("SpamTrap"))];

            // Loop through each Spam Trap object.
            foreach (GameObject spamTrap in spamTraps)
            {
                // Get this Spam Trap's script.
                SpamTrap trapComponent = spamTrap.GetComponent<SpamTrap>();

                // Check that the script actually exists on the object.
                if (trapComponent != null)
                {
                    // Check if the script is disabled and try to enable it.
                    if (!trapComponent.enabled)
                    {
                        Plugin.consoleLog.LogDebug("Found a stuck Spam Trap, attempting to reactivate it.");
                        trapComponent.enabled = true;
                    }
                }

                // If the script doesn't exist, destroy the object.
                else
                    GameObject.Destroy(spamTrap);
            }
        }

        /// <summary>
        /// Handles setting up remote players.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(FPStage), "Start")]
        static void RemotePlayers()
        {
            // If we aren't connected or have remote players, then don't run this function.
            if (Plugin.session == null)
                return;
            if (Plugin.session.ConnectionInfo.Slot == -1)
                return;

            // Set up our entry in the remote players data storage.
            Plugin.ourRemotePlayer = new()
            {
                { "Player", Plugin.session.ConnectionInfo.Slot },
                { "Scene", SceneManager.GetActiveScene().name },
                { "Character", Helpers.GetPlayer() },
                { "PositionX", -240f },
                { "PositionY", 240f },
                { "Animation", "Idle" },
                { "Facing", 1 }
            };

            // If the remote players config option is disabled, then stop here.
            if (!Plugin.configRemotePlayers.Value)
                return;

            // Set the flag to update our data on the server.
            Plugin.updatedRemotePlayer = true;

            // Loop through each player in this multiworld.
            foreach (PlayerInfo? player in Plugin.session.Players.AllPlayers)
            {
                // Ignore this player if they're us.
                if (player.Slot == Plugin.session.ConnectionInfo.Slot)
                    continue;

                // Check that this player is a Freedom Planet 2 player like us.
                if (player.Game == "Freedom Planet 2")
                {
                    // Instantiate the RemotePlayer prefab from the AssetBundle and set its name to FP2_PlayerSlot and the player's slot number.
                    GameObject remotePlayer = GameObject.Instantiate(Plugin.apAssetBundle.LoadAsset<GameObject>("RemotePlayer"));
                    remotePlayer.name = $"FP2_PlayerSlot{player.Slot}";

                    // Set the text above the player's head to the player's name.
                    remotePlayer.transform.GetChild(1).GetComponent<TextMesh>().text = player.Name;

                    // Add the RemotePlayer script.
                    remotePlayer.AddComponent<RemotePlayer>().position = new(-240, 240);
                }
            }
        }

        /// <summary>
        /// Adds extra objects to make a few problematic chests obtainable.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(FPStage), "Start")]
        private static void AddExtraObjects()
        {
            // Check that we actually have slot data to reference, as this function can get called before we connect.
            if (Plugin.slotData == null)
                return;

            // Only do this set if we're actually using chest locations.
            if ((long)Plugin.slotData["chests"] != 0)
            {
                switch (SceneManager.GetActiveScene().name)
                {
                    // If we're in Globe Opera 1, then clone one of the Lantern Platforms to make reaching Chest 4 possible.
                    case "GlobeOpera1":
                        var goPlatform = GameObject.Instantiate(UnityEngine.GameObject.Find("GO_LanternPlatform (17)"), new(32048, -720, 0), Quaternion.identity);
                        goPlatform.name = "Chest Platform";
                        break;

                    // If we're in Sky Bridge, then add a few Springs to make reaching one of the Chests and a couple of Crystal Item Boxes possible.
                    case "SkyBridge":
                        var sbVerticalSpring = GameObject.Instantiate(UnityEngine.GameObject.Find("High Spring Up"), new(7216, -5632, 0), Quaternion.identity);
                        sbVerticalSpring.GetComponent<Spring>().springStrength = 30;
                        var sbChestSpring = GameObject.Instantiate(Plugin.apAssetBundle.LoadAsset<GameObject>("SpringTrap"), new(6784, -4624, 0), Quaternion.identity);
                        sbChestSpring.GetComponent<Spring>().direction = FPDirection.FACING_LEFT;
                        sbChestSpring.GetComponent<Spring>().springStrength = 21;
                        sbChestSpring.transform.localScale = new(-1, 1, 1);
                        break;

                    // If we're in Nalao Lake, then clone one of the Rising Bubbles to make reaching Chest 3 possible with the help of the Super Feather potion.
                    case "NalaoLake":
                        var nlBubble = GameObject.Instantiate(UnityEngine.GameObject.Find("NL_RisingBubble (12)"), new(20600, -984, 0), Quaternion.identity);
                        nlBubble.name = "Chest Bubble";
                        break;

                    // If we're in Inversion Dynamo, then clone a block a few times to make the last chest less of a bitch.
                    case "Bakunawa3":
                        var idSyntaxBlock = UnityEngine.GameObject.Find("SyntaxSaga (248)");
                        GameObject.Instantiate(idSyntaxBlock, new(76944, -1168, 0), Quaternion.identity);
                        GameObject.Instantiate(idSyntaxBlock, new(77008, -1168, 0), Quaternion.identity);
                        GameObject.Instantiate(idSyntaxBlock, new(77072, -1168, 0), Quaternion.identity);
                        GameObject.Instantiate(idSyntaxBlock, new(77136, -1168, 0), Quaternion.identity);
                        GameObject.Instantiate(idSyntaxBlock, new(77200, -1168, 0), Quaternion.identity);
                        GameObject.Instantiate(idSyntaxBlock, new(77264, -1168, 0), Quaternion.identity);
                        break;
                }
            }

            // Only do this set if we're actually using item box locations.
            if ((long)Plugin.slotData["item_boxes"] != 0)
            {
                switch (SceneManager.GetActiveScene().name)
                {
                    // If we're in Robot Graveyard, then clone a Spring to make reaching the Metal Shield box not be a pain in the ass and a ledge to make reaching a Crystal Box possible.
                    case "RobotGraveyard":
                        var rgSpring = GameObject.Instantiate(UnityEngine.GameObject.Find("High Spring Up (3)"), new(3494, -5414, 0), Quaternion.identity);
                        rgSpring.name = "Shield Box Spring";
                        rgSpring.GetComponent<Spring>().springStrength = 30;

                        var rgLedge = GameObject.Instantiate(UnityEngine.GameObject.Find("RG Junk Ledge (3)"), new(20062, -1404, 0), Quaternion.identity);
                        rgLedge.name = "Crystal Box Ledge";
                        break;

                    // If we're in Sky Bridge, then clone a Spring to aid in reaching a Shield Box near the start and add one to reach the two Crystal Boxes atop the double loop.
                    case "SkyBridge":
                        var sbShieldSpring = GameObject.Instantiate(UnityEngine.GameObject.Find("High Spring Up (1)"), new(4784, -8832, 0), Quaternion.identity);
                        sbShieldSpring.name = "Shield Box Spring";

                        // This spring is already created by the Chests option, so don't create it if we have that option on.
                        if ((long)Plugin.slotData["chests"] == 0)
                        {
                            var verticalSpring = GameObject.Instantiate(UnityEngine.GameObject.Find("High Spring Up"), new(7216, -5632, 0), Quaternion.identity);
                            verticalSpring.GetComponent<Spring>().springStrength = 30;
                        }
                        var sbCrystalsSpring = GameObject.Instantiate(Plugin.apAssetBundle.LoadAsset<GameObject>("SpringTrap"), new(7040, -4624, 0), Quaternion.identity);
                        sbCrystalsSpring.GetComponent<Spring>().springStrength = 30;
                        break;

                    // If we're in Magma Starscape, then clone a Spring to aid in reaching the Crystal Boxes above the spawn.
                    case "MagmaStarscape":
                        var msSpring = GameObject.Instantiate(UnityEngine.GameObject.Find("Low Spring Diagonal (2)"), new(3264, -20688, 0), Quaternion.identity);
                        msSpring.name = "Crystal Boxes Spring";
                        msSpring.GetComponent<Spring>().springStrength = 16;
                        break;
                }
            }
        }

        /// <summary>
        /// Changes the moon sprite in Merga's battle depending on the other games in the multiworld.
        /// </summary>
        [HarmonyPrefix]
        [HarmonyPatch(typeof(FPStage), "Start")]
        private static void MoonEasterEgg()
        {
            // Check if we're in Merga's boss map.
            if (SceneManager.GetActiveScene().name == "Bakunawa4Boss")
            {
                // Set up a list of graphic names.
                List<string> moonGraphics = [];

                // Loop through each player in the multiworld and add their moon graphic if the file exists.
                foreach (Archipelago.MultiClient.Net.Helpers.PlayerInfo player in Plugin.session.Players.AllPlayers)
                    if (File.Exists($@"{Paths.GameRootPath}\mod_overrides\Archipelago\Sprites\{player.Game.Replace('\"', '_')}\merga_moon.png") && !moonGraphics.Contains($@"{Paths.GameRootPath}\mod_overrides\Archipelago\Sprites\{player.Game.Replace('\"', '_')}\shattered_moon.png"))
                        moonGraphics.Add($@"{Paths.GameRootPath}\mod_overrides\Archipelago\Sprites\{player.Game.Replace('\"', '_')}\merga_moon.png");

                // Abort if we haven't gotten any moon graphics.
                if (moonGraphics.Count == 0)
                    return; 

                // Pick and create a sprite out of a graphic.
                Texture2D texture = new(230, 230) { filterMode = FilterMode.Trilinear };
                texture.LoadImage(File.ReadAllBytes(moonGraphics[Plugin.rng.Next(moonGraphics.Count)]));
                Sprite moonGraphic = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), 1);

                // Edit all four moon objects.
                MoonEdit(UnityEngine.GameObject.Find("Moon"));
                MoonEdit(UnityEngine.GameObject.Find("Moon Overlay"));
                MoonEdit(UnityEngine.GameObject.Find("Moon_Cutscene"));
                MoonEdit(UnityEngine.GameObject.Find("Moon_Start"));

                void MoonEdit(GameObject moon)
                {
                    if (moon != null)
                    {
                        moon.GetComponent<SpriteRenderer>().sprite = moonGraphic;
                        moon.transform.position = new(320, -48, moon.transform.position.z);
                    }
                }
            }
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(FPStage), "Start")]
        private static void ClearItemBoxSanityFallback() => ItemBoxFallbackPositions.Clear();

        [HarmonyPrefix]
        [HarmonyPatch(typeof(FPStage), "UpdateMenuInput")]
        private static bool BlockMenuInputOnWordle()
        {
            if (Plugin.WordleTrap)
                return false;

            return true;
        }
    }
}
