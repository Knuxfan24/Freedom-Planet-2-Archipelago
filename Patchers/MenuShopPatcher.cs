using System.Reflection;

namespace Freedom_Planet_2_Archipelago.Patchers
{
    internal class MenuShopPatcher
    {
        private static readonly MethodInfo updateListMethod = typeof(MenuShop).GetMethod("UpdateItemList", BindingFlags.NonPublic | BindingFlags.Instance, null, new Type[] { typeof(bool) }, null);
        private static readonly MethodInfo sortItemsMethod = typeof(MenuShop).GetMethod("SortItems", BindingFlags.NonPublic | BindingFlags.Instance, null, new Type[] { }, null);

        /// <summary>
        /// The sprites for the items in this shop.
        /// </summary>
        public static Sprite[] Sprites;

        /// <summary>
        /// The locations that have been scouted for by this shop.
        /// </summary>
        public static Dictionary<long, ScoutedItemInfo> _ScoutedLocationInfo = [];

        /// <summary>
        /// The sprite for the selected item.
        /// </summary>
        public static Sprite SelectedItemSprite;

        /// <summary>
        /// The name for the selected item.
        /// </summary>
        public static string SelectedItemName;

        /// <summary>
        /// A label to show the number of the selected item in the shop.
        /// </summary>
        private static GameObject? ItemNumberLabel;

        /// <summary>
        /// Sets the shop vendor name to the slot's and puts the slot's sprite there if one is provided.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(MenuShop), "Start")]
        static void SetShopVendor(MenuShop __instance)
        {
            // Don't set a vendor if the config option tells us not to.
            if (Plugin.configShopOwner.Value == 0)
                return;

            // Set the vendor name to our slot's name.
            string vendorName = Plugin.session.Players.GetPlayerName(Plugin.session.ConnectionInfo.Slot);

            // If we've selected the random option, then pick a random name, rerolling if we pick Server.
            if (Plugin.configShopOwner.Value == 2)
            {
                vendorName = Plugin.session.Players.AllPlayers.ToArray()[Plugin.rng.Next(Plugin.session.Players.AllPlayers.ToArray().Length)].Name;
                while (vendorName == "Server")
                    vendorName = Plugin.session.Players.AllPlayers.ToArray()[Plugin.rng.Next(Plugin.session.Players.AllPlayers.ToArray().Length)].Name;
            }

            // Check that a sprite for our chosen vendor exists.
            if (File.Exists($@"{Paths.GameRootPath}\mod_overrides\Archipelago\Players\Shop\{vendorName}.png"))
            {
                // Set up a new texture using point filtering.
                Texture2D texture = new(32, 32) { filterMode = FilterMode.Point };

                // Read the sprite for this texture.
                texture.LoadImage(File.ReadAllBytes(($@"{Paths.GameRootPath}\mod_overrides\Archipelago\Players\Shop\{vendorName}.png")));

                // Set the seller sprite to a newly created sprite.
                __instance.sellerSprite.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0f), 1);

                // Adjust the sprite's position to fit the fact that our custom sprites have the origin at the bottom rather than the center.
                __instance.sellerSprite.transform.localPosition = new(60, -189);
            }

