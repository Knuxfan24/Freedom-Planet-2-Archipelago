// TODO: Could be cool to colour the text red for out of logic items and yellow for glitched logic items. Probably out of scope for 1.0 though.
namespace Freedom_Planet_2_Archipelago.CustomData
{
    internal class MenuArchipealgoTracker : MonoBehaviour
    {
        private FPObjectState state;
        private MenuOption[] menuOptions;
        private SpriteRenderer[][] pfSpriteRenderers;
        private MenuText[][] pfMenuTexts;
        private readonly float upperFullVisibilityValue = -98;
        private readonly float upperNoVisibilityOffset = 26;
        private readonly float lowerFullVisibilityValue = -228;
        private readonly float lowerNoVisibilityOffset = -26;
        private float yButtonShift;
        private float yCursorTarget;
        private GameObject scrollbar;
        private readonly float scrollbarMaxDistance = -118;
        private float scrollbarStart;
        public MenuWorldMapConfirm sourceMenu;
        private int menuSelection = 0;
        private int lastSettingMenuSelection;
        private bool menuSelectionChanged;
        private bool movedToCloseThisFrame;
        private bool movedToCloseWithCancel;
        private float genericTimer = 0f;
        private string? stage;
        private List<MenuOption> options = [];
        private UnityEngine.Color[] optionColours = [];

        private void Start()
        {
            // Get the stage name from the previous menu's ID.
            switch (sourceMenu.selectedStageID)
            {
                case 1: stage = "Dragon Valley"; break;
                case 2: stage = "Shenlin Park"; break;
                case 3: stage = "Avian Museum"; break;
                case 4: if (sourceMenu.selectedStageType == FPMapLocationType.STAGE) stage = "Airship Sigwada"; else stage = "The Battlesphere"; break;
                case 5: stage = "Tiger Falls"; break;
                case 6: stage = "Robot Graveyard"; break;
                case 7: stage = "Shade Armory"; break;
                case 8: stage = "Snowfields"; break;
                case 9: stage = "Phoenix Highway"; break;
                case 10: stage = "Zao Land"; break;
                case 11: stage = "Globe Opera 1"; break;
                case 12: stage = "Globe Opera 2"; break;
                case 13: stage = "Auditorium"; break;
                case 14: stage = "Palace Courtyard"; break;
                case 15: stage = "Tidal Gate"; break;
                case 16: stage = "Zulon Jungle"; break;
                case 17: stage = "Nalao Lake"; break;
                case 18: stage = "Sky Bridge"; break;
                case 19: stage = "Lightning Tower"; break;
                case 20: stage = "Ancestral Forge"; break;
                case 21: stage = "Magma Starscape"; break;
                case 22: stage = "Diamond Point"; break;
                case 23: stage = "Gravity Bubble"; break;
                case 24: stage = "Bakunawa Rush"; break;
                case 25: stage = "Refinery Room"; break;
                case 26: stage = "Clockwork Arboretum"; break;
                case 27: stage = "Inversion Dynamo"; break;
                case 28: stage = "Lunar Cannon"; break;
                case 29: stage = "Merga"; break;
                case 32: stage = "Bakunawa Chase"; break;
            }

            // If we somehow don't have a stage, then exit.
            if (stage == null)
            {
                sourceMenu?.targetMenu = null;
                state = State_Exit;
                return;
            }

            // Update the header with the stage name and get all of the stage's locations.
            transform.GetChild(3).GetComponent<TextMesh>().text = $"{stage.ToUpper()} LOCATIONS";
            GetLocations(stage);

            // Add the close button to the options list, then assign it to the array.
            options.Add(transform.GetChild(0).GetComponent<MenuOption>());
            menuOptions = [.. options];

            // Get the scrollbar object.
            scrollbar = transform.GetChild(1).gameObject;

            // Create the arrays for the visual elements.
            pfSpriteRenderers = new SpriteRenderer[menuOptions.Length - 1][];
            pfMenuTexts = new MenuText[menuOptions.Length - 1][];
            optionColours = new UnityEngine.Color[menuOptions.Length - 1];

            // Loop through and get the slider elements for each option.
            for (int optionIndex = 0; optionIndex < menuOptions.Length; optionIndex++)
            {
                // Disable this option's highlight.
                menuOptions[optionIndex].textbox?.SetActive(false);

                // Get the sprite renderers and option labels for the actual options (ignoring the last one, which is the close button).
                if (optionIndex < menuOptions.Length - 1)
                {
                    pfSpriteRenderers[optionIndex] = menuOptions[optionIndex].gameObject.GetComponentsInChildren<SpriteRenderer>(true);
                    pfMenuTexts[optionIndex] = menuOptions[optionIndex].gameObject.GetComponentsInChildren<MenuText>(true);
                    optionColours[optionIndex] = UnityEngine.Color.white;
                }
            }

            // Set the scrollbar's start position to its current location, assuming it exists.
            if (scrollbar != null)
                scrollbarStart = scrollbar.transform.localPosition.y;

            // Set up the transparency for the options in the list, update the menu's position and the slider values.
            UpdateMenuPosition();
            for (int optionIndex = 0; optionIndex < menuOptions.Length - 1; optionIndex++)
                UpdateMenuOptionTransparency(optionIndex);
            UpdateSliders();

            // Go to the main state.
            state = State_Main;
        }

