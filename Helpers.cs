using Archipelago.MultiClient.Net.Helpers;
using FP2Lib.Player;
using System.Text;
using System.Text.RegularExpressions;
using static Freedom_Planet_2_Archipelago.CustomData.TriviaTrap;

namespace Freedom_Planet_2_Archipelago
{
    public class Helpers
    {
        /// <summary>
        /// Saves our AP data then forces the game itself to save.
        /// </summary>
        public static void Save()
        {
            // Save our AP data.
            File.WriteAllText($@"{Paths.GameRootPath}\Archipelago Saves\{Plugin.session.RoomState.Seed}_Save.json", JsonConvert.SerializeObject(Plugin.save, Formatting.Indented));

            // Force the game to save to the slot specified by our AP data.
            FPSaveManager.SaveToFile(Plugin.save.SaveSlot);
        }

        /// <summary>
        /// Gets the appropriate sprite for an item.
        /// </summary>
        /// <param name="scoutedLocationInfo">The information on the location we're getting a sprite for.</param>
        public static Sprite GetItemSprite(ScoutedItemInfo scoutedLocationInfo, bool respectInfoSetting = false)
        {
            // Load the Archipelago logo.
            Sprite[] apLogo = Plugin.apAssetBundle.LoadAssetWithSubAssets<Sprite>("archipelago");

            // Create a sprite using the generic Archipelago logo by default.
            Sprite sprite = apLogo[0];

            // If the Show Item Names in Shops setting is set to either Hidden or Nothing, then return the base sprite no matter what.
            if (respectInfoSetting)
                if (Plugin.configItemInfo.Value >= 2)
                    return sprite;

            // Swap to the Progression or Trap sprite if needed.
            if ((scoutedLocationInfo.Flags & Archipelago.MultiClient.Net.Enums.ItemFlags.Advancement) != 0)
                sprite = apLogo[3];
            else if ((scoutedLocationInfo.Flags & Archipelago.MultiClient.Net.Enums.ItemFlags.Trap) != 0)
                sprite = apLogo[5];

            // If the Show Item Names in Shops setting is set to Flags, then return whichever AP Logo we have loaded.
            if (respectInfoSetting)
                if (Plugin.configItemInfo.Value == 1)
                    return sprite;

            // Check if an items file exists for the game this item is for.
            if (File.Exists($@"{Paths.GameRootPath}\mod_overrides\Archipelago\Sprites\{scoutedLocationInfo.Player.Game.Replace('\"', '_')}\items.json"))
            {
                // Load the item.json file.
                ItemDescriptor[] itemDescriptors = JsonConvert.DeserializeObject<ItemDescriptor[]>(File.ReadAllText($@"{Paths.GameRootPath}\mod_overrides\Archipelago\Sprites\{scoutedLocationInfo.Player.Game.Replace('\"', '_')}\items.json"));

                // Loop through each item descriptor in the json file.
                foreach (ItemDescriptor item in itemDescriptors)
                {
                    // Check if this item descriptor's name array contains this item's name.
                    if (item.ItemNames.Contains(scoutedLocationInfo.ItemName))
                    {
                        // Check if the sprite called for in this item descriptor actually exists.
                        if (File.Exists($@"{Paths.GameRootPath}\mod_overrides\Archipelago\Sprites\{scoutedLocationInfo.Player.Game.Replace('\"', '_')}\{item.SpriteName}.png"))
                        {
                            // Set up a texture with this sprite.
                            Texture2D texture = GetCustomSprite($@"{Paths.GameRootPath}\mod_overrides\Archipelago\Sprites\{scoutedLocationInfo.Player.Game.Replace('\"', '_')}\{item.SpriteName}.png");

                            // Return our custom sprite.
                            return Sprite.Create(GetCustomSprite($@"{Paths.GameRootPath}\mod_overrides\Archipelago\Sprites\{scoutedLocationInfo.Player.Game.Replace('\"', '_')}\{item.SpriteName}.png"), new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), 1);

                            static Texture2D GetCustomSprite(string file)
                            {
                                // Set up a new texture using point filtering.
                                Texture2D texture = new(32, 32) { filterMode = FilterMode.Point };

                                // Read the sprite for this texture.
                                texture.LoadImage(File.ReadAllBytes(file));

                                // Return our custom texture.
                                return texture;
                            }
                        }
                    }
                }
            }

            // Check if this item is for Freedom Planet 2.
            if (scoutedLocationInfo.Player.Game == "Freedom Planet 2")
            {
                switch (scoutedLocationInfo.ItemName)
                {
                    // Key Items.
                    case "Star Card": return Plugin.apAssetBundle.LoadAsset<Sprite>("star_card");
                    case "Time Capsule": return Plugin.apAssetBundle.LoadAsset<Sprite>("time_capsule");
                    case "Battlesphere Key": return Plugin.apAssetBundle.LoadAsset<Sprite>("battlesphere_key");

                    // Filler Items.
                    case "Gold Gem": return Plugin.apAssetBundle.LoadAsset<Sprite>("gold_gem");
                    case "Crystals": return Plugin.apAssetBundle.LoadAsset<Sprite>("crystals");
                    case "Invincibility": return Plugin.apAssetBundle.LoadAsset<Sprite>("invincibility");
                    case "Wood Shield": return Plugin.apAssetBundle.LoadAsset<Sprite>("wood_shield");
                    case "Earth Shield": return Plugin.apAssetBundle.LoadAsset<Sprite>("earth_shield");
                    case "Water Shield": return Plugin.apAssetBundle.LoadAsset<Sprite>("water_shield");
                    case "Fire Shield": return Plugin.apAssetBundle.LoadAsset<Sprite>("fire_shield");
                    case "Metal Shield": return Plugin.apAssetBundle.LoadAsset<Sprite>("metal_shield");

                    // Extra Life, done seperately as we swap it out depending on the player character.
                    case "Extra Life":
                        switch (FPSaveManager.character)
                        {
                            case FPCharacterID.LILAC: return Plugin.apAssetBundle.LoadAsset<Sprite>("extra_life_lilac");
                            case FPCharacterID.CAROL: case FPCharacterID.BIKECAROL: return Plugin.apAssetBundle.LoadAsset<Sprite>("extra_life_carol");
                            case FPCharacterID.MILLA: return Plugin.apAssetBundle.LoadAsset<Sprite>("extra_life_milla");
                            case FPCharacterID.NEERA: return Plugin.apAssetBundle.LoadAsset<Sprite>("extra_life_neera");
                            default: return PlayerHandler.GetPlayableCharaByFPCharacterId(FPSaveManager.character).livesIconAnim[0];
                        }

                    // Extra Item Slots.
                    case "Extra Item Slot": case "Extra Potion Slot": return Plugin.apAssetBundle.LoadAsset<Sprite>("extra_slots");

                    // Potions.
                    case "Potion - Accelerator": return Plugin.apAssetBundle.LoadAsset<Sprite>("speed_up");
                    case "Potion - Attack Up": return Plugin.apAssetBundle.LoadAsset<Sprite>("attack_up");
                    case "Potion - Cheaper Stocks": return Plugin.apAssetBundle.LoadAsset<Sprite>("cheaper_stocks");
                    case "Potion - Extra Stock": return Plugin.apAssetBundle.LoadAsset<Sprite>("extra_stock");
                    case "Potion - Healing Strike": return Plugin.apAssetBundle.LoadAsset<Sprite>("regeneration");
                    case "Potion - Strong Revivals": return Plugin.apAssetBundle.LoadAsset<Sprite>("full_revivals");
                    case "Potion - Strong Shields": return Plugin.apAssetBundle.LoadAsset<Sprite>("strong_shields");
                    case "Potion - Super Feather": return Plugin.apAssetBundle.LoadAsset<Sprite>("jump_up");

                    // Brave Stones.
                    case "Crystals to Petals": return Plugin.apAssetBundle.LoadAsset<Sprite>("more_petals");
                    case "Double Damage": return Plugin.apAssetBundle.LoadAsset<Sprite>("double_damage");
                    case "Earth Charm": return Plugin.apAssetBundle.LoadAsset<Sprite>("charm_earth");
                    case "Element Burst": return Plugin.apAssetBundle.LoadAsset<Sprite>("element_burst");
                    case "Expensive Stocks": return Plugin.apAssetBundle.LoadAsset<Sprite>("expensive_stocks");
                    case "Fire Charm": return Plugin.apAssetBundle.LoadAsset<Sprite>("charm_fire");
                    case "Items To Bombs": return Plugin.apAssetBundle.LoadAsset<Sprite>("items_to_bombs");
                    case "Life Oscillation": return Plugin.apAssetBundle.LoadAsset<Sprite>("bipolar_life");
                    case "Max Life Up": return Plugin.apAssetBundle.LoadAsset<Sprite>("max_life_up");
                    case "Metal Charm": return Plugin.apAssetBundle.LoadAsset<Sprite>("charm_metal");
                    case "No Guarding": return Plugin.apAssetBundle.LoadAsset<Sprite>("no_guarding");
                    case "No Petals": return Plugin.apAssetBundle.LoadAsset<Sprite>("petals_to_crystals");
                    case "No Revivals": return Plugin.apAssetBundle.LoadAsset<Sprite>("no_revivals");
                    case "No Stocks": return Plugin.apAssetBundle.LoadAsset<Sprite>("no_stocks");
                    case "One Hit KO": return Plugin.apAssetBundle.LoadAsset<Sprite>("one_hit_ko");
                    case "Payback Ring": return Plugin.apAssetBundle.LoadAsset<Sprite>("payback_ring");
                    case "Petal Armor": return Plugin.apAssetBundle.LoadAsset<Sprite>("petal_armor");
                    case "Rainbow Charm": return Plugin.apAssetBundle.LoadAsset<Sprite>("rainbow_charm");
                    case "Shadow Guard": return Plugin.apAssetBundle.LoadAsset<Sprite>("shadow_guard");
                    case "Time Limit": return Plugin.apAssetBundle.LoadAsset<Sprite>("time_limit");
                    case "Water Charm": return Plugin.apAssetBundle.LoadAsset<Sprite>("charm_water");
                    case "Wood Charm": return Plugin.apAssetBundle.LoadAsset<Sprite>("charm_wood");

                    // Chapters/Stages.
                    case "Progressive Chapter":
                    case "Mystery of the Frozen North":
                    case "Sky Pirate Panic":
                    case "Enter the Battlesphere":
                    case "Globe Opera":
                    case "Justice in the Sky Paradise":
                    case "Robot Wars! Snake VS Tarsier":
                    case "Echoes of the Dragon War":
                    case "Bakunawa":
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
                    case "Merga": return Plugin.apAssetBundle.LoadAsset<Sprite>("chapter");

                    // Chest Tracers.
                    case "Chest Tracer":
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
                    case "Chest Tracer - Lunar Cannon": return Plugin.apAssetBundle.LoadAsset<Sprite>("chest_tracer");

                    // Powerup and Powerup Start, done seperately as we swap it out depending on the player character.
                    case "Powerup":
                    case "Powerup Start":
                        switch (FPSaveManager.character)
                        {
                            case FPCharacterID.LILAC: return Plugin.apAssetBundle.LoadAsset<Sprite>("powerup_start_lilac");
                            case FPCharacterID.CAROL: case FPCharacterID.BIKECAROL: return Plugin.apAssetBundle.LoadAsset<Sprite>("powerup_start_carol");
                            case FPCharacterID.MILLA: return Plugin.apAssetBundle.LoadAsset<Sprite>("powerup_start_milla");
                            case FPCharacterID.NEERA: return Plugin.apAssetBundle.LoadAsset<Sprite>("powerup_start_neera");
                            default: return PlayerHandler.GetPlayableCharaByFPCharacterId(FPSaveManager.character).itemFuel;
                        }

                    // Traps
                    case "Mirror Trap": return apLogo[1];
                    case "Pie Trap": return Plugin.apAssetBundle.LoadAsset<Sprite>("pie_trap");
                    case "Spring Trap": return Plugin.apAssetBundle.LoadAsset<Sprite>("spring_trap");
                    case "PowerPoint Trap": return Plugin.apAssetBundle.LoadAsset<Sprite>("powerpoint_trap");
                    case "Zoom Trap": return Plugin.apAssetBundle.LoadAsset<Sprite>("zoom_trap");
                    case "Aaa Trap": return Plugin.apAssetBundle.LoadAsset<Sprite>("aaa_trap");
                    case "Spike Ball Trap": return Plugin.apAssetBundle.LoadAsset<Sprite>("spike_ball_trap");
                    case "Pixellation Trap": return apLogo[2];
                    case "Spam Trap": return Plugin.apAssetBundle.LoadAsset<Sprite>("spam_trap");
                    case "Syntax Jumpscare Trap": return Plugin.apAssetBundle.LoadAsset<Sprite>("syntax_jumpscare_trap");
                    case "Trivia Trap": return apLogo[6];
                    case "Mach Speed Trap": return Plugin.apAssetBundle.LoadAsset<Sprite>("mach_speed_trap");
                    case "Scott The Woz Trap": return apLogo[4];
                    case "DVD Screensaver Trap": return Plugin.apAssetBundle.LoadAsset<Sprite>("dvd_screensaver_item");
                    case "Flood Trap": return apLogo[7];

                    // Potion Seller Mod Items (the repo was MIT licensed so I assume including these is fine?)
                    case "Potion - Hover": return Plugin.apAssetBundle.LoadAsset<Sprite>("hoverPotion");
                    case "Potion - Energy": return Plugin.apAssetBundle.LoadAsset<Sprite>("energyPotion");
                    case "Potion - Resonance": return Plugin.apAssetBundle.LoadAsset<Sprite>("resonancePotion");
                    case "Angel Tear": return Plugin.apAssetBundle.LoadAsset<Sprite>("angelTear");
                    case "Turtle Godshell": return Plugin.apAssetBundle.LoadAsset<Sprite>("turtleGodshell");
                    case "Tinker Glove": return Plugin.apAssetBundle.LoadAsset<Sprite>("tinkerGlove");
                    case "Pheonix Tonic": return Plugin.apAssetBundle.LoadAsset<Sprite>("phoenixTonic");
                    case "Warpstone": return Plugin.apAssetBundle.LoadAsset<Sprite>("warpstone");
                    case "Madstone": return Plugin.apAssetBundle.LoadAsset<Sprite>("madstone");
                    case "Guardian Charm": return Plugin.apAssetBundle.LoadAsset<Sprite>("guardianCharm");
                    case "Explosive Finale": return Plugin.apAssetBundle.LoadAsset<Sprite>("explosiveFinale");
                    case "Idol of Greed": return Plugin.apAssetBundle.LoadAsset<Sprite>("idolOfGreed");
                    case "Bomb Magnet": return Plugin.apAssetBundle.LoadAsset<Sprite>("bombMagnet");
                    case "Ninja Garb": return Plugin.apAssetBundle.LoadAsset<Sprite>("ninjaGarb");
                    case "Ice Crown": return Plugin.apAssetBundle.LoadAsset<Sprite>("iceCrown");
                    case "Invisibility Cloak": return Plugin.apAssetBundle.LoadAsset<Sprite>("invisibilityCloak");
                    case "Gravity Boots": return Plugin.apAssetBundle.LoadAsset<Sprite>("gravityBoots");
                    case "Magic Compass": return Plugin.apAssetBundle.LoadAsset<Sprite>("magicCompass");
                }

            }