            // Set the shop keeper name to our chosen vendor.
            __instance.sellerName.textMesh.text = vendorName;

        }

        /// <summary>
        /// Sets the shop prices to the value chosen in the player YAML and sets up both item arrays.
        /// </summary>
        [HarmonyPrefix]
        [HarmonyPatch(typeof(MenuShop), "Start")]
        static void SetShopPrices(ref bool ___payWithCrystals, ref int[] ___itemCosts, ref FPPowerup[] ___itemsForSale, ref FPMusicTrack[] ___musicID)
        {
            // Set up the vinyl shop.
            if (___payWithCrystals)
            {
                ___itemCosts = [.. Enumerable.Repeat((int)(long)Plugin.slotData["vinyl_shop_price"], (int)(long)Plugin.slotData["vinyl_shop_amount"])];
                ___itemsForSale = new FPPowerup[(int)(long)Plugin.slotData["vinyl_shop_amount"]];
            }

            // Set up Milla's shop.
            else
            {
                ___itemCosts = [.. Enumerable.Repeat((int)(long)Plugin.slotData["milla_shop_price"], (int)(long)Plugin.slotData["milla_shop_amount"])];
                ___musicID = new FPMusicTrack[(int)(long)Plugin.slotData["milla_shop_amount"]];
            }
        }

        /// <summary>
        /// Checks the shop arrays and see if FP2Lib has done any damage to them through mods adding other items and undo the damage.
        /// </summary>
        [HarmonyPrefix]
        [HarmonyPatch(typeof(MenuShop), "SortItems")]
        [HarmonyPatch(typeof(MenuShop), "UpdateItemList")]
        static void UndoFP2LibDamage(MenuShop __instance, ref bool ___payWithCrystals, ref int[] ___itemCosts, ref FPPowerup[] ___itemsForSale, ref FPMusicTrack[] ___musicID, ref int[] ___starCardRequirements)
        {
            if (___payWithCrystals && ___musicID.Length > (long)Plugin.slotData["vinyl_shop_amount"])
            {
                // Fix the prices.
                for (int itemIndex = 0; itemIndex < ___itemCosts.Length; itemIndex++)
                    ___itemCosts[itemIndex] = (int)(long)Plugin.slotData["vinyl_shop_price"];

                // Recreate the arrays for the Vinyl shop.
                ___musicID = new FPMusicTrack[(int)(long)Plugin.slotData["vinyl_shop_amount"]];
                for (int itemIndex = 0; itemIndex < ___musicID.Length; itemIndex++)
                    ___musicID[itemIndex] = ((FPMusicTrack)(itemIndex + 1));
                ___itemsForSale = new FPPowerup[(int)(long)Plugin.slotData["vinyl_shop_amount"]];
                for (int itemIndex = 0; itemIndex < ___itemsForSale.Length; itemIndex++)
                    ___itemsForSale[itemIndex] = FPPowerup.NONE;

                // Determine how much we need to multiply the location index for the Vinyl shop by.
                float multiplicationRange = 30 / (float)(long)Plugin.slotData["vinyl_shop_amount"];

                // Create the array for the Star Card requirements for the Vinyl shop, setting its length to the amount specified in the slot then setting the value of each item linerally by multiplying its index with multiplaction range and rounding the result up.
                ___starCardRequirements = new int[(int)(long)Plugin.slotData["vinyl_shop_amount"]];
                for (int requirementIndex = 0; requirementIndex < ___starCardRequirements.Length; requirementIndex++)
                    ___starCardRequirements[requirementIndex] = (int)Math.Ceiling(multiplicationRange * (requirementIndex + 1));

                // Force sort the list.
                sortItemsMethod.Invoke(__instance, new object[] { });
                updateListMethod.Invoke(__instance, new object[] { true });
            }

            if (!___payWithCrystals && ___itemsForSale.Length > (long)Plugin.slotData["milla_shop_amount"])
            {
                // Fix the prices.
                for (int itemIndex = 0; itemIndex < ___itemCosts.Length; itemIndex++)
                    ___itemCosts[itemIndex] = (int)(long)Plugin.slotData["milla_shop_price"];

                // Recreate the array for Milla's shop.
                ___itemsForSale = new FPPowerup[(int)(long)Plugin.slotData["milla_shop_amount"]];
                for (int itemIndex = 0; itemIndex < ___itemsForSale.Length; itemIndex++)
                    ___itemsForSale[itemIndex] = (FPPowerup)(itemIndex + 2);

                // Determine how much we need to multiply the location index for Milla's shop by.
                float multiplicationRange = 30 / (float)(long)Plugin.slotData["milla_shop_amount"];

                // Create the array for the Star Card requirements for Milla's shop, setting its length to the amount specified in the slot then setting the value of each item linerally by multiplying its index with multiplaction range and rounding the result up.
                ___starCardRequirements = new int[(int)(long)Plugin.slotData["milla_shop_amount"]];
                for (int requirementIndex = 0; requirementIndex < ___starCardRequirements.Length; requirementIndex++)
                    ___starCardRequirements[requirementIndex] = (int)Math.Ceiling(multiplicationRange * (requirementIndex + 1));

                // Force sort the list.
                sortItemsMethod.Invoke(__instance, new object[] { });
                updateListMethod.Invoke(__instance, new object[] { true });
            }
        }

        /// <summary>
        /// Gets the sprites for this shop.
        /// </summary>
        /// <param name="___payWithCrystals">Whether or not this shop pays with crystals (and thus is the vinyl shop).</param>
        [HarmonyPrefix]
        [HarmonyPatch(typeof(MenuShop), "Start")]
        static void GetShopSprites(ref bool ___payWithCrystals)
        {
            // Set up a dictionary of scouted locations
            _ScoutedLocationInfo = [];

            // Set up a list of location indices.
            List<long> locationIDs = [];

            // Get the data depending on the shop type.
            if (!___payWithCrystals)
                GatherSpritesAndLocations((int)(long)Plugin.slotData["milla_shop_amount"], "Milla");
            else
                GatherSpritesAndLocations((int)(long)Plugin.slotData["vinyl_shop_amount"], "Vinyl");

            void GatherSpritesAndLocations(int itemCount, string shop)
            {
                // Loop through and get the location indices for this shop.
                for (int itemIndex = 1; itemIndex <= itemCount; itemIndex++)
                    locationIDs.Add(Plugin.session.Locations.GetLocationIdFromName("Freedom Planet 2", $"{shop} Shop Item {itemIndex}"));

                // Scout the locations for this shop.
                Plugin.session.Locations.ScoutLocationsAsync(HandleScoutInfo, [.. locationIDs]);

                // Wait for the scout to finish before continuing.
                while (_ScoutedLocationInfo.Count < itemCount)
                    Thread.Sleep(1);

                // Get the sprites for the items in this shop.
                List<Sprite> sprites = [];
                for (int spriteIndex = 0; spriteIndex < itemCount; spriteIndex++)
                    sprites.Add(Helpers.GetItemSprite(_ScoutedLocationInfo.ElementAt(spriteIndex).Value, true));
                Sprites = [.. sprites];

                // If our shop information setting is set to full and the shop hints are enabled, then also send them.
                if (Plugin.configItemInfo.Value == 0 && Plugin.configShopHints.Value > 0)
                {
                    // Reset the location ID list.
                    locationIDs = [];

                    // Calculate how many items are valid hints.
                    int locationCount = (int)(long)Plugin.slotData["milla_shop_amount"];
                    if (shop == "Vinyl")
                        locationCount = (int)(long)Plugin.slotData["vinyl_shop_amount"];
                    int hintableItems = (int)Math.Ceiling((locationCount / 30f) * FPSaveManager.TotalStarCards());

                    // Loop through and get the location indices for this shop's hints.
                    for (int hintIndex = 1; hintIndex <= hintableItems; hintIndex++)
                        locationIDs.Add(Plugin.session.Locations.GetLocationIdFromName("Freedom Planet 2", $"{shop} Shop Item {hintIndex}"));

                    // Remove any location IDs that have already been checked (used to stop the game from repeatadly sending hints for items that are unlocked and brought in the same batch).
                    for (int locationIndex = locationIDs.Count - 1; locationIndex >= 0; locationIndex--)
                        if (Plugin.session.Locations.AllLocationsChecked.Contains(locationIDs[locationIndex]))
                            locationIDs.RemoveAt(locationIndex);

                    // If we're only sending progression item hints, then loop through the previous scout and remove ones without the Advancement flag.
                    if (Plugin.configShopHints.Value == 1)
                        foreach (KeyValuePair<long, ScoutedItemInfo> location in _ScoutedLocationInfo)
                            if ((location.Value.Flags & Archipelago.MultiClient.Net.Enums.ItemFlags.Advancement) == 0)
                                locationIDs.Remove(location.Key);

                    // Scout for the hints for these locations.
                    Plugin.session.Locations.ScoutLocationsAsync(HandleScoutInfoHint, Archipelago.MultiClient.Net.Enums.HintCreationPolicy.CreateAndAnnounceOnce, [.. locationIDs]);
                }
            }

            void HandleScoutInfo(Dictionary<long, ScoutedItemInfo> scoutedLocationInfo) => _ScoutedLocationInfo = scoutedLocationInfo;
            void HandleScoutInfoHint(Dictionary<long, ScoutedItemInfo> dummy) { };
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(MenuShop), "Start")]
        static void CreateItemNumberLabel(ref MenuText ___itemDescription, MenuShop __instance)
        {
            // Clone the item description label.
            ItemNumberLabel = GameObject.Instantiate(___itemDescription.gameObject);

            // Change the alignment, anchor and template text on the label.
            ItemNumberLabel.GetComponent<TextMesh>().alignment = TextAlignment.Left;
            ItemNumberLabel.GetComponent<TextMesh>().anchor = TextAnchor.MiddleLeft;
            ItemNumberLabel.GetComponent<TextMesh>().text = "????? Shop Item X";

            // Parent the label to the inventory window and place it in the correct location on the bottom left.
            ItemNumberLabel.transform.parent = __instance.transform.GetChild(1);
            ItemNumberLabel.transform.localPosition = new(8, -288, 0);
        }

        /// <summary>
        /// Forces the UpdateItemList method to run on start up to get around an issue that appeared where the shop sprites only update upon moving the cursor.
        /// </summary>
        /// <param name="__instance"></param>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(MenuShop), "Start")]
        static void ForceVisualUpdate(MenuShop __instance) => updateListMethod.Invoke(__instance, new object[] { true });

        /// <summary>
        /// Set the sprites, names and descriptions for items in this shop.
        /// TODO: This feels a bit iffy (considering I'm copying the same loop twice for the two shops), but it seems to be working.
        /// </summary>
        [HarmonyPostfix]
        [HarmonyPatch(typeof(MenuShop), "UpdateItemList")]
        static void SetShopVisuals(ref int ___currentDetail, ref int ___detailListOffset, ref bool ___payWithCrystals, ref FPHudDigit[] ___powerups,
                                   ref FPHudDigit[] ___vinyls, ref MenuText[] ___detailName, ref MenuText ___itemDescription, ref FPPowerup[] ___itemsForSale,
                                   ref int[] ___starCardRequirements, ref FPMusicTrack[] ___musicID)
        {
            // Calculate the highlighted item.
            int selectedItem = ___currentDetail + ___detailListOffset;

            // Bail out if we're outside the array's length.
            if (selectedItem > ___itemsForSale.Length)
                return;

            // Handle Milla's shop.
            if (!___payWithCrystals)
            {
                // Get the location for this item.
                ScoutedItemInfo location = _ScoutedLocationInfo.ElementAt((int)___itemsForSale[selectedItem] - 2).Value;

                // Store the selected item's sprite and name for the ItemGet menu.
                SelectedItemSprite = Sprites[(int)___itemsForSale[selectedItem] - 2];
                SelectedItemName = GetItemName(location);

                // Loop through each item of the eight currently displayed.
                for (int powerupIndex = 0; powerupIndex < ___powerups.Length; powerupIndex++)
                {
                    // Calculate this item's actual slot.
                    int slotIndex = powerupIndex + ___detailListOffset;

                    // Check that this slot actually exists? This is copied from the original code, so I'm iffy on its usage.
                    if (slotIndex >= 0 && slotIndex < ___itemsForSale.Length)
                    {
                        // Set the item number display's text.
                        ItemNumberLabel?.GetComponent<TextMesh>().text = location.LocationName;

                        // Check that this item is actually unlocked.
                        // TODO: Why the Mathf.Min calculation? That feels pointless, but GT must have done it for a reason? Or the decomp ended up weird.
                        if (FPSaveManager.TotalStarCards() >= ___starCardRequirements[Mathf.Min(___starCardRequirements.Length - 1, slotIndex)])
                        {
                            // Set this item's sprite.
                            ___powerups[powerupIndex].GetComponent<SpriteRenderer>().sprite = Sprites[((int)___itemsForSale[slotIndex]) - 2];

                            // Check that this slot is the selected one.
                            if (slotIndex == selectedItem)
                            {
                                // Change the item name.
                                ___detailName[0].GetComponent<TextMesh>().text = FPStage.WrapText(SelectedItemName, 35);

                                // Replace the item description based on whether its for us or another player.
                                if (location.Player.Name != Plugin.session.Players.GetPlayerName(Plugin.session.ConnectionInfo.Slot))
                                    ___itemDescription.GetComponent<TextMesh>().text = FPStage.WrapText(GetItemDescription(location, $"An item for {location.Player.Name}'s {location.ItemGame}."), 40);
                                else
                                    ___itemDescription.GetComponent<TextMesh>().text = FPStage.WrapText(GetItemDescription(location, "An item for you."), 40);
                            }
                        }
                    }
                }
            }

            else
            {

                // Get the location for this item.
                ScoutedItemInfo location = _ScoutedLocationInfo.ElementAt((int)___musicID[selectedItem] - 1).Value;

                // Store the selected item's sprite and name for the ItemGet menu.
                SelectedItemSprite = Sprites[(int)___musicID[selectedItem] - 1];
                SelectedItemName = GetItemName(location);

                // Loop through each item of the eight currently displayed.
                for (int powerupIndex = 0; powerupIndex < ___powerups.Length; powerupIndex++)
                {
                    // Calculate this item's actual slot.
                    int slotIndex = powerupIndex + ___detailListOffset;

                    if (slotIndex >= 0 && slotIndex < ___itemsForSale.Length)
                    {
                        // Set the item number display's text.
                        ItemNumberLabel?.GetComponent<TextMesh>().text = location.LocationName;

                        // Check that this item is actually unlocked.
                        // TODO: Why the Mathf.Min calculation? That feels pointless, but GT must have done it for a reason? Or the decomp ended up weird.
                        if (FPSaveManager.TotalStarCards() >= ___starCardRequirements[Mathf.Min(___starCardRequirements.Length - 1, slotIndex)])
                        {
                            // Set this item's sprite.
                            ___vinyls[powerupIndex].GetComponent<SpriteRenderer>().sprite = Sprites[((int)___musicID[slotIndex]) - 1];

                            // Check that this slot is the selected one.
                            if (slotIndex == selectedItem)
                            {
                                // Change the item name.
                                ___detailName[0].GetComponent<TextMesh>().text = FPStage.WrapText(SelectedItemName, 35);

                                // Replace the item description based on whether its for us or another player.
                                if (location.Player.Name != Plugin.session.Players.GetPlayerName(Plugin.session.ConnectionInfo.Slot))
                                    ___itemDescription.GetComponent<TextMesh>().text = FPStage.WrapText(GetItemDescription(location, $"An item for {location.Player.Name}'s {location.ItemGame}."), 40);
                                else
                                    ___itemDescription.GetComponent<TextMesh>().text = FPStage.WrapText(GetItemDescription(location, "An item for you."), 40);
                            }
                        }
                    }
                }
            }

            static string GetItemName(ScoutedItemInfo location)
            {
                // Determine who this item is for.
                string itemTarget = $"{location.Player}'s ";
                if (location.Player.Name == Plugin.session.Players.GetPlayerName(Plugin.session.ConnectionInfo.Slot))
                    itemTarget = "";

                // Determine the progression level of this item.
                string itemType = "";
                if ((location.Flags & Archipelago.MultiClient.Net.Enums.ItemFlags.Advancement) != 0) itemType = "Progression ";
                else if ((location.Flags & Archipelago.MultiClient.Net.Enums.ItemFlags.Trap) != 0) itemType = "Trap ";

                // Return the right string for the Show Item Names in Shops setting.
                switch (Plugin.configItemInfo.Value)
                {
                    default: return $"{itemTarget}{location.ItemName}";
                    case 1: return $"{itemTarget}{itemType}Item";
                    case 2: return $"{itemTarget}Item";
                    case 3: return "Item";
                }
            }

            static string GetItemDescription(ScoutedItemInfo location, string defaultDescription)
            {
                // Determine who this item is for.
                string itemTarget = $"{location.Player.Name}'s ";
                if (location.Player.Name == Plugin.session.Players.GetPlayerName(Plugin.session.ConnectionInfo.Slot))
                    itemTarget = "you";

                // If the shop is set to hide information, then determine what we need to return.
                switch (Plugin.configItemInfo.Value)
                {
                    case 1:
                        if ((location.Flags & Archipelago.MultiClient.Net.Enums.ItemFlags.Advancement) != 0)
                            return $"A progression item for {itemTarget}.";
                        else if ((location.Flags & Archipelago.MultiClient.Net.Enums.ItemFlags.Trap) != 0)
                            return $"A trap item for {itemTarget}.";
                        else
                            return $"An item for {itemTarget}.";

                    case 2:
                        return $"An item for {itemTarget}.";

                    case 3:
                        return $"An item for somebody.";
                }

                // Check if an items file exists for the game this item is for.
                if (File.Exists($@"{Paths.GameRootPath}\mod_overrides\Archipelago\Sprites\{location.ItemGame.Replace('\"', '_')}\items.json"))
                {
                    // Load the item.json file.
                    ItemDescriptor[] itemDescriptors = JsonConvert.DeserializeObject<ItemDescriptor[]>(File.ReadAllText($@"{Paths.GameRootPath}\mod_overrides\Archipelago\Sprites\{location.ItemGame.Replace('\"', '_')}\items.json"));

                    // Loop through each item descriptor in the json file to find one with this item's name. If we find one, then return its description, if it has one.
                    foreach (ItemDescriptor item in itemDescriptors)
                        if (item.ItemNames.Contains(location.ItemName))
                            if (item.Description != null)
                                if (item.Description != string.Empty)
                                    return item.Description;
                }

                // Check if this item is for Freedom Planet 2.
                // If so, then either read the game's own descriptions, or read my own.
                if (location.ItemGame == "Freedom Planet 2")
                {
                    switch (location.ItemName)
                    {
                        // Key Items.
                        case "Star Card": return "Keys for unlocking distant lands.";
                        case "Time Capsule": return FPSaveManager.GetCollectableDescription(7);
                        case "Battlesphere Key": return "Unlocks a challenge in The Battlesphere.";

                        // Filler Items.
                        case "Gold Gem": return FPSaveManager.GetCollectableDescription(1);
                        case "Crystals": return FPSaveManager.GetCollectableDescription(0);
                        case "Extra Life": return "Grants an additional stock.";
                        case "Invincibility": return "Grants temporary invincibility.";
                        case "Wood Shield": return "Grants a Wood Shield.";
                        case "Earth Shield": return "Grants an Earth Shield.";
                        case "Water Shield": return "Grants a Water Shield.";
                        case "Fire Shield": return "Grants a Fire Shield.";
                        case "Metal Shield": return "Grants a Metal Shield.";

                        // Powerup, done seperately as we swap it out depending on the player character.
                        case "Powerup":
                            switch (FPSaveManager.character)
                            {
                                case FPCharacterID.LILAC: return "Grants an Energizer Sphere";
                                case FPCharacterID.CAROL: case FPCharacterID.BIKECAROL: return "Grants a Fuel Tank";
                                case FPCharacterID.MILLA: return "Grants a Multi Cube";
                                case FPCharacterID.NEERA: return "Grants Speed Skates";
                                default: return "Grants your character's unique powerup";
                            }

                        // Extra Item Slots.
                        case "Extra Item Slot": return "Allows equipping an extra Brave Stone.";
                        case "Extra Potion Slot": return "Allows equipping some extra Potions.";

                        // Potions.
                        case "Potion - Extra Stock": return FPSaveManager.GetItemDescription(FPPowerup.EXTRA_STOCK);
                        case "Potion - Strong Revivals": return FPSaveManager.GetItemDescription(FPPowerup.STRONG_REVIVALS);
                        case "Potion - Cheaper Stocks": return FPSaveManager.GetItemDescription(FPPowerup.CHEAPER_STOCKS);
                        case "Potion - Healing Strike": return FPSaveManager.GetItemDescription(FPPowerup.REGENERATION);
                        case "Potion - Attack Up": return FPSaveManager.GetItemDescription(FPPowerup.ATTACK_UP);
                        case "Potion - Strong Shields": return FPSaveManager.GetItemDescription(FPPowerup.STRONG_SHIELDS);
                        case "Potion - Accelerator": return FPSaveManager.GetItemDescription(FPPowerup.SPEED_UP);
                        case "Potion - Super Feather": return FPSaveManager.GetItemDescription(FPPowerup.JUMP_UP);

                        // Brave Stones.
                        case "Element Burst": return FPSaveManager.GetItemDescription(FPPowerup.ELEMENT_BURST);
                        case "Max Life Up": return FPSaveManager.GetItemDescription(FPPowerup.MAX_LIFE_UP);
                        case "Crystals to Petals": return FPSaveManager.GetItemDescription(FPPowerup.MORE_PETALS);
                        case "Powerup Start": return FPSaveManager.GetItemDescription(FPPowerup.POWERUP_START);
                        case "Shadow Guard": return FPSaveManager.GetItemDescription(FPPowerup.SHADOW_GUARD);
                        case "Payback Ring": return FPSaveManager.GetItemDescription(FPPowerup.PAYBACK_RING);
                        case "Wood Charm": return FPSaveManager.GetItemDescription(FPPowerup.WOOD_CHARM);
                        case "Earth Charm": return FPSaveManager.GetItemDescription(FPPowerup.EARTH_CHARM);
                        case "Water Charm": return FPSaveManager.GetItemDescription(FPPowerup.WATER_CHARM);
                        case "Fire Charm": return FPSaveManager.GetItemDescription(FPPowerup.FIRE_CHARM);
                        case "Metal Charm": return FPSaveManager.GetItemDescription(FPPowerup.METAL_CHARM);
                        case "No Stocks": return FPSaveManager.GetItemDescription(FPPowerup.STOCK_DRAIN);
                        case "Expensive Stocks": return FPSaveManager.GetItemDescription(FPPowerup.PRICY_STOCKS);
                        case "Double Damage": return FPSaveManager.GetItemDescription(FPPowerup.DOUBLE_DAMAGE);
                        case "No Revivals": return FPSaveManager.GetItemDescription(FPPowerup.NO_REVIVALS);
                        case "No Guarding": return FPSaveManager.GetItemDescription(FPPowerup.NO_GUARDING);
                        case "No Petals": return FPSaveManager.GetItemDescription(FPPowerup.NO_PETALS);
                        case "Time Limit": return FPSaveManager.GetItemDescription(FPPowerup.TIME_LIMIT);
                        case "Items To Bombs": return FPSaveManager.GetItemDescription(FPPowerup.ITEMS_TO_BOMBS);
                        case "Life Oscillation": return FPSaveManager.GetItemDescription(FPPowerup.BIPOLAR_LIFE);
                        case "One Hit KO": return FPSaveManager.GetItemDescription(FPPowerup.ONE_HIT_KO);
                        case "Petal Armor": return FPSaveManager.GetItemDescription(FPPowerup.PETAL_ARMOR);
                        case "Rainbow Charm": return FPSaveManager.GetItemDescription(FPPowerup.RAINBOW_CHARM);

                        // Chapters.
                        case "Sky Pirate Panic": return "Allows access to Avian Museum and Airship Sigwada.";
                        case "Enter the Battlesphere": return "Allows access to Phoenix Highway, Zao Land and The Battlesphere.";
                        case "Mystery of the Frozen North": return "Allows access to Tiger Falls, Robot Graveyard, Shade Armory and Snowfields.";
                        case "Globe Opera": return "Allows access to Globe Opera 1, Globe Opera 2, Auditorium, Palace Courtyard and Tidal Gate.";
                        case "Robot Wars! Snake VS Tarsier": return "Allows access to Zulon Jungle and Nalao Lake.";
                        case "Echoes of the Dragon War": return "Allows access to Ancestral Forge, Magma Starscape and Diamond Point.";
                        case "Justice in the Sky Paradise": return "Allows access to Sky Bridge and Lightning Tower.";
                        case "Bakunawa": return "Allows access to Gravity Bubble, Bakunawa Chase, Bakunawa Rush, Refinery Room, Clockwork Arboretum, Inversion Dynamo, Lunar Cannon, Merga and Weapon's Core.";
                        case "Progressive Chapter": return "Unlocks the next chapter's set of stages.";

                        // Stages
                        case "Dragon Valley":
                        case "Shenlin Park":
                        case "Tiger Falls":
                        case "Robot Graveyard":
                        case "Shade Armory":
                        case "Snowfields":
                        case "Avian Museum":
                        case "Airship Sigwada":
                        case "Phoenix Highway":
                        case "Zao Land":
                        case "The Battlesphere":
                        case "Globe Opera 1":
                        case "Globe Opera 2":
                        case "Auditorium":
                        case "Palace Courtyard":
                        case "Tidal Gate":
                        case "Sky Bridge":
                        case "Lightning Tower":
                        case "Zulon Jungle":
                        case "Nalao Lake":
                        case "Ancestral Forge":
                        case "Magma Starscape":
                        case "Diamond Point":
                        case "Gravity Bubble":
                        case "Bakunawa Chase":
                        case "Bakunawa Rush":
                        case "Refinery Room":
                        case "Clockwork Arboretum":
                        case "Inversion Dynamo":
                        case "Lunar Cannon":
                        case "Merga": return $"Allows access to {location.ItemName}.";

                        // Chest Tracers.
                        case "Chest Tracer - Dragon Valley":
                        case "Chest Tracer - Shenlin Park":
                        case "Chest Tracer - Tiger Falls":
                        case "Chest Tracer - Robot Graveyard":
                        case "Chest Tracer - Shade Armory":
                        case "Chest Tracer - Avian Museum":
                        case "Chest Tracer - Airship Sigwada":
                        case "Chest Tracer - Phoenix Highway":
                        case "Chest Tracer - Zao Land":
                        case "Chest Tracer - Globe Opera 1":
                        case "Chest Tracer - Globe Opera 2":
                        case "Chest Tracer - Palace Courtyard":
                        case "Chest Tracer - Tidal Gate":
                        case "Chest Tracer - Sky Bridge":
                        case "Chest Tracer - Lightning Tower":
                        case "Chest Tracer - Zulon Jungle":
                        case "Chest Tracer - Nalao Lake":
                        case "Chest Tracer - Ancestral Forge":
                        case "Chest Tracer - Magma Starscape":
                        case "Chest Tracer - Gravity Bubble":
                        case "Chest Tracer - Bakunawa Rush":
                        case "Chest Tracer - Clockwork Arboretum":
                        case "Chest Tracer - Inversion Dynamo":
                        case "Chest Tracer - Lunar Cannon": return $"Reveals the locations of chests in {location.ItemName.Replace("Chest Tracer - ", "")}.";
                        case "Chest Tracer": return $"Reveals the locations of chests across Avalice.";

                        // Traps.
                        case "Mirror Trap": return "The entire stage is flipped from right to left for 30 seconds.";
                        case "Swap Trap": return "Swaps the active player character for the remainder of the active stage.";
                        case "Pie Trap": return "Spawns one of Acrabelle's pies on the player's position.";
                        case "Spring Trap": return "Spawns a spring in front of the player to send them backwards.";
                        case "PowerPoint Trap": return "Reduces the game's framerate to 15 frames per second for 30 seconds.";
                        case "Zoom Trap": return "Zooms the camera in for 30 seconds.";
                        case "Aaa Trap": return "Causes Aaa to scream for a while.";
                        case "Spike Ball Trap": return "Throws eight Macer spike balls at the player.";
                        case "Pixellation Trap": return "Heavily pixellates the viewport for 30 seconds.";
                        case "Rail Trap": return "Makes every solid surface in the stage into a grind rail.";
                        case "Spam Trap": return "Places a message box on the screen that moves around and changes to distract the player.";
                        case "Syntax Jumpscare Trap": return "Suddenly spawns a giant Syntax on the screen.";
                        case "Trivia Trap": return "Forces the player to answer a life or death trivia question.";
                        case "Mach Speed Trap": return "Doubles the game speed for 15 seconds.";
                        case "Scott The Woz Trap": return "Puts a blue border around the screen for 30 seconds.";
                        case "Flood Trap": return "Fills the stage with water up to the player's height for 1 minute.";
                        case "Wordle Trap": return "Forces the player to guess a five letter word or die.";
                        case "DVD Screensaver Trap": return "Spawns a DVD Logo that bounces around the screen for 1 minute.";

                        // Sonic mod compatibility Chaos Emeralds.
                        case "Red Chaos Emerald": 
                        case "Blue Chaos Emerald": 
                        case "Yellow Chaos Emerald": 
                        case "Green Chaos Emerald": 
                        case "White Chaos Emerald": 
                        case "Cyan Chaos Emerald": 
                        case "Purple Chaos Emerald": return "A gem from another universe, said to have the ability to turn thoughts into power.";

                        // Potion Seller mod items.
                        case "Potion - Hover": return "(Potion) Reduces your maximum falling speed.";
                        case "Potion - Energy":
                            switch (FPSaveManager.character)
                            {
                                case FPCharacterID.MILLA: return "(Potion) Milla's Cube Blaster drains less Phantom Cube energy.";
                                default: return "(Potion) Your special meter regenerates faster.";
                            }
                        case "Potion - Resonance": return "(Potion) Standing in place charges up a shockwave. Launch in front of you by pressing Attack.";
                        case "Angel Tear": return "All damage to you is reduced by 50%, and you slowly renegerate life.";
                        case "Turtle Godshell": return "Blocking a hit with Guard grants 30% longer invincibility and a small amount of life.";
                        case "Tinker Glove": return "Gain 50% more Cores.";
                        case "Pheonix Tonic": return "You start with 1 extra stock, and recover 2 extra life on your first revival.";
                        case "Warpstone": return "While you are in a stage, everything is 20% slower.";
                        case "Madstone": return "While you are in a stage, everything is 20% faster.";
                        case "Guardian Charm": return "After a shield takes elemental damage, it changes to that element.";
                        case "Explosive Finale": return "Revivals only restore a sliver of life, but you cause an explosion when knocked down.";
                        case "Idol of Greed": return "You have 1 less maximum life, but bosses drop crystals as you damage them.";
                        case "Bomb Magnet": return "Each non-boss enemy has a 35% chance to be rigged with a proximity bomb.";
                        case "Ninja Garb": return "Do a short roll in the direction you're holding when you Guard. (Except on bike)";
                        case "Ice Crown": return "Creates icy shockwaves when hit. Recharges after you lose 3 petals of life or shields.";
                        case "Invisibility Cloak": return "You can't see your own body.";
                        case "Gravity Boots": return "The Down key is constantly held down while you are on the ground.";
                        case "Magic Compass": return "Points towards the closest checkpoint you haven't reached yet.";

                        // Lightning mod item.
                        case "Step Booster": return "Lets you climb ladders faster!";

                        // Log a missing description.
                        default: Plugin.consoleLog.LogWarning($"No description found for {location.ItemName}!"); break;
                    }
                }

                // Return the default description.
                return defaultDescription;
            }
        }

        /// <summary>
        /// Nulls out the Item Number Label reference when starting the close state, as destroying it doesn't seem to be enough?
        /// </summary>
        [HarmonyPrefix]
        [HarmonyPatch(typeof(MenuShop), "State_Close")]
        static void ClearItemNumberLabel(ref float ___genericTimer)
        {
            if (___genericTimer == 0) ItemNumberLabel = null;
        }
    }
}