        private int GetSelectedButtonIndexAmongActive()
        {
            int selectedIndex = 0;

            for (int i = 0; i < menuOptions.Length - 1 && i < menuSelection; i++)
                if (menuOptions[i].gameObject.activeSelf)
                    selectedIndex++;

            return selectedIndex;
        }

        private void UpdateMenuOptionTransparency(int selectionIndex)
        {
            if (0 > selectionIndex || selectionIndex >= menuOptions.Length - 1)
                return;

            // Get this option's y position and set up an alpha value for it.
            float optionYPosition = menuOptions[selectionIndex].transform.localPosition.y;
            float alpha = 1f;

            // Calculate the alpha value for this option.
            if (upperFullVisibilityValue < optionYPosition)
                alpha = (!(upperFullVisibilityValue + upperNoVisibilityOffset <= optionYPosition)) ? (1f - (upperFullVisibilityValue - optionYPosition) / (0f - upperNoVisibilityOffset)) : 0f;
            else if (optionYPosition < lowerFullVisibilityValue)
                alpha = (!(lowerFullVisibilityValue + lowerNoVisibilityOffset >= optionYPosition)) ? (1f - (lowerFullVisibilityValue - optionYPosition) / (0f - lowerNoVisibilityOffset)) : 0f;

            // Update each sprite renderer's colour with the calculated alpha value.
            for (int spriteIndex = 0; spriteIndex < pfSpriteRenderers[selectionIndex].Length; spriteIndex++)
                if (!(menuOptions[selectionIndex].textbox == pfSpriteRenderers[selectionIndex][spriteIndex].gameObject))
                    pfSpriteRenderers[selectionIndex][spriteIndex].color = new UnityEngine.Color(pfSpriteRenderers[selectionIndex][spriteIndex].color.r, pfSpriteRenderers[selectionIndex][spriteIndex].color.g, pfSpriteRenderers[selectionIndex][spriteIndex].color.b, alpha);

            // Update each text mesh's colour with the calculated alpha value.
            for (int textMeshIndex = 0; textMeshIndex < pfMenuTexts[selectionIndex].Length; textMeshIndex++)
            {
                // Get this option's text mesh if we haven't already.
                if (pfMenuTexts[selectionIndex][textMeshIndex].textMesh == null) pfMenuTexts[selectionIndex][textMeshIndex].GetTextMesh();

                // Update the mesh's colour value.
                pfMenuTexts[selectionIndex][textMeshIndex].textMesh.color = new UnityEngine.Color(optionColours[selectionIndex].r, optionColours[selectionIndex].g, optionColours[selectionIndex].b, alpha);
            }
        }

        private void Update()
        {
            if (FPStage.state != FPStageState.STATE_PAUSED && state != new FPObjectState(State_Exit))
                FPStage.UpdateMenuInput();

            if (FPStage.objectsRegistered && state != null)
                state();
        }