            // Return this sprite.
            return sprite;
        }

        /// <summary>
        /// Handles sorting items that are stored in the AP save.
        /// TODO: This feels really messy...
        /// TODO: Trap buffer?
        /// </summary>
        public static void HandleStartItems()
        {
            // Reset the item expansions so we don't accidentally get the second ones out of nowhere.
            FPSaveManager.potionSlotExpansionLevel = 0;
            FPSaveManager.itemSlotExpansionLevel = 0;

            // If we're not using the open mode, then unlock Dragon Valley and Shenlin Park.
            if ((long)Plugin.slotData["chapters"] != 2)
            {
                Plugin.save.StageUnlocks[0] = true;
                Plugin.save.StageUnlocks[1] = true;
            }

            // Set up counts for the items that need to not be over given.
            int mirrorTrapCount = 0;
            int powerPointTrapCount = 0;
            int zoomTrapCount = 0;
            int pieTrapCount = 0;
            int springTrapCount = 0;
            int aaaTrapCount = 0;
            int spikeballTrapCount = 0;
            int pixellationTrapCount = 0;
            int railTrapCount = 0;
            int spamTrapCount = 0;
            int syntaxJumpscareTrapCount = 0;
            int triviaTrapCount = 0;
            int machSpeedTrapCount = 0;
            int scottTrapCount = 0;
            int wordleTrapCount = 0;
            int floodTrapCount = 0;
            int dvdScreensaverTrapCount = 0;
            int goldGemCount = 0;
            int crystalCount = 0;
            int extraLifeCount = 0;
            int invincibilityCount = 0;
            int shieldCount = 0;
            int powerupCount = 0;

            // Get the current save values for these items too.
            int saveMirrorTrapCount = Plugin.save.MirrorTrapCount;
            int savePowerPointTrapCount = Plugin.save.PowerPointTrapCount;
            int saveZoomTrapCount = Plugin.save.ZoomTrapCount;
            int savePieTrapCount = Plugin.save.PieTrapCount;
            int saveSpringTrapCount = Plugin.save.SpringTrapCount;
            int saveAaaTrapCount = Plugin.save.AaaTrapCount;
            int savePixellationTrapCount = Plugin.save.PixellationTrapCount;
            int saveSpikeballTrapCount = Plugin.save.SpikeBallTrapCount;
            int saveRailTrapCount = Plugin.save.RailTrapCount;
            int saveSpamTrapCount = Plugin.save.SpamTrapCount;
            int saveSyntaxJumpscareTrapCount = Plugin.save.SyntaxJumpscareTrapCount;
            int saveTriviaTrapCount = Plugin.save.TriviaTrapCount;
            int saveMachSpeedTrapCount = Plugin.save.MachSpeedTrapCount;
            int saveScottTrapCount = Plugin.save.ScottTrapCount;
            int saveWordleTrapCount = Plugin.save.ScottTrapCount;
            int saveFloodTrapCount = Plugin.save.FloodTrapCount;
            int saveDVDScreensaverTrapCount = Plugin.save.DVDScreensaverTrapCount;
            int saveGoldGemCount = Plugin.save.GoldGemCount;
            int fp2SaveGoldGemCount = FPSaveManager.totalGoldGems;
            int saveCrystalCount = Plugin.save.CrystalCount;
            int fp2SaveCrystalCount = FPSaveManager.totalCrystals;
            int saveExtraLifeCount = Plugin.save.ExtraLifeCount;
            int saveInvincibilityCount = Plugin.save.InvincibilityCount;
            int saveShieldCount = Plugin.save.ShieldCount;
            int savePowerupCount = Plugin.save.PowerupCount;

            // Loop through each item and see if its one of the problem items. If so, then increment its count.
            foreach (KeyValuePair<ArchipelagoItem, int> item in Plugin.itemQueue)
            {
                switch (item.Key.ItemName)
                {
                    case "Mirror Trap": mirrorTrapCount += item.Value; break;
                    case "PowerPoint Trap": powerPointTrapCount += item.Value; break;
                    case "Zoom Trap": zoomTrapCount += item.Value; break;
                    case "Pie Trap": pieTrapCount += item.Value; break;
                    case "Spring Trap": springTrapCount += item.Value; break;
                    case "Aaa Trap": aaaTrapCount += item.Value; break;
                    case "Spike Ball Trap": spikeballTrapCount += item.Value; break;
                    case "Pixellation Trap": pixellationTrapCount += item.Value; break;
                    case "Rail Trap": railTrapCount += item.Value; break;
                    case "Spam Trap": spamTrapCount += item.Value; break;
                    case "Syntax Jumpscare Trap": syntaxJumpscareTrapCount += item.Value; break;
                    case "Trivia Trap": triviaTrapCount += item.Value; break;
                    case "Mach Speed Trap": machSpeedTrapCount += item.Value; break;
                    case "Scott The Woz Trap": scottTrapCount += item.Value; break;
                    case "Wordle Trap": wordleTrapCount += item.Value; break;
                    case "Flood Trap": floodTrapCount += item.Value; break;
                    case "DVD Screensaver Trap": dvdScreensaverTrapCount += item.Value; break;

                    case "Gold Gem": goldGemCount += item.Value; break;
                    case "Crystals": crystalCount += item.Value * 100; break;
                    case "Extra Life": extraLifeCount += item.Value; break;
                    case "Invincibility": invincibilityCount += item.Value; break;
                    case "Wood Shield": case "Earth Shield": case "Water Shield": case "Fire Shield": case "Metal Shield": shieldCount += item.Value; break;
                    case "Powerup": powerupCount += item.Value; break;
                }
            }

            // Give all the items the server has to us.
            foreach (KeyValuePair<ArchipelagoItem, int> item in Plugin.itemQueue)
                HandleItem(item, true);

            // Clear out the text display queue.
            for (int textIndex = 0; textIndex < Plugin.TextDisplay.GetComponent<PlayerDialog>().queue.Length; textIndex++)
                Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[textIndex] = new();

            // Clear out the buffered trap queue.
            Plugin.BufferedTraps.Clear();

            // Remove any rail traps.
            Plugin.RailTrap = false;

            // Calculate the true counts for the multitude items.
            int trueGoldGemCount = goldGemCount - saveGoldGemCount;
            int trueMirrorTrapCount = mirrorTrapCount - saveMirrorTrapCount;
            int truePowerPointTrapCount = powerPointTrapCount - savePowerPointTrapCount;
            int trueZoomTrapCount = zoomTrapCount - saveZoomTrapCount;
            int truePieTrapCount = pieTrapCount - savePieTrapCount;
            int trueSpringTrapCount = springTrapCount - saveSpringTrapCount;
            int trueAaaTrapCount = aaaTrapCount - saveAaaTrapCount;
            int trueSpikeballTrapCount = spikeballTrapCount - saveSpikeballTrapCount;
            int truePixellationTrapCount = pixellationTrapCount - savePixellationTrapCount;
            int trueRailTrapCount = railTrapCount - saveRailTrapCount;
            int trueSpamTrapCount = spamTrapCount - saveSpamTrapCount;
            int trueSyntaxJumpscareTrapCount = syntaxJumpscareTrapCount - saveSyntaxJumpscareTrapCount;
            int trueTriviaTrapCount = triviaTrapCount - saveTriviaTrapCount;
            int trueMachSpeedTrapCount = machSpeedTrapCount - saveMachSpeedTrapCount;
            int trueScottTrapCount = scottTrapCount - saveScottTrapCount;
            int trueWordleTrapCount = wordleTrapCount - saveWordleTrapCount;
            int trueFloodTrapCount = floodTrapCount - saveFloodTrapCount;
            int trueDVDScreensaverTrapCount = dvdScreensaverTrapCount - saveDVDScreensaverTrapCount;
            int trueCrystalCount = crystalCount - saveCrystalCount;
            int trueExtraLifeCount = extraLifeCount - saveExtraLifeCount;
            int trueInvincibilityCount = invincibilityCount - saveInvincibilityCount;
            int trueShieldCount = shieldCount - saveShieldCount;
            int truePowerupCount = powerupCount - savePowerupCount;

            // Set the AP save item counts to the correct values.
            Plugin.save.GoldGemCount = saveGoldGemCount + trueGoldGemCount;
            Plugin.save.MirrorTrapCount = saveMirrorTrapCount + trueMirrorTrapCount;
            Plugin.save.PowerPointTrapCount = savePowerPointTrapCount + truePowerPointTrapCount;
            Plugin.save.ZoomTrapCount = saveZoomTrapCount + trueZoomTrapCount;
            Plugin.save.PieTrapCount = savePieTrapCount + truePieTrapCount;
            Plugin.save.SpringTrapCount = saveSpringTrapCount + trueSpringTrapCount;
            Plugin.save.AaaTrapCount = saveAaaTrapCount + trueAaaTrapCount;
            Plugin.save.SpikeBallTrapCount = saveSpikeballTrapCount + trueSpikeballTrapCount;
            Plugin.save.PixellationTrapCount = savePixellationTrapCount + truePixellationTrapCount;
            Plugin.save.RailTrapCount = saveRailTrapCount + trueRailTrapCount;
            Plugin.save.SpamTrapCount = saveSpamTrapCount + trueSpamTrapCount;
            Plugin.save.SyntaxJumpscareTrapCount = saveSyntaxJumpscareTrapCount + trueSyntaxJumpscareTrapCount;
            Plugin.save.TriviaTrapCount = saveTriviaTrapCount + trueTriviaTrapCount;
            Plugin.save.MachSpeedTrapCount = saveMachSpeedTrapCount + trueMachSpeedTrapCount;
            Plugin.save.ScottTrapCount = saveScottTrapCount + trueScottTrapCount;
            Plugin.save.WordleTrapCount = saveWordleTrapCount + trueWordleTrapCount;
            Plugin.save.FloodTrapCount = saveFloodTrapCount + trueFloodTrapCount;
            Plugin.save.DVDScreensaverTrapCount = saveDVDScreensaverTrapCount + trueDVDScreensaverTrapCount;
            Plugin.SpamTrapCount = trueSpamTrapCount + 1;
            Plugin.save.CrystalCount = saveCrystalCount + trueCrystalCount;
            Plugin.save.ExtraLifeCount = saveExtraLifeCount + trueExtraLifeCount;
            Plugin.save.InvincibilityCount = saveInvincibilityCount + trueInvincibilityCount;
            Plugin.save.ShieldCount = saveShieldCount + trueShieldCount;
            Plugin.save.PowerupCount = savePowerupCount + truePowerupCount;

            // Set the trap timers to the correct value.
            Plugin.MirrorTrapTimer = trueMirrorTrapCount * 30;
            Plugin.PowerPointTrapTimer = truePowerPointTrapCount * 30;
            Plugin.ZoomTrapTimer = trueZoomTrapCount * 30;
            Plugin.PixellationTrapTimer = truePixellationTrapCount * 30;
            Plugin.MachSpeedTrapTimer = trueMachSpeedTrapCount * 30;
            Plugin.ScottTrapTimer = trueScottTrapCount * 30;

            // Set our number of total gold gems to the correct value.
            FPSaveManager.totalGoldGems = fp2SaveGoldGemCount + trueGoldGemCount;

            // Set our number of total crystals to the correct value.
            FPSaveManager.totalCrystals = fp2SaveCrystalCount + trueCrystalCount;

            // If we don't actually have any extra lives, then reset the value in the player patcher.
            if (trueExtraLifeCount == 0) FPPlayerPatcher.hasBufferedExtraLives = 0;

            // If we don't actually have an invincibility, then reset the flag in the player patcher.
            if (trueInvincibilityCount == 0) FPPlayerPatcher.hasBufferedInvincibility = false;

            // If we don't actually have a shield, then reset the flag in the player patcher.
            if (trueShieldCount == 0) FPPlayerPatcher.hasBufferedShield = FPItemBoxTypes.BOX_CRATE;

            // If we don't actually have a powerup, then reset the flag in the player patcher.
            if (truePowerupCount == 0) FPPlayerPatcher.hasBufferedPowerup = false;

            // Loop through the amount of Aaa Traps we got.
            for (int trapIndex = 0; trapIndex < trueAaaTrapCount; trapIndex++)
            {
                // Loop through between 3 to 10 times.
                for (int voiceLineIndex = 0; voiceLineIndex < Plugin.rng.Next(3, 11); voiceLineIndex++)
                {
                    // Loop through each entry in the queue.
                    for (int queueIndex = 0; queueIndex < Plugin.TextDisplay.GetComponent<PlayerDialog>().queue.Length; queueIndex++)
                    {
                        // If this entry isn't populated already, then add a random line to it, mark it as active, then stop looping.
                        if (Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex].name == null || (Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex].name == string.Empty && Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex].text == string.Empty))
                        {
                            Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex] = Plugin.AaaTrapLines[Plugin.rng.Next(Plugin.AaaTrapLines.Count)];
                            Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex].active = true;
                            break;
                        }
                    }
                }
            }

            // Spawn the Scott The Woz Trap if we got one.
            if (trueScottTrapCount > 0)
            {
                if (Plugin.ScottTrap == null)
                {
                    Plugin.ScottTrap = GameObject.Instantiate(Plugin.apAssetBundle.LoadAsset<GameObject>("ScottTrap"));
                    UnityEngine.Object.DontDestroyOnLoad(Plugin.ScottTrap);
                }
            }

            // Save the two files.
            Save();
        }

        /// <summary>
        /// Handle actually receiving items from the multiworld.
        /// </summary>
        /// <param name="item">The information on this item and the quantity.</param>
        /// <param name="fromStart">Whether we're running this from the initial connection, used to stop TrapLinks.</param>
        /// <param name="trapLink">Whether or not this item came from a TrapLink.</param>
        public static void HandleItem(KeyValuePair<ArchipelagoItem, int> item, bool fromStart = false, bool trapLink = false)
        {
            switch (item.Key.ItemName)
            {
                // Test item that I can use whenever I add a new trap or something.
                // If this does anything other than the Sonic CD prototype joke in a GitHub copy, then I screwed up.
                case "Test Item": Plugin.consoleLog.LogDebug($"The programmer has a nap. Hold out! Programmer!"); break;

                // Multitude Items that simply add to the save's value.
                case "Star Card": Plugin.save.StarCardCount += item.Value; break;
                case "Time Capsule": Plugin.save.TimeCapsuleCount += item.Value; break;
                case "Battlesphere Key": Plugin.save.BattlesphereKeyCount += item.Value; break;

                // Filler Items that (mostly) activate on the player.
                case "Gold Gem":
                    Plugin.save.GoldGemCount += item.Value;
                    FPSaveManager.totalGoldGems += item.Value;
                    break;

                case "Crystals":
                    Plugin.save.CrystalCount += item.Value * 100;

                    if (FPPlayerPatcher.player != null)
                        for (int crystalIndex = 0; crystalIndex < item.Value * 100; crystalIndex++)
                            FPSaveManager.AddCrystal(FPPlayerPatcher.player);
                    else
                        FPSaveManager.totalCrystals += item.Value * 100;

                    break;

                case "Extra Life":
                    Plugin.save.ExtraLifeCount += item.Value;
                    FPPlayerPatcher.hasBufferedExtraLives += item.Value;
                    break;

                case "Invincibility":
                    Plugin.save.InvincibilityCount += item.Value;
                    FPPlayerPatcher.hasBufferedInvincibility = true;
                    break;

                case "Wood Shield":
                    Plugin.save.ShieldCount += item.Value;
                    FPPlayerPatcher.hasBufferedShield = FPItemBoxTypes.BOX_WOODSHIELD;
                    break;
                case "Earth Shield":
                    Plugin.save.ShieldCount += item.Value;
                    FPPlayerPatcher.hasBufferedShield = FPItemBoxTypes.BOX_EARTHSHIELD;
                    break;
                case "Water Shield":
                    Plugin.save.ShieldCount += item.Value;
                    FPPlayerPatcher.hasBufferedShield = FPItemBoxTypes.BOX_WATERSHIELD;
                    break;
                case "Fire Shield":
                    Plugin.save.ShieldCount += item.Value;
                    FPPlayerPatcher.hasBufferedShield = FPItemBoxTypes.BOX_FIRESHIELD;
                    break;
                case "Metal Shield":
                    Plugin.save.ShieldCount += item.Value;
                    FPPlayerPatcher.hasBufferedShield = FPItemBoxTypes.BOX_METALSHIELD;
                    break;

                case "Powerup":
                    Plugin.save.PowerupCount += item.Value;
                    FPPlayerPatcher.hasBufferedPowerup = true;
                    break;

                // Progressive Chapters, which need a for loop to make sure we get them all, then a loop through the save to find the first locked chapter and unlock it.
                case "Progressive Chapter":
                    for (int itemIndex = 0; itemIndex < item.Value; itemIndex++)
                    {
                        for (int stageIndex = 0; stageIndex < Plugin.save.StageUnlocks.Length; stageIndex++)
                        {
                            if (!Plugin.save.StageUnlocks[stageIndex])
                            {
                                switch (stageIndex)
                                {
                                    case 2:
                                        Plugin.save.StageUnlocks[2] = true;
                                        Plugin.save.StageUnlocks[3] = true;
                                        Plugin.save.StageUnlocks[4] = true;
                                        Plugin.save.StageUnlocks[5] = true;
                                        break;

                                    case 6:
                                        Plugin.save.StageUnlocks[6] = true;
                                        Plugin.save.StageUnlocks[7] = true;
                                        break;

                                    case 8:
                                        Plugin.save.StageUnlocks[8] = true;
                                        Plugin.save.StageUnlocks[9] = true;
                                        Plugin.save.StageUnlocks[10] = true;
                                        break;

                                    case 11:
                                        Plugin.save.StageUnlocks[11] = true;
                                        Plugin.save.StageUnlocks[12] = true;
                                        Plugin.save.StageUnlocks[13] = true;
                                        Plugin.save.StageUnlocks[14] = true;
                                        Plugin.save.StageUnlocks[15] = true;
                                        break;

                                    case 16:
                                        Plugin.save.StageUnlocks[16] = true;
                                        Plugin.save.StageUnlocks[17] = true;
                                        break;

                                    case 18:
                                        Plugin.save.StageUnlocks[18] = true;
                                        Plugin.save.StageUnlocks[19] = true;
                                        break;

                                    case 20:
                                        Plugin.save.StageUnlocks[20] = true;
                                        Plugin.save.StageUnlocks[21] = true;
                                        Plugin.save.StageUnlocks[22] = true;
                                        break;

                                    case 23:
                                        Plugin.save.StageUnlocks[23] = true;
                                        Plugin.save.StageUnlocks[24] = true;
                                        Plugin.save.StageUnlocks[25] = true;
                                        Plugin.save.StageUnlocks[26] = true;
                                        Plugin.save.StageUnlocks[27] = true;
                                        Plugin.save.StageUnlocks[28] = true;
                                        Plugin.save.StageUnlocks[29] = true;
                                        Plugin.save.StageUnlocks[30] = true;
                                        Plugin.save.StageUnlocks[31] = true;
                                        break;
                                }

                                break;
                            }
                        }
                    }
                    break;

                // Chapter Unlocks, which change values in the save's stage unlock array.
                case "Mystery of the Frozen North":
                    Plugin.save.StageUnlocks[2] = true;
                    Plugin.save.StageUnlocks[3] = true;
                    Plugin.save.StageUnlocks[4] = true;
                    Plugin.save.StageUnlocks[5] = true;
                    break;
                
                case "Sky Pirate Panic":
                    Plugin.save.StageUnlocks[6] = true;
                    Plugin.save.StageUnlocks[7] = true;
                    break;

                case "Enter the Battlesphere":
                    Plugin.save.StageUnlocks[8] = true;
                    Plugin.save.StageUnlocks[9] = true;
                    Plugin.save.StageUnlocks[10] = true;
                    break;

                case "Globe Opera":
                    Plugin.save.StageUnlocks[11] = true;
                    Plugin.save.StageUnlocks[12] = true;
                    Plugin.save.StageUnlocks[13] = true;
                    Plugin.save.StageUnlocks[14] = true;
                    Plugin.save.StageUnlocks[15] = true;
                    break;

                case "Justice in the Sky Paradise":
                    Plugin.save.StageUnlocks[16] = true;
                    Plugin.save.StageUnlocks[17] = true;
                    break;

                case "Robot Wars! Snake VS Tarsier":
                    Plugin.save.StageUnlocks[18] = true;
                    Plugin.save.StageUnlocks[19] = true;
                    break;

                case "Echoes of the Dragon War":
                    Plugin.save.StageUnlocks[20] = true;
                    Plugin.save.StageUnlocks[21] = true;
                    Plugin.save.StageUnlocks[22] = true;
                    break;

                case "Bakunawa":
                    Plugin.save.StageUnlocks[23] = true;
                    Plugin.save.StageUnlocks[24] = true;
                    Plugin.save.StageUnlocks[25] = true;
                    Plugin.save.StageUnlocks[26] = true;
                    Plugin.save.StageUnlocks[27] = true;
                    Plugin.save.StageUnlocks[28] = true;
                    Plugin.save.StageUnlocks[29] = true;
                    Plugin.save.StageUnlocks[30] = true;
                    Plugin.save.StageUnlocks[31] = true;
                    break;

                // Stage Unlocks, which set a single value in the save's stage unlock array.
                case "Dragon Valley": Plugin.save.StageUnlocks[0] = true; break;
                case "Shenlin Park": Plugin.save.StageUnlocks[1] = true; break;
                case "Tiger Falls": Plugin.save.StageUnlocks[2] = true; break;
                case "Robot Graveyard": Plugin.save.StageUnlocks[3] = true; break;
                case "Shade Armory": Plugin.save.StageUnlocks[4] = true; break;
                case "Snowfields": Plugin.save.StageUnlocks[5] = true; break;
                case "Avian Museum": Plugin.save.StageUnlocks[6] = true; break;
                case "Airship Sigwada": Plugin.save.StageUnlocks[7] = true; break;
                case "Phoenix Highway": Plugin.save.StageUnlocks[8] = true; break;
                case "Zao Land": Plugin.save.StageUnlocks[9] = true; break;
                case "The Battlesphere": Plugin.save.StageUnlocks[10] = true; break;
                case "Globe Opera 1": Plugin.save.StageUnlocks[11] = true; break;
                case "Globe Opera 2": Plugin.save.StageUnlocks[12] = true; break;
                case "Auditorium": Plugin.save.StageUnlocks[13] = true; break;
                case "Palace Courtyard": Plugin.save.StageUnlocks[14] = true; break;
                case "Tidal Gate": Plugin.save.StageUnlocks[15] = true; break;
                case "Sky Bridge": Plugin.save.StageUnlocks[16] = true; break;
                case "Lightning Tower": Plugin.save.StageUnlocks[17] = true; break;
                case "Zulon Jungle": Plugin.save.StageUnlocks[18] = true; break;
                case "Nalao Lake": Plugin.save.StageUnlocks[19] = true; break;
                case "Ancestral Forge": Plugin.save.StageUnlocks[20] = true; break;
                case "Magma Starscape": Plugin.save.StageUnlocks[21] = true; break;
                case "Diamond Point": Plugin.save.StageUnlocks[22] = true; break;
                case "Gravity Bubble": Plugin.save.StageUnlocks[23] = true; break;
                case "Bakunawa Chase": Plugin.save.StageUnlocks[24] = true; break;
                case "Bakunawa Rush": Plugin.save.StageUnlocks[25] = true; break;
                case "Refinery Room": Plugin.save.StageUnlocks[26] = true; break;
                case "Clockwork Arboretum": Plugin.save.StageUnlocks[27] = true; break;
                case "Inversion Dynamo": Plugin.save.StageUnlocks[28] = true; break;
                case "Lunar Cannon": Plugin.save.StageUnlocks[29] = true; break;
                case "Merga": Plugin.save.StageUnlocks[30] = true; break;

                // Chest Tracers, which just change the value of their index in the chest tracer array.
                case "Chest Tracer - Dragon Valley": Plugin.save.ChestTracers[0] = true; break;
                case "Chest Tracer - Shenlin Park": Plugin.save.ChestTracers[1] = true; break;
                case "Chest Tracer - Avian Museum": Plugin.save.ChestTracers[2] = true; break;
                case "Chest Tracer - Airship Sigwada": Plugin.save.ChestTracers[3] = true; break;
                case "Chest Tracer - Tiger Falls": Plugin.save.ChestTracers[4] = true; break;
                case "Chest Tracer - Robot Graveyard": Plugin.save.ChestTracers[5] = true; break;
                case "Chest Tracer - Shade Armory": Plugin.save.ChestTracers[6] = true; break;
                case "Chest Tracer - Phoenix Highway": Plugin.save.ChestTracers[7] = true; break;
                case "Chest Tracer - Zao Land": Plugin.save.ChestTracers[8] = true; break;
                case "Chest Tracer - Globe Opera 1": Plugin.save.ChestTracers[9] = true; break;
                case "Chest Tracer - Globe Opera 2": Plugin.save.ChestTracers[10] = true; break;
                case "Chest Tracer - Palace Courtyard": Plugin.save.ChestTracers[11] = true; break;
                case "Chest Tracer - Tidal Gate": Plugin.save.ChestTracers[12] = true; break;
                case "Chest Tracer - Zulon Jungle": Plugin.save.ChestTracers[13] = true; break;
                case "Chest Tracer - Nalao Lake": Plugin.save.ChestTracers[14] = true; break;
                case "Chest Tracer - Sky Bridge": Plugin.save.ChestTracers[15] = true; break;
                case "Chest Tracer - Lightning Tower": Plugin.save.ChestTracers[16] = true; break;
                case "Chest Tracer - Ancestral Forge": Plugin.save.ChestTracers[17] = true; break;
                case "Chest Tracer - Magma Starscape": Plugin.save.ChestTracers[18] = true; break;
                case "Chest Tracer - Gravity Bubble": Plugin.save.ChestTracers[19] = true; break;
                case "Chest Tracer - Bakunawa Rush": Plugin.save.ChestTracers[20] = true; break;
                case "Chest Tracer - Clockwork Arboretum": Plugin.save.ChestTracers[21] = true; break;
                case "Chest Tracer - Inversion Dynamo": Plugin.save.ChestTracers[22] = true; break;
                case "Chest Tracer - Lunar Cannon": Plugin.save.ChestTracers[23] = true; break;

                // The Global Chest Tracer, which simply sets all the values in the chest tracer array to true.
                case "Chest Tracer":
                    for (int tracerIndex = 0; tracerIndex < Plugin.save.ChestTracers.Length; tracerIndex++)
                        Plugin.save.ChestTracers[tracerIndex] = true;
                    break;

                // Extra Item Slots, which simply set a value in the game's actual save.
                case "Extra Item Slot": FPSaveManager.itemSlotExpansionLevel += (byte)Mathf.Clamp(item.Value, 0, 2); break;
                case "Extra Potion Slot": FPSaveManager.potionSlotExpansionLevel += (byte)Mathf.Clamp(item.Value, 0, 2); break;

                // Useful Brave Stones, which just change the value of their index in the brave stone array.
                case "Crystals to Petals": Plugin.save.BraveStones[7] = true; break;
                case "Earth Charm": Plugin.save.BraveStones[13] = true; break;
                case "Element Burst": Plugin.save.BraveStones[4] = true; break;
                case "Fire Charm": Plugin.save.BraveStones[15] = true; break;
                case "Max Life Up": Plugin.save.BraveStones[6] = true; break;
                case "Metal Charm": Plugin.save.BraveStones[16] = true; break;
                case "Payback Ring": Plugin.save.BraveStones[10] = true; break;
                case "Petal Armor": Plugin.save.BraveStones[5] = true; break;
                case "Powerup Start": Plugin.save.BraveStones[8] = true; break;
                case "Rainbow Charm": Plugin.save.BraveStones[17] = true; break;
                case "Shadow Guard": Plugin.save.BraveStones[9] = true; break;
                case "Water Charm": Plugin.save.BraveStones[14] = true; break;
                case "Wood Charm": Plugin.save.BraveStones[12] = true; break;

                // Trap Brave Stones, which set their value in the array (assuming it isn't from a TrapLink) and auto apply to the player if the option is set in the slot data.
                case "Double Damage":
                    if (!trapLink) Plugin.save.BraveStones[20] = true;
                    SendTrapLink();
                    SetTrapBraveStone(FPPowerup.DOUBLE_DAMAGE);
                    break;
                case "Expensive Stocks":
                    if (!trapLink) Plugin.save.BraveStones[19] = true;
                    SendTrapLink();
                    SetTrapBraveStone(FPPowerup.EXPENSIVE_STOCKS);
                    break;
                case "Items To Bombs":
                    if (!trapLink) Plugin.save.BraveStones[26] = true;
                    SendTrapLink();
                    SetTrapBraveStone(FPPowerup.ITEMS_TO_BOMBS);
                    break;
                case "Life Oscillation":
                    if (!trapLink) Plugin.save.BraveStones[27] = true;
                    SendTrapLink();
                    SetTrapBraveStone(FPPowerup.BIPOLAR_LIFE);
                    break;
                case "No Guarding":
                    if (!trapLink) Plugin.save.BraveStones[22] = true;
                    SendTrapLink();
                    SetTrapBraveStone(FPPowerup.NO_GUARDING);
                    break;
                case "No Petals":
                    if (!trapLink) Plugin.save.BraveStones[23] = true;
                    SendTrapLink();
                    SetTrapBraveStone(FPPowerup.NO_PETALS);
                    break;
                case "No Revivals":
                    if (!trapLink) Plugin.save.BraveStones[21] = true;
                    SendTrapLink();
                    SetTrapBraveStone(FPPowerup.NO_REVIVALS);
                    break;
                case "No Stocks":
                    if (!trapLink) Plugin.save.BraveStones[18] = true;
                    SendTrapLink();
                    SetTrapBraveStone(FPPowerup.STOCK_DRAIN);
                    break;
                case "One Hit KO":
                    if (!trapLink) Plugin.save.BraveStones[28] = true;
                    SendTrapLink();
                    SetTrapBraveStone(FPPowerup.ONE_HIT_KO);
                    break;
                case "Time Limit":
                    if (!trapLink) Plugin.save.BraveStones[24] = true;
                    SendTrapLink();
                    SetTrapBraveStone(FPPowerup.TIME_LIMIT);
                    break;

                // Potions, which just change the value of their index in the potion array.
                case "Potion - Accelerator": Plugin.save.Potions[7] = true; break;
                case "Potion - Attack Up": Plugin.save.Potions[5] = true; break;
                case "Potion - Cheaper Stocks": Plugin.save.Potions[3] = true; break;
                case "Potion - Extra Stock": Plugin.save.Potions[1] = true; break;
                case "Potion - Healing Strike": Plugin.save.Potions[4] = true; break;
                case "Potion - Strong Revivals": Plugin.save.Potions[2] = true; break;
                case "Potion - Strong Shields": Plugin.save.Potions[6] = true; break;
                case "Potion - Super Feather": Plugin.save.Potions[8] = true; break;

                // Traps.
                case "Swap Trap":
                    SendTrapLink();
                    if (FPPlayerPatcher.player != null)
                        FPPlayerPatcher.SwapTrap();
                    else
                        Plugin.BufferedTraps.Add(item.Key);
                    break;

                case "Mirror Trap":
                    SendTrapLink();
                    Plugin.MirrorTrapTimer += 30f * item.Value;
                    if (!trapLink) Plugin.save.MirrorTrapCount += item.Value;
                    break;

                case "PowerPoint Trap":
                    SendTrapLink();
                    Plugin.PowerPointTrapTimer += 30f * item.Value;
                    if (!trapLink) Plugin.save.PowerPointTrapCount += item.Value;
                    break;

                case "Zoom Trap":
                    SendTrapLink();
                    Plugin.ZoomTrapTimer += 30f * item.Value;
                    if (!trapLink) Plugin.save.ZoomTrapCount += item.Value;
                    break;

                case "Pie Trap":
                    SendTrapLink();
                    // Increment the trap count in the save.
                    if (!trapLink) Plugin.save.PieTrapCount += item.Value;

                    // Loop through to create as many pies as we received (for the lols).
                    for (int pieIndex = 0; pieIndex < item.Value; pieIndex++)
                    {
                        // Check that the player exists and that the stage has finished registering its objects.
                        if (FPPlayerPatcher.player != null && FPStage.objectsRegistered)
                        {
                            // Create a pie from the prefab and set its name to APPieTrap.
                            GameObject trapPie = GameObject.Instantiate(Plugin.apAssetBundle.LoadAsset<GameObject>("PieTrap"));
                            trapPie.name = "APPieTrap";
                        }
                        else
                            Plugin.BufferedTraps.Add(item.Key);
                    }
                    break;

                case "Spring Trap":
                    SendTrapLink();
                    // Increment the trap count in the save.
                    if (!trapLink) Plugin.save.SpringTrapCount += item.Value;

                    // Loop through to create as many springs as we received (for the lols).
                    for (int springIndex = 0; springIndex < item.Value; springIndex++)
                    {
                        // Check that the player exists and that the stage has finished registering its objects.
                        if (FPPlayerPatcher.player != null && FPStage.objectsRegistered)
                        {
                            // Create a spring from the prefab, set its name to APSpringTrap and slap it atop the player.
                            GameObject trapSpring = GameObject.Instantiate(Plugin.apAssetBundle.LoadAsset<GameObject>("SpringTrap"));
                            trapSpring.name = "APSpringTrap";
                            trapSpring.transform.position = new(FPPlayerPatcher.player.position.x, FPPlayerPatcher.player.position.y - 32, 0);

                            // If the player is facing right, then flip this spring to face left.
                            if (FPPlayerPatcher.player.direction == FPDirection.FACING_RIGHT)
                            {
                                trapSpring.GetComponent<Spring>().direction = FPDirection.FACING_LEFT;
                                trapSpring.transform.localScale = new(-1, 1, 1);
                            }
                        }
                        else
                            Plugin.BufferedTraps.Add(item.Key);
                    }
                    break;

                case "Aaa Trap":
                    SendTrapLink();
                    // Increment the trap count in the save.
                    if (!trapLink) Plugin.save.AaaTrapCount += item.Value;

                    // Loop through based on the amount of traps.
                    for (int trapIndex = 0; trapIndex < item.Value; trapIndex++)
                    {
                        // Loop through between 3 to 10 times.
                        for (int voiceLineIndex = 0; voiceLineIndex < Plugin.rng.Next(3, 11); voiceLineIndex++)
                        {
                            // Loop through each entry in the queue.
                            for (int queueIndex = 0; queueIndex < Plugin.TextDisplay.GetComponent<PlayerDialog>().queue.Length; queueIndex++)
                            {
                                // If this entry isn't populated already, then add a random line to it, mark it as active, then stop looping.
                                if (Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex].name == null || (Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex].name == string.Empty && Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex].text == string.Empty))
                                {
                                    Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex] = Plugin.AaaTrapLines[Plugin.rng.Next(Plugin.AaaTrapLines.Count)];
                                    Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex].active = true;
                                    break;
                                }
                            }
                        }
                    }
                    break;

                case "Spike Ball Trap":
                    SendTrapLink();
                    if (!trapLink) Plugin.save.SpikeBallTrapCount += item.Value;
                    // Check that the player exists and that the stage has finished registering its objects.
                    if (FPPlayerPatcher.player != null && FPStage.objectsRegistered)
                    {
                        for (int spikeBallIndex = 0; spikeBallIndex < item.Value; spikeBallIndex++)
                        {
                            SpawnSpikeBall(new(FPCamera.stageCamera.left, FPPlayerPatcher.player.transform.position.y, FPPlayerPatcher.player.transform.position.z), 10f);
                            SpawnSpikeBall(new(FPCamera.stageCamera.left, FPPlayerPatcher.player.transform.position.y + 64, FPPlayerPatcher.player.transform.position.z), 10f);
                            SpawnSpikeBall(new(FPCamera.stageCamera.left, FPPlayerPatcher.player.transform.position.y + 128, FPPlayerPatcher.player.transform.position.z), 10f);
                            SpawnSpikeBall(new(FPCamera.stageCamera.left, FPPlayerPatcher.player.transform.position.y + 192, FPPlayerPatcher.player.transform.position.z), 10f);
                            SpawnSpikeBall(new(FPCamera.stageCamera.right, FPPlayerPatcher.player.transform.position.y, FPPlayerPatcher.player.transform.position.z), -10f);
                            SpawnSpikeBall(new(FPCamera.stageCamera.right, FPPlayerPatcher.player.transform.position.y + 64, FPPlayerPatcher.player.transform.position.z), -10f);
                            SpawnSpikeBall(new(FPCamera.stageCamera.right, FPPlayerPatcher.player.transform.position.y + 128, FPPlayerPatcher.player.transform.position.z), -10f);
                            SpawnSpikeBall(new(FPCamera.stageCamera.right, FPPlayerPatcher.player.transform.position.y + 192, FPPlayerPatcher.player.transform.position.z), -10f);
                        }
                    }
                    else
                        Plugin.BufferedTraps.Add(item.Key);
                    break;

                case "Pixellation Trap":
                    SendTrapLink();
                    Plugin.PixellationTrapTimer += 30f * item.Value;
                    if (!trapLink) Plugin.save.PixellationTrapCount += item.Value;
                    break;

                case "Rail Trap":
                    SendTrapLink();
                    Plugin.RailTrap = true;
                    if (!trapLink) Plugin.save.RailTrapCount += item.Value;
                    break;

                case "Spam Trap":
                    SendTrapLink();
                    Plugin.SpamTrapCount += item.Value * 7;
                    if (!fromStart) SpawnSpamTrap();
                    if (!trapLink) Plugin.save.SpamTrapCount += item.Value;
                    break;

                case "Syntax Jumpscare Trap":
                    SendTrapLink();
                    if (!fromStart) SpawnSyntaxJumpscare();
                    if (!trapLink) Plugin.save.SyntaxJumpscareTrapCount += item.Value;
                    break;

                case "Trivia Trap":
                    SendTrapLink();
                    if (!trapLink) Plugin.save.TriviaTrapCount += item.Value;
                    if (!Plugin.TriviaTrap && !Plugin.WordleTrap && FPPlayerPatcher.player != null && FPStage.objectsRegistered)
                    {
                        Plugin.TriviaTrap = true;
                        GameObject triviaTrap = GameObject.Instantiate(Plugin.apAssetBundle.LoadAsset<GameObject>("TriviaTrap"));
                        triviaTrap.AddComponent<TriviaTrap>();
                    }
                    else
                        Plugin.BufferedTraps.Add(item.Key);
                    break;

                case "Mach Speed Trap":
                    SendTrapLink();
                    Plugin.MachSpeedTrapTimer += 30f * item.Value;
                    if (!trapLink) Plugin.save.MachSpeedTrapCount += item.Value;
                    break;

                case "Scott The Woz Trap":
                    SendTrapLink();
                    Plugin.ScottTrapTimer += 30f * item.Value;

                    if (Plugin.ScottTrap == null)
                    {
                        Plugin.ScottTrap = GameObject.Instantiate(Plugin.apAssetBundle.LoadAsset<GameObject>("ScottTrap"));
                        UnityEngine.Object.DontDestroyOnLoad(Plugin.ScottTrap);
                    }
                    if (!trapLink) Plugin.save.ScottTrapCount += item.Value;
                    break;

                case "Wordle Trap":
                    SendTrapLink();
                    if (!trapLink) Plugin.save.WordleTrapCount += item.Value;
                    if (!Plugin.WordleTrap && !Plugin.TriviaTrap && FPPlayerPatcher.player != null && FPStage.objectsRegistered)
                    {
                        Plugin.WordleTrap = true;
                        GameObject wordle = GameObject.Instantiate(Plugin.apAssetBundle.LoadAsset<GameObject>("WordleTrap"));
                        wordle.AddComponent<WordleTrap>();
                    }
                    else
                        Plugin.BufferedTraps.Add(item.Key);
                    break;

                case "Flood Trap":
                    SendTrapLink();
                    if (FPPlayerPatcher.player != null && FPStage.objectsRegistered)
                    {
                        // Select a random water colour.
                        UnityEngine.Color waterColour = new((float)Plugin.rng.NextDouble(), (float)Plugin.rng.NextDouble(), (float)Plugin.rng.NextDouble());

                        // Create the flood trap prefab.
                        GameObject floodTrap = GameObject.Instantiate(Plugin.apAssetBundle.LoadAsset<GameObject>("Flood Trap"), new(0, FPCamera.stageCamera.bottom, 0), Quaternion.identity);

                        // Set the water's colour.
                        FPWaterSurface waterScript = floodTrap.GetComponent<FPWaterSurface>();
                        waterScript.surfaceLineColor = new(waterColour.r, waterColour.g, waterColour.b, waterScript.surfaceLineColor.a);
                        waterScript.surfaceColor = new(waterColour.r * 0.9f, waterColour.g * 0.9f, waterColour.b * 0.9f, waterScript.surfaceColor.a);
                        waterScript.deepColor = new(waterColour.r * 0.75f, waterColour.g * 0.75f, waterColour.b * 0.75f, waterScript.deepColor.a);
                        SpriteRenderer surfaceTop = floodTrap.transform.GetChild(0).GetComponent<SpriteRenderer>();
                        surfaceTop.color = new(waterColour.r * 0.9f, waterColour.g * 0.9f, waterColour.b * 0.9f, surfaceTop.color.a);
                        SpriteRenderer line = surfaceTop.transform.GetChild(0).GetComponent<SpriteRenderer>();
                        line.color = new(waterColour.r * 0.9f, waterColour.g * 0.9f, waterColour.b * 0.9f, line.color.a);

                        // Add the movement script to the object.
                        FloodTrapMovement script = floodTrap.AddComponent<FloodTrapMovement>();
                        script.yTarget = FPCamera.stageCamera.top;
                    }
                    else
                        Plugin.BufferedTraps.Add(item.Key);

                    break;

                case "DVD Screensaver Trap":
                    SendTrapLink();
                    if (!fromStart)
                    {
                        // Create and position the DVD Screensaver Trap's game object, setting its layer to 5 (the UI layer).
                        GameObject dvdLogo = new("DVD_Screensaver");
                        dvdLogo.transform.position = new(320, -180);
                        dvdLogo.layer = 5;

                        // Add the sprite renderer and script.
                        dvdLogo.AddComponent<SpriteRenderer>().sprite = Plugin.apAssetBundle.LoadAsset<Sprite>("dvd_screensaver_trap");
                        dvdLogo.AddComponent<DVDScreensaver>();

                        // Flag the DVD Screensaver object as one that should persist through loading screens.
                        UnityEngine.Object.DontDestroyOnLoad(dvdLogo);
                    }
                    if (!trapLink) Plugin.save.DVDScreensaverTrapCount += item.Value;
                    break;

                // Sonic mod compatibility Chaos Emeralds.
                case "Red Chaos Emerald": Plugin.save.SonicChaosEmeralds[0] = true; break;
                case "Blue Chaos Emerald": Plugin.save.SonicChaosEmeralds[1] = true; break;
                case "Yellow Chaos Emerald": Plugin.save.SonicChaosEmeralds[2] = true; break;
                case "Green Chaos Emerald": Plugin.save.SonicChaosEmeralds[3] = true; break;
                case "White Chaos Emerald": Plugin.save.SonicChaosEmeralds[4] = true; break;
                case "Cyan Chaos Emerald": Plugin.save.SonicChaosEmeralds[5] = true; break;
                case "Purple Chaos Emerald": Plugin.save.SonicChaosEmeralds[6] = true; break;

                // Potion Seller mod compatibility items.
                case "Potion - Hover": Plugin.save.PotionSellerPotions[0] = true; break;
                case "Potion - Energy": Plugin.save.PotionSellerPotions[1] = true; break;
                case "Potion - Resonance": Plugin.save.PotionSellerPotions[2] = true; break;
                case "Angel Tear": Plugin.save.PotionSellerBraveStones[0] = true; break;
                case "Turtle Godshell": Plugin.save.PotionSellerBraveStones[1] = true; break;
                case "Tinker Glove": Plugin.save.PotionSellerBraveStones[2] = true; break;
                case "Pheonix Tonic": Plugin.save.PotionSellerBraveStones[3] = true; break;
                case "Warpstone": Plugin.save.PotionSellerBraveStones[4] = true; break;
                case "Guardian Charm": Plugin.save.PotionSellerBraveStones[6] = true; break;
                case "Bomb Magnet": Plugin.save.PotionSellerBraveStones[9] = true; break; // Can't realistically do the things that the Potion Seller mod does to add the bombs.
                case "Ninja Garb": Plugin.save.PotionSellerBraveStones[10] = true; break;
                case "Ice Crown": Plugin.save.PotionSellerBraveStones[11] = true; break;
                case "Magic Compass": Plugin.save.PotionSellerBraveStones[14] = true; break;

                // Potion Seller mod compatibility items (Traps)
                case "Invisibility Cloak":
                    if (!trapLink) Plugin.save.PotionSellerBraveStones[12] = true;
                    SendTrapLink();
                    SetTrapBraveStone((FPPowerup)95);
                    break;
                case "Madstone":
                    if (!trapLink) Plugin.save.PotionSellerBraveStones[5] = true;
                    SendTrapLink();
                    SetTrapBraveStone((FPPowerup)88);
                    break;
                case "Explosive Finale": // Doesn't have the sound.
                    if (!trapLink) Plugin.save.PotionSellerBraveStones[7] = true;
                    SendTrapLink();
                    SetTrapBraveStone((FPPowerup)90);
                    break;
                case "Idol of Greed":
                    if (!trapLink) Plugin.save.PotionSellerBraveStones[8] = true;
                    SendTrapLink();
                    SetTrapBraveStone((FPPowerup)91);
                    break;
                case "Gravity Boots":
                    if (!trapLink) Plugin.save.PotionSellerBraveStones[13] = true;
                    SendTrapLink();
                    SetTrapBraveStone((FPPowerup)96);
                    break;

                // Lightning mod compatibility item.
                case "Step Booster": Plugin.save.LightningStepBooster = true; break;

                // Unhandled items, throw an error into the console.
                default: Plugin.consoleLog.LogError($"Item Type '{item.Key.ItemName}' (sent by '{item.Key.Source}' {item.Value} time(s)) not yet handled!"); return;
            }

            // If this is a chest tracer and the player is active, then recreate the tracers.
            if (item.Key.ItemName.StartsWith("Chest Tracer") && FPPlayerPatcher.player != null)
                FPPlayerPatcher.CreateChestTracers();

            // Check if the Weapon's Core access flag isn't set and that we have enough items to access it.
            if (!Plugin.save.WeaponsCoreAccess && Plugin.save.StarCardCount >= 32)
            {
                // Determine if the Bakunawa chapter is unlocked (and if Weapon's Core is the goal, if we have enough Time Capsules).
                bool shouldPlay = true;
                if ((long)Plugin.slotData["chapters"] != 2 && !Plugin.save.StageUnlocks[23])
                    shouldPlay = false;
                if ((long)Plugin.slotData["goal"] == 1 && Plugin.save.TimeCapsuleCount < 13)
                    shouldPlay = false;

                // Check if we should play the Weapon's Core lines.
                if (shouldPlay)
                {
                    // Loop through each entry in the text display's queue (minus one, as we need to add two entries at once).
                    for (int queueIndex = 0; queueIndex < Plugin.TextDisplay.GetComponent<PlayerDialog>().queue.Length - 1; queueIndex++)
                    {
                        // If this entry isn't populated already, then set it and the next one to the Weapon's Core unlock lines, mark them as active and stop looping.
                        if (Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex].name == null || (Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex].name == string.Empty && Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex].text == string.Empty))
                        {
                            Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex] = Plugin.WeaponsCoreUnlockLines[0];
                            Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex + 1] = Plugin.WeaponsCoreUnlockLines[1];
                            Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex].active = true;
                            Plugin.TextDisplay.GetComponent<PlayerDialog>().queue[queueIndex + 1].active = true;
                            break;
                        }
                    }

                    // Set the flag so this only happens once.
                    Plugin.save.WeaponsCoreAccess = true;
                }
            }

            // Save the two files.
            Save();

            void SetTrapBraveStone(FPPowerup item)
            {
                // Check that we have the trap brave stones option enabled or this was a TrapLink and that the player actually exists.
                if (((long)Plugin.slotData["trap_stones"] != 0 || trapLink) && FPPlayerPatcher.player != null)
                {
                    // If this Brave Stone is already equipped on the player, then don't add a second copy of it.
                    if (FPPlayerPatcher.player.powerups.Contains(item))
                        return;

                    // Check if we should add this item and bail out if we shouldn't.
                    bool shouldAdd = true;
                    if (item == (FPPowerup)96 && (FPPlayerPatcher.player.characterID == (FPCharacterID)FP2Lib.Player.PlayerHandler.GetPlayableCharaByUid("k24.sonic").id || FPPlayerPatcher.player.characterID == (FPCharacterID)FP2Lib.Player.PlayerHandler.GetPlayableCharaByUid("k24.tails").id))
                        shouldAdd = false; // The Potion Seller's Gravity Boots cause Sonic to get stuck in the Spin Dash state due to how it works. Tails can get out of it, but its still clunky, so ignore him too.

                    if (!shouldAdd)
                        return;

                    // Add this item to the player.
                    FPPlayerPatcher.player.powerups = [.. FPPlayerPatcher.player.powerups.AddItem(item)];

                    // Apply extra edits for items that need them.
                    switch (item)
                    {
                        case FPPowerup.STOCK_DRAIN: FPPlayerPatcher.player.lives = 0; break;
                        case FPPowerup.ONE_HIT_KO: FPPlayerPatcher.player.health = 0; break;

                        case FPPowerup.EXPENSIVE_STOCKS:
                            FPPlayerPatcher.player.extraLifeCost += 250;
                            FPPlayerPatcher.player.crystals += 250;
                            break;

                        case FPPowerup.TIME_LIMIT:
                            // Find the HUD that we need to attach the timer to.
                            FPHudMaster hud = UnityEngine.GameObject.FindObjectOfType<FPHudMaster>();

                            // Check that the HUD actually exists.
                            if (hud != null)
                            {
                                // Check that this stage isn't set to only show health.
                                if (!hud.onlyShowHealth)
                                {
                                    // Don't bother spawning the timer if the limit's already been passed.
                                    if (FPSaveManager.GetStageParTime(FPStage.currentStage.stageID) - (FPStage.currentStage.minutes * 6000 + FPStage.currentStage.seconds * 100 + FPStage.currentStage.milliSeconds) < 0)
                                    {
                                        Plugin.sentMessageQueue.Add("But the Time Limit has already elapsed.");
                                        return;
                                    }

                                    // Instantiate the time limit prefab from the HUD and parent it to it, offseting its position by the HUD's own.
                                    GameObject timeLimit = UnityEngine.GameObject.Instantiate(hud.pfHudTimeLimit);
                                    timeLimit.transform.position = new(timeLimit.transform.position.x + hud.transform.position.x, timeLimit.transform.position.y + hud.transform.position.y, timeLimit.transform.position.z + hud.transform.position.z);
                                    timeLimit.transform.parent = hud.transform;

                                    // Update the HUD's reference to the bar.
                                    Traverse.Create(hud).Field("hudTimeLimitBar").SetValue(timeLimit);

                                    // Set up an array of positions for the digits, as well as an array to store them.
                                    float[] xPositions = [83, 93, 109, 119, 135, 145];
                                    FPHudDigit[] hudTimeLimit = new FPHudDigit[6];

                                    // Loop through the six digits in the timer.
                                    for (int digitIndex = 0; digitIndex <= 5; digitIndex++)
                                    {
                                        // Instantiate the time limit digit prefab from the HUD and parent it to it, offseting the Y position by the HUD's own.
                                        timeLimit = UnityEngine.GameObject.Instantiate(hud.pfHudTimeLimitDigit, new Vector3(xPositions[digitIndex], hud.transform.position.y - 62f, 0f), default);
                                        timeLimit.transform.parent = hud.transform;

                                        // Add this digit to our array.
                                        hudTimeLimit[digitIndex] = timeLimit.GetComponent<FPHudDigit>();
                                    }

                                    // Set the HUD's digit array to our one.
                                    Traverse.Create(hud).Field("hudTimeLimit").SetValue(hudTimeLimit);

                                    // Set the HUD's countdown threshold.
                                    Traverse.Create(hud).Field("countdownThreshold").SetValue(2000);
                                }
                            }
                            break;

                        case (FPPowerup)91: // Potion Seller Idol of Greed.
                            // Only change the player's health values if they don't already have the One Hit KO Brave Stone.
                            if (!FPPlayerPatcher.player.powerups.Contains(FPPowerup.ONE_HIT_KO))
                            {
                                FPPlayerPatcher.player.healthMax--;
                                FPPlayerPatcher.player.health = Math.Min(FPPlayerPatcher.player.health, FPPlayerPatcher.player.healthMax);
                            }
                            break;
                    }
                }
            }

            void SendTrapLink()
            {
                // If we don't have TrapLink enabled, we're doing the initial connection or this item is FROM a TrapLink, then don't send any TrapLink packets.
                if ((long)Plugin.slotData["trap_link"] == 0 || fromStart || trapLink)
                    return;

                // Create a packet for this TrapLink and send it out.
                BouncePacket packet = new()
                {
                    Tags = ["TrapLink"],
                    Data = new()
                        {
                            { "time", (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds },
                            { "source", Plugin.session.Players.GetPlayerName(Plugin.session.ConnectionInfo.Slot) },
                            { "trap_name", item.Key.ItemName }
                        }
                };
                Plugin.EnqueueBounce(packet);
            }
        }

        /// <summary>
        /// Checks if a location exists in the multiworld.
        /// </summary>
        public static bool CheckLocationExists(long locationIndex) => locationIndex != -1 && Plugin.session.Locations.AllLocations.Contains(locationIndex);

        /// <summary>
        /// Get the name of the active character.
        /// </summary>
        /// <returns>The character name.</returns>
        public static string GetPlayer()
        {
            // Determine our character ID.
            int character = (int)FPSaveManager.character;

            // Replace our character ID with the active player if they exist.
            if (FPPlayerPatcher.player != null)
                character = (int)FPPlayerPatcher.player.characterID;

            switch ((FPCharacterID)character)
            {
                // Return a vanilla character's name.
                case FPCharacterID.LILAC: return "Lilac";
                case FPCharacterID.CAROL: case FPCharacterID.BIKECAROL: return "Carol";
                case FPCharacterID.MILLA: return "Milla";
                case FPCharacterID.NEERA: return "Neera";

                // If we're none of the vanilla characters, then look for our current ID in FP2Lib's list and return their name.
                default:
                    foreach (PlayableChara chara in PlayerHandler.PlayableChars.Values)
                        if (chara.id == (int)FPSaveManager.character)
                            return chara.Name;

                    // If even that failed to turn up a name, then return a generic one.
                    return "Somebody we have no knowledge of";
            }
        }

        public static void SpawnSpikeBall(Vector3 position, float velocity)
        {
            // Create a spikeball from the prefab.
            GameObject trapSpikeBall = GameObject.Instantiate(Plugin.apAssetBundle.LoadAsset<GameObject>("SpikeBallTrap"));

            // Set the spikeball's name.
            trapSpikeBall.name = "APSpikeBallTrap";
            
            // Set the position and x velocity.
            trapSpikeBall.transform.position = position;
            trapSpikeBall.GetComponent<MacerBall>().velocity.x = velocity;

            // Set the explode timer.
            trapSpikeBall.GetComponent<MacerBall>().explodeTimer = Plugin.rng.Next(120, 241);

            // Make the spikeball rebound when hitting the player.
            trapSpikeBall.GetComponent<MacerBall>().reboundOnHit = true;
        }

        /// <summary>
        /// Converts a file path to a URL so that Unity's audio loader can get it, taken from https://github.com/Kuborros/MusicReplacer/blob/master/MusicReplacer/Plugin.cs#L30.
        /// </summary>
        /// <param name="filePath">The path to the file we're wanting to load.</param>
        /// <returns>The "URL" of the file.</returns>
        public static string FilePathToFileUrl(string filePath)
        {
            StringBuilder uri = new();
            foreach (char v in filePath)
            {
                if ((v >= 'a' && v <= 'z') || (v >= 'A' && v <= 'Z') || (v >= '0' && v <= '9') ||
                  v == '+' || v == '/' || v == ':' || v == '.' || v == '-' || v == '_' || v == '~' ||
                  v > '\xFF')
                {
                    uri.Append(v);
                }
                else if (v == Path.DirectorySeparatorChar || v == Path.AltDirectorySeparatorChar)
                {
                    uri.Append('/');
                }
                else
                {
                    uri.Append(string.Format("%{0:X2}", (int)v));
                }
            }
            if (uri.Length >= 2 && uri[0] == '/' && uri[1] == '/') // UNC path
                uri.Insert(0, "file:");
            else
                uri.Insert(0, "file:///");
            return uri.ToString();
        }

        /// <summary>
        /// Creates the Spam Trap object.
        /// </summary>
        public static void SpawnSpamTrap()
        {
            // Instantiate the prefab from the asset bundle.
            GameObject spamTrap = GameObject.Instantiate(Plugin.apAssetBundle.LoadAsset<GameObject>("SpamTrap"));

            // Pick a random position for the trap to appear on screen.
            spamTrap.transform.position = new(Plugin.rng.Next(377), -Plugin.rng.Next(200), 0);

            // Add the actual script to the object.
            spamTrap.AddComponent<SpamTrap>().debugTrap = false;

            // Make sure the spam trap persists through scene changes.
            UnityEngine.Object.DontDestroyOnLoad(spamTrap);
        }

        /// <summary>
        /// Creates the Spam Trap object.
        /// </summary>
        public static void SpawnSyntaxJumpscare()
        {
            // Instantiate the prefab from the asset bundle.
            GameObject syntaxJumpscare = GameObject.Instantiate(Plugin.apAssetBundle.LoadAsset<GameObject>("SyntaxJumpscare"));

            // Add the actual script to the object.
            syntaxJumpscare.AddComponent<SyntaxJumpscare>();

            // Make sure the spam trap persists through scene changes.
            UnityEngine.Object.DontDestroyOnLoad(syntaxJumpscare);
        }

        /// <summary>
        /// Parses a randomly selected DKC2 trivia database file.
        /// https://github.com/TheLX5/DKC2-Trivia/tree/master
        /// </summary>
        /// <param name="questionFile">The question file we're parsing.</param>
        public static void ParseQuestionDatabase(string questionFile)
        {
            // Set up a list of questions.
            List<DKCQuestion> questions = [];

            // Read the question file into a string array.
            string[] questionDatabase = File.ReadAllLines(questionFile);

            // Ignore this file if it doesn't starter with the PARSER: line.
            if (!questionDatabase[0].StartsWith("PARSER: "))
            {
                Plugin.consoleLog.LogError($"DKC2 Trivia Database file '{questionFile}' doesn't start with a PARSER: line! Ignoring.");
                return;
            }

            // Parse this question file's game and author.
            string game = questionDatabase[1].Substring(questionDatabase[1].IndexOf(' ') + 1);
            string author = questionDatabase[2].Substring(questionDatabase[2].IndexOf(' ') + 1);

            // Set up a question and the values to determine what we're parsing.
            DKCQuestion questionEntry = new() { Author = author };
            bool parsingQuestion = true;
            bool parsingAnswers = false;

            // Loop through the question database file, starting from line 4 to bypass the header and first divider.
            for (int questionDatabaseIndex = 4; questionDatabaseIndex < questionDatabase.Length; questionDatabaseIndex++)
            {
                // Check if this line is a --- terminator.
                if (questionDatabase[questionDatabaseIndex] == "---")
                {
                    // Trim out any extra spaces.
                    questionEntry.Question = Regex.Replace(questionEntry.Question, @"\s+", " ");
                    questionEntry.Question = questionEntry.Question.Trim();

                    // Save our current question.
                    questions.Add(questionEntry);

                    // Reset the question and parsing values.
                    questionEntry = new() { Author = author };
                    parsingQuestion = true;
                    parsingAnswers = false;

                    // Skip the rest of the loop.
                    continue;
                }

                // If this line starts with ANSWERS: (feels safer to check that than an equal value?) then switch to parsing answers and skip the rest of the loop.
                if (questionDatabase[questionDatabaseIndex].StartsWith("ANSWERS:"))
                {
                    parsingQuestion = false;
                    parsingAnswers = true;
                    continue;
                }

                // Read the question difficulty.
                if (parsingQuestion && questionDatabase[questionDatabaseIndex].StartsWith("QUESTION: "))
                    questionEntry.Difficulty = questionDatabase[questionDatabaseIndex].Split(' ')[1].ToUpper();

                // Parse each line of the question.
                if (parsingQuestion && !questionDatabase[questionDatabaseIndex].StartsWith("QUESTION: "))
                    questionEntry.Question += $"{questionDatabase[questionDatabaseIndex]} ";

                // Parse each answer of the question, removing the DKC2 line break trick.
                if (parsingAnswers)
                {
                    string answer = questionDatabase[questionDatabaseIndex];
                    answer = answer.Replace("°", " ");
                    answer = Regex.Replace(answer, @"\s+", " ");
                    answer = answer.Trim();
                    questionEntry.Answers.Add(answer);
                }
            }

            // Store these questions, either appending it to an existing entry or creating a new one.
            if (Plugin.TriviaGames.ContainsKey(game)) Plugin.TriviaGames[game].AddRange(questions);
            else Plugin.TriviaGames.Add(game, questions);
        }
    
        public static void SetupRemotePlayers()
        {
            // Clear out the remote player objects so they can be recreated.
            foreach (var obj in Plugin.remotePlayerObjects)
                GameObject.Destroy(obj.Value);
            Plugin.remotePlayerObjects.Clear();

            // Loop through each player in this multiworld.
            foreach (PlayerInfo? player in Plugin.session.Players.AllPlayers)
            {
                // Ignore this player if they're us.
                if (player.Slot == Plugin.session.ConnectionInfo.Slot)
                    continue;

                // Check that this player is a Freedom Planet 2 player like us.
                if (player.Game == "Freedom Planet 2")
                {
                    // Instantiate the RemotePlayer prefab from the AssetBundle, setting its name to FP2_PlayerSlot followed by the player's slot number.
                    GameObject remotePlayer = GameObject.Instantiate(Plugin.apAssetBundle.LoadAsset<GameObject>("RemotePlayer"));
                    remotePlayer.name = $"FP2_PlayerSlot{player.Slot}";

                    // Set the text above the player's head to the player's name.
                    remotePlayer.transform.GetChild(1).GetComponent<TextMesh>().text = player.Name;

                    // Move this player off the screen to hide them.
                    remotePlayer.transform.position = new(-240, 240);

                    // Add the RemotePlayer script.
                    remotePlayer.AddComponent<RemotePlayer>();

                    // Flag this player as an object that should persist between loads.
                    UnityEngine.Object.DontDestroyOnLoad(remotePlayer);

                    // Add an entry for this player's slot index and the created object to the remote players dictionary.
                    Plugin.remotePlayerObjects.Add(player.Slot, remotePlayer);

                    // Set up an event handler to listen to changes in this player's data.
                    Plugin.session.DataStorage[$"FP2_PlayerSlot{player.Slot}"].OnValueChanged += Plugin.RemotePlayerChanged;
                }
            }
        }
    }
}

/// <summary>
/// Extension to shuffle an array, sourced from: https://discussions.unity.com/t/clever-way-to-shuffle-a-list-t-in-one-line-of-c-code/535113/2
/// </summary>
public static class IListExtensions
{
    /// <summary>
    /// Shuffles the element order of the specified list.
    /// </summary>
    public static void Shuffle<T>(this IList<T> ts)
    {
        var count = ts.Count;
        var last = count - 1;
        for (var i = 0; i < last; ++i)
        {
            var r = UnityEngine.Random.Range(i, count);
            var tmp = ts[i];
            ts[i] = ts[r];
            ts[r] = tmp;
        }
    }
}