        private void State_Main()
        {
            // Reset the selection changed and moved to close flags.
            menuSelectionChanged = false;
            movedToCloseThisFrame = false;

            // Scroll through the options.
            if (FPStage.menuInput.up)
            {
                // Set the flag telling the rest of the code that we've changed selection.
                menuSelectionChanged = true;

                // If we're on the close button, then check if we need to move back to a specific option or just decrement the selection value,
                if (menuSelection == menuOptions.Length - 1)
                {
                    if (movedToCloseWithCancel)
                    {
                        menuSelection = lastSettingMenuSelection;
                        movedToCloseWithCancel = false;
                    }
                    else
                    {
                        menuSelection--;
                    }
                }

                // If we're not on the close button, then just decrement the selection value.
                else
                {
                    lastSettingMenuSelection = menuSelection;
                    menuSelection--;
                }

                // Loop the selection round if it goes below 0.
                if (menuSelection < 0)
                    menuSelection = menuOptions.Length - 1;

                // Play the menu move sound.
                FPAudio.PlayMenuSfx(1);
            }
            else if (FPStage.menuInput.down)
            {
                // Set the flag telling the rest of the code that we've changed selection.
                menuSelectionChanged = true;

                // If we're on the close button, then check if we need to move back to a specific option or just increment the selection value,
                if (menuSelection >= menuOptions.Length - 1)
                {
                    if (movedToCloseWithCancel)
                    {
                        menuSelection = lastSettingMenuSelection;
                        movedToCloseWithCancel = false;
                    }
                    else
                    {
                        menuSelection = 0;
                    }
                }

                // If we're not on the close button, then just increment the selection value.
                else
                {
                    if (menuSelection < menuOptions.Length - 1)
                        lastSettingMenuSelection = menuSelection;

                    menuSelection++;
                }

                // Loop the selection round if it goes above the maximum.
                if (menuSelection > menuOptions.Length - 1)
                    menuSelection = menuOptions.Length - 1;

                // Play the menu move sound.
                FPAudio.PlayMenuSfx(1);
            }

            // If cancel is pressed and we're not highlighting the close button, then move to it and set the delay values.
            else if (FPStage.menuInput.cancel && menuSelection < menuOptions.Length - 1)
            {
                menuSelectionChanged = true;
                lastSettingMenuSelection = menuSelection;
                menuSelection = menuOptions.Length - 1;
                movedToCloseWithCancel = true;
                movedToCloseThisFrame = true;
                FPAudio.PlayMenuSfx(1);
            }

            // Update the displayed slider values and option labels.
            UpdateSliders();

            // Check if we're pressing the close button and exit out of the menu if so.
            if (menuSelection == menuOptions.Length - 1 && (FPStage.menuInput.confirm || FPStage.menuInput.cancel) && !movedToCloseThisFrame)
            {
                sourceMenu?.targetMenu = null;
                state = State_Exit;
                FPAudio.PlayMenuSfx(2);
            }

            // Update all the option positions.
            UpdateMenuPosition();
        }

        public void State_Exit()
        {
            // Calculate a yOffset and move the menu down by it.
            float yOffset = 5f * FPStage.frameScale;
            base.transform.localPosition = new Vector3(base.transform.localPosition.x, (base.transform.localPosition.y * (yOffset - 1f) - 360f) / yOffset, base.transform.localPosition.z);
            
            // Increment the timer, destroying this menu when it reaches 30.
            genericTimer += FPStage.deltaTime;
            if (genericTimer > 30f)
                UnityEngine.Object.Destroy(base.gameObject);
        }

        private void UpdateMenuPosition()
        {
            // Toggle the selected flag on the options depending on menu selection.
            for (int optionIndex = 0; optionIndex < menuOptions.Length; optionIndex++)
                menuOptions[optionIndex].selected = optionIndex == menuSelection;

            // Set the target for the cursor to the y position of the selected option.
            yCursorTarget = menuOptions[menuSelection].transform.localPosition.y;

            // Check if we don't have the close button highlighted.
            if (menuSelection < menuOptions.Length - 1)
            {
                // Update the yButtonShift and yCursorTarget values based on the full visibility values.
                if (yCursorTarget < lowerFullVisibilityValue)
                {
                    if (menuSelectionChanged)
                        yButtonShift += lowerFullVisibilityValue - yCursorTarget;

                    yCursorTarget = lowerFullVisibilityValue;
                }
                if (yCursorTarget > upperFullVisibilityValue)
                {
                    if (menuSelectionChanged)
                        yButtonShift += upperFullVisibilityValue - yCursorTarget;

                    yCursorTarget = upperFullVisibilityValue;
                }
            }

            // Check that the Y Button Shift is larger than 0.
            if (Mathf.Abs(yButtonShift) > 0f)
            {
                // Set the Y Offset for this option, recalculating it if Y Button Shift is at least 0.25.
                float yOffset = yButtonShift;
                if (Mathf.Abs(yButtonShift) >= 0.25f)
                {
                    float multipliedFrameScale = 5f * FPStage.frameScale;
                    yOffset = yButtonShift * (multipliedFrameScale - 1f) / multipliedFrameScale;
                }

                // Update this option's position on the screen.
                for (int optionIndex = 0; optionIndex < menuOptions.Length - 1; optionIndex++)
                {
                    menuOptions[optionIndex].transform.localPosition = new Vector3(menuOptions[optionIndex].transform.localPosition.x, menuOptions[optionIndex].transform.localPosition.y + yOffset, menuOptions[optionIndex].transform.localPosition.z);
                    menuOptions[optionIndex].start.y += yOffset;
                    UpdateMenuOptionTransparency(optionIndex);
                }

                // Decrement yOffset from Y Button Shift.
                yButtonShift -= yOffset;
            }
        }

        /// <summary>
        /// Moves the sliders to the appropriate position and updates the displayed option value.
        /// </summary>
        private void UpdateSliders()
        {
            // Move the scroll bar using the original game's maths.
            if (scrollbar != null && 0 <= menuSelection && menuSelection < menuOptions.Length - 1)
                scrollbar.transform.localPosition = new Vector3(scrollbar.transform.localPosition.x, scrollbarStart + scrollbarMaxDistance * ((float)GetSelectedButtonIndexAmongActive() / (float)Mathf.Max(menuOptions.Length - 2, 1)), scrollbar.transform.localPosition.z);
        }
        
        private void GetLocations(string stageName)
        {
            // Get the hidden template option.
            GameObject template = transform.GetChild(transform.childCount - 1).gameObject;
            
            void AddHeader(string headerString)
            {
                // Clone the template, giving it a name of Header and activating it.
                GameObject header = GameObject.Instantiate(template);
                header.name = "Header";
                header.SetActive(true);

                // Parent the header to the menu and offset its y position by the amount of already existing options, multiplied by 26.
                header.transform.parent = transform;
                header.transform.localPosition = new(header.transform.localPosition.x, header.transform.localPosition.y - (26 * options.Count));

                // Update the text and center it.
                header.transform.GetChild(0).GetComponent<TextMesh>().text = $"---{headerString}---";
                header.transform.GetChild(0).GetComponent<TextMesh>().anchor = TextAnchor.MiddleCenter;
                header.transform.GetChild(0).transform.localPosition = new(256, 10, -4);

                // Disable the AP logo.
                header.transform.GetChild(2).GetComponent<SpriteRenderer>().enabled = false;

                // Add this header to the options list.
                options.Add(header.GetComponent<MenuOption>());
            }

            // Set up a value to hold our location indices.
            #pragma warning disable IDE0059 // Unnecessary assignment of a value, this actually DOES need to start as -1.
            long locationIndex = -1;
            #pragma warning restore IDE0059

            // Add the Stage Clears header.
            AddHeader("Stage Clears");

            // Check if the highlighted stage is the Battlesphere, as we handle that differently.
            if (stageName == "The Battlesphere")
            {
                // Gets the four clear locations for each challenge.
                void BattlesphereLocation(string challengeName)
                {
                    locationIndex = Plugin.session.Locations.GetLocationIdFromName("Freedom Planet 2", $"{challengeName}"); AddLocation($"{challengeName}");
                    locationIndex = Plugin.session.Locations.GetLocationIdFromName("Freedom Planet 2", $"{challengeName} - Rainbow S-Rank"); AddLocation($"{challengeName} - Rainbow S-Rank");
                    locationIndex = Plugin.session.Locations.GetLocationIdFromName("Freedom Planet 2", $"{challengeName} - S-Rank"); AddLocation($"{challengeName} - S-Rank");
                    locationIndex = Plugin.session.Locations.GetLocationIdFromName("Freedom Planet 2", $"{challengeName} - A-Rank"); AddLocation($"{challengeName} - A-Rank");
                }

                // Pass each Battlesphere challenge into the location method.
                BattlesphereLocation("Beginner's Gauntlet");
                BattlesphereLocation("Battlebot Battle Royale");
                BattlesphereLocation("Hero Battle Royale");
                BattlesphereLocation("Kalaw's Challenge");
                BattlesphereLocation("Army of One");
                BattlesphereLocation("Ring-Out Challenge");
                BattlesphereLocation("Flip Fire Gauntlet");
                BattlesphereLocation("Vanishing Maze");
                BattlesphereLocation("Mondo Condo");
                BattlesphereLocation("Birds of Prey");
                BattlesphereLocation("Battlebot Revenge");
                BattlesphereLocation("Mach Speed Melee");
                BattlesphereLocation("Galactic Rumble");
                BattlesphereLocation("Stop and Go");
                BattlesphereLocation("Mecha Madness");
                BattlesphereLocation("Rolling Thunder");
                BattlesphereLocation("Blast from the Past");
                BattlesphereLocation("Bubble Battle");

                // If the Item Box sanity option is on, then handle adding those locations to the list too.
                if ((long)Plugin.slotData["item_boxes"] != 0)
                {
                    // Add the Item Boxes header and store how many options we have after doing so.
                    AddHeader("Item Boxes");
                    int preItemBoxOptionCount = options.Count;

                    BattlesphereItemBoxes(ItemBoxLists.Battlesphere1);
                    BattlesphereItemBoxes(ItemBoxLists.Battlesphere2);
                    BattlesphereItemBoxes(ItemBoxLists.Battlesphere3);
                    BattlesphereItemBoxes(ItemBoxLists.Battlesphere4);
                    BattlesphereItemBoxes(ItemBoxLists.Battlesphere5);
                    BattlesphereItemBoxes(ItemBoxLists.Battlesphere6);
                    BattlesphereItemBoxes(ItemBoxLists.Battlesphere7);
                    BattlesphereItemBoxes(ItemBoxLists.Battlesphere8);
                    BattlesphereItemBoxes(ItemBoxLists.BattlesphereArena);

                    // If we haven't added any options, then remove the header.
                    if (options.Count == preItemBoxOptionCount)
                    {
                        GameObject.Destroy(options[options.Count - 1].gameObject);
                        options.RemoveAt(options.Count - 1);
                    }
                }

                void BattlesphereItemBoxes(Dictionary<string, Vector2> bsItemBoxes)
                {
                    // Loop through each entry in this Battlesphere Item Box dictionary and get the location index for them.
                    foreach (KeyValuePair<string, Vector2> itemBox in bsItemBoxes)
                    {
                        locationIndex = Plugin.session.Locations.GetLocationIdFromName("Freedom Planet 2", itemBox.Key);
                        AddLocation(itemBox.Key);
                    }
                }
            }
            else
            {
                // Get the location indices for this stage's clear checks.
                locationIndex = Plugin.session.Locations.GetLocationIdFromName("Freedom Planet 2", $"{stageName} - Clear"); AddLocation($"{stageName} - Clear");
                locationIndex = Plugin.session.Locations.GetLocationIdFromName("Freedom Planet 2", $"{stageName} - Rainbow S-Rank"); AddLocation($"{stageName} - Rainbow S-Rank");
                locationIndex = Plugin.session.Locations.GetLocationIdFromName("Freedom Planet 2", $"{stageName} - S-Rank"); AddLocation($"{stageName} - S-Rank");
                locationIndex = Plugin.session.Locations.GetLocationIdFromName("Freedom Planet 2", $"{stageName} - A-Rank"); AddLocation($"{stageName} - A-Rank");

                // Add the chests if we have them enabled.
                if ((long)Plugin.slotData["chests"] != 0)
                {
                    // Add the Chests header and store how many options we have after doing so.
                    AddHeader("Chests");
                    int preChestOptionCount = options.Count;

                    // Loop through for the chests (we do up to 8 because Tidal Gate has that many).
                    for (int chestIndex = 0; chestIndex <= 8; chestIndex++)
                    {
                        // If this index is 0, then check for Chest without a number (for stages with only a single chest).
                        if (chestIndex == 0)
                        {
                            locationIndex = Plugin.session.Locations.GetLocationIdFromName("Freedom Planet 2", $"{stageName} - Chest");
                            AddLocation($"{stageName} - Chest");
                        }
                        else
                        {
                            locationIndex = Plugin.session.Locations.GetLocationIdFromName("Freedom Planet 2", $"{stageName} - Chest {chestIndex}");
                            AddLocation($"{stageName} - Chest {chestIndex}");
                        }
                    }

                    // If we haven't added any options, then remove the header.
                    if (options.Count == preChestOptionCount)
                    {
                        GameObject.Destroy(options[options.Count - 1].gameObject);
                        options.RemoveAt(options.Count - 1);
                    }
                }

                // If the Item Box sanity option is on, then handle adding those locations to the list too.
                if ((long)Plugin.slotData["item_boxes"] != 0)
                {
                    Dictionary<string, Vector2>? ItemBoxes = null;

                    switch (stageName)
                    {
                        case "Dragon Valley": ItemBoxes = ItemBoxLists.DragonValley; break;
                        case "Shenlin Park": ItemBoxes = ItemBoxLists.ShenlinPark; break;
                        case "Avian Museum": ItemBoxes = ItemBoxLists.AvianMuseum; break;
                        case "Airship Sigwada": ItemBoxes = ItemBoxLists.AirshipSigwada; break;
                        case "Tiger Falls": ItemBoxes = ItemBoxLists.TigerFalls; break;
                        case "Robot Graveyard": ItemBoxes = ItemBoxLists.RobotGraveyard; break;
                        case "Shade Armory": ItemBoxes = ItemBoxLists.ShadeArmory; break;
                        case "Snowfields": ItemBoxes = ItemBoxLists.Snowfields; break;
                        case "Phoenix Highway": ItemBoxes = ItemBoxLists.PhoenixHighway; break;
                        case "Zao Land": ItemBoxes = ItemBoxLists.ZaoLand; break;
                        case "Globe Opera 1": ItemBoxes = ItemBoxLists.GlobeOpera1; break;
                        case "Globe Opera 2": ItemBoxes = ItemBoxLists.GlobeOpera2; break;
                        case "Palace Courtyard": ItemBoxes = ItemBoxLists.PalaceCourtyard; break;
                        case "Tidal Gate": ItemBoxes = ItemBoxLists.TidalGate; break;
                        case "Zulon Jungle": ItemBoxes = ItemBoxLists.ZulonJungle; break;
                        case "Nalao Lake": ItemBoxes = ItemBoxLists.NalaoLake; break;
                        case "Sky Bridge": ItemBoxes = ItemBoxLists.SkyBridge; break;
                        case "Lightning Tower": ItemBoxes = ItemBoxLists.LightningTower; break;
                        case "Ancestral Forge": ItemBoxes = ItemBoxLists.AncestralForge; break;
                        case "Magma Starscape": ItemBoxes = ItemBoxLists.MagmaStarscape; break;
                        case "Gravity Bubble": ItemBoxes = ItemBoxLists.GravityBubble; break;
                        case "Bakunawa Rush": ItemBoxes = ItemBoxLists.BakunawaRush; break;
                        case "Clockwork Arboretum": ItemBoxes = ItemBoxLists.ClockworkArboretum; break;
                        case "Inversion Dynamo": ItemBoxes = ItemBoxLists.InversionDynamo; break;
                        case "Lunar Cannon": ItemBoxes = ItemBoxLists.LunarCannon; break;
                    }

                    // If we have an Item Box dictionary, then loop through each entry in it and get the location index for them.
                    if (ItemBoxes != null)
                    {
                        // Add the Item Boxes header and store how many options we have after doing so.
                        AddHeader("Item Boxes");
                        int preItemBoxOptionCount = options.Count;

                        foreach (var itemBox in ItemBoxes)
                        {
                            // Get the location index for this chest index.
                            locationIndex = Plugin.session.Locations.GetLocationIdFromName("Freedom Planet 2", itemBox.Key);
                            AddLocation(itemBox.Key);
                        }

                        // If we haven't added any options, then remove the header.
                        if (options.Count == preItemBoxOptionCount)
                        {
                            GameObject.Destroy(options[options.Count - 1].gameObject);
                            options.RemoveAt(options.Count - 1);
                        }
                    }
                }
            }

            // If the enemy sanity option is on, then handle adding those locations to the list too.
            if ((long)Plugin.slotData["enemies"] != 0)
            {
                // Add the Enemies header and store how many options we have after doing so.
                AddHeader("Enemies");
                int preEnemyOptionCount = options.Count;

                // Loop through the enemy dictionary and add them to the list if this stage's name appears in their array entry.
                foreach (KeyValuePair<string, string[]> enemy in EnemyStages.Enemies)
                {
                    if (enemy.Value.Contains(stageName))
                    {
                        locationIndex = Plugin.session.Locations.GetLocationIdFromName("Freedom Planet 2", enemy.Key);
                        AddLocation(enemy.Key);
                    }
                }

                // If we haven't added any options, then remove the header.
                if (options.Count == preEnemyOptionCount)
                {
                    GameObject.Destroy(options[options.Count - 1].gameObject);
                    options.RemoveAt(options.Count - 1);
                }
            }

            // If the boss sanity option is on, then handle adding those locations to the list too.
            if ((long)Plugin.slotData["bosses"] != 0)
            {
                // Add the Bosses header and store how many options we have after doing so.
                AddHeader("Bosses");
                int preEnemyOptionCount = options.Count;

                // Loop through the enemy dictionary and add them to the list if this stage's name appears in their array entry.
                foreach (KeyValuePair<string, string[]> boss in EnemyStages.Bosses)
                {
                    if (boss.Value.Contains(stageName))
                    {
                        locationIndex = Plugin.session.Locations.GetLocationIdFromName("Freedom Planet 2", boss.Key);
                        AddLocation(boss.Key);
                    }
                }

                // If we haven't added any options, then remove the header.
                if (options.Count == preEnemyOptionCount)
                {
                    GameObject.Destroy(options[options.Count - 1].gameObject);
                    options.RemoveAt(options.Count - 1);
                }
            }

            void AddLocation(string locationName)
            {
                // Check that this location exists in the multiworld.
                if (Helpers.CheckLocationExists(locationIndex))
                {
                    // Clone the template, giving it a name of the location index and activating it.
                    GameObject option = GameObject.Instantiate(template);
                    option.name = $"Location{locationIndex}";
                    option.SetActive(true);

                    // Parent the option to the menu and offset its y position by the amount of already existing options, multiplied by 26.
                    option.transform.parent = transform;
                    option.transform.localPosition = new(option.transform.localPosition.x, option.transform.localPosition.y - (26 * options.Count));

                    // Set this option's text to the location name.
                    option.transform.GetChild(0).GetComponent<TextMesh>().text = locationName;

                    // If this location has already been checked, then light up the AP logo.
                    if (Plugin.session.Locations.AllLocationsChecked.Contains(locationIndex))
                        option.transform.GetChild(2).GetComponent<FPHudDigit>().SetDigitValue(1);

                    // Add this location to the options list.
                    options.Add(option.GetComponent<MenuOption>());
                }
            }
        }
    }
}
