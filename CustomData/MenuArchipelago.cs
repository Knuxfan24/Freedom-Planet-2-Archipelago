// TODO: Make better icons for some options.
namespace Freedom_Planet_2_Archipelago.CustomData
{
    public class MenuArchipelago : MonoBehaviour
    {
        private FPObjectState state;
        private MenuCursor cursor;
        private MenuOption[] menuOptions;
        private GameObject[] pfSliderBar;
        private MenuText[] pfSliderText;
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
        public MenuSettings sourceMenu;
        public bool infoActive;
        private int menuSelection = 0;
        private int lastSettingMenuSelection;
        private bool menuSelectionChanged;
        private bool movedToCloseThisFrame;
        private bool movedToCloseWithCancel;

        private void Start()
        {
            // Create the menuOptions array, the menu options in the prefab are specifically placed as the first children of the root object, while the OK button is the last one.
            menuOptions =
            [
                transform.GetChild(0).GetComponent<MenuOption>(),
                transform.GetChild(1).GetComponent<MenuOption>(),
                transform.GetChild(2).GetComponent<MenuOption>(),
                transform.GetChild(3).GetComponent<MenuOption>(),
                transform.GetChild(4).GetComponent<MenuOption>(),
                transform.GetChild(5).GetComponent<MenuOption>(),
                transform.GetChild(6).GetComponent<MenuOption>(),
                transform.GetChild(7).GetComponent<MenuOption>(),
                transform.GetChild(8).GetComponent<MenuOption>(),
                transform.GetChild(9).GetComponent<MenuOption>(),
                transform.GetChild(10).GetComponent<MenuOption>(),
                transform.GetChild(11).GetComponent<MenuOption>(),
                transform.GetChild(12).GetComponent<MenuOption>(),
                transform.GetChild(13).GetComponent<MenuOption>(),
                transform.GetChild(transform.childCount - 1).GetComponent<MenuOption>(),
            ];

            // Get the scrollbar and cursor objects, both at the end of the child list so any future options can be smoothly added above.
            scrollbar = transform.GetChild(transform.childCount - 2).gameObject;
            cursor = transform.GetChild(transform.childCount - 3).GetComponent<MenuCursor>();

            // Create the arrays for the visual elements.
            pfSliderBar = new GameObject[menuOptions.Length - 1];
            pfSliderText = new MenuText[menuOptions.Length - 1];
            pfSpriteRenderers = new SpriteRenderer[menuOptions.Length - 1][];
            pfMenuTexts = new MenuText[menuOptions.Length - 1][];
            
            // Loop through and get the slider elements for each option.
            for (int optionIndex = 0; optionIndex < menuOptions.Length; optionIndex++)
            {
                // Get this option's slider.
                Transform slider = menuOptions[optionIndex].transform.Find("slider");
                if (slider != null)
                    pfSliderBar[optionIndex] = slider.gameObject;

                // Get this option's slider label.
                Transform sliderLabel = menuOptions[optionIndex].transform.Find("slidertext");
                if (sliderLabel != null)
                    pfSliderText[optionIndex] = sliderLabel.GetComponent<MenuText>();

                // Disable this option's highlight.
                menuOptions[optionIndex].textbox?.SetActive(false);

                // Get the sprite renderers and option labels for the actual options (ignoring the last one, which is the close button).
                if (optionIndex < menuOptions.Length - 1)
                {
                    pfSpriteRenderers[optionIndex] = menuOptions[optionIndex].gameObject.GetComponentsInChildren<SpriteRenderer>(true);
                    pfMenuTexts[optionIndex] = menuOptions[optionIndex].gameObject.GetComponentsInChildren<MenuText>(true);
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

            // Update the cursor's position.
            cursor.transform.position = new Vector3(menuOptions[menuSelection].transform.position.x - 24f, yCursorTarget, menuOptions[menuSelection].transform.position.z);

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
                pfMenuTexts[selectionIndex][textMeshIndex].textMesh.color = new UnityEngine.Color(pfSpriteRenderers[selectionIndex][textMeshIndex].color.r, pfSpriteRenderers[selectionIndex][textMeshIndex].color.g, pfSpriteRenderers[selectionIndex][textMeshIndex].color.b, alpha);
            }
        }

        private void Update()
        {
            if (FPStage.state != FPStageState.STATE_PAUSED)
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

            // Check if the confirm button is pressed and the quit button isn't selected.
            else if (FPStage.menuInput.confirm && menuSelection < menuOptions.Length - 1)
            {
                // Create the info panel and add the script to it, setting the source menu to this settings menu.
                GameObject infoMenu = GameObject.Instantiate(Plugin.apAssetBundle.LoadAsset<GameObject>("APConfigDescription"));
                var infoScript = infoMenu.AddComponent<MenuArchipelagoInfo>();
                infoScript.sourceMenu = this;

                // Set the flag for the info panel being active.
                infoActive = true;

                // Play the menu selection sound.
                FPAudio.PlayMenuSfx(2);

                // Move this menu off screen and change to the waiting state.
                this.transform.position = new Vector3(0f, -9999f, 0f);
                state = State_WaitForMenu;

                // Set the info panel's info string based on the selected menu option.
                switch (menuSelection)
                {
                    case 0: infoScript.info = "Overrides the DeathLink setting in the player YAML."; break;
                    case 1: infoScript.info = "Overrides the RingLink setting in the player YAML."; break;
                    case 2: infoScript.info = "Overrides the TrapLink setting in the player YAML."; break;
                    case 3: infoScript.info = "Overrides the DamageLink setting in the player YAML."; break;
                    case 4: infoScript.info = "Overrides the KnockbackLink setting in the player YAML."; break;
                    case 5: infoScript.info = "Allows other Freedom Planet 2 players in the multiworld session to visually appear if in the same level."; break;
                    case 6: infoScript.info = "Pipes the Archipelago chat through to the game using cutscene text boxes.\n\nValid options are:\nDisabled - No chat messages will appear in game.\nChat Messages Only - Only messages from other players will appear in game.\nFull - All messages, including location checks and hints, will appear in game."; break;
                    case 7: infoScript.info = "Sends out hints for items that can be purchased in the shops.\n\nValid options are:\nDisabled - Will never send hints from the shop.\nProgressive Items Only - Will only send hints for items that are tagged as progression.\nAll - Every item in the shop will be hinted."; break;
                    case 8: infoScript.info = "Who's name should be displayed in the Shop.\n\nValid options are:\nNone - Doesn't display any name in the shop, like in the vanilla game.\nUs - Displays our own name.\nAnyone - Displays a random player's name."; break;
                    case 9: infoScript.info = "The maximum difficulty level that the Trivia Trap can choose for its question."; break;
                    case 10: infoScript.info = "How much information should be given when viewing an item in the shop or end of stage Star Card.\n\nValid options are:\nFull - Displays everything.\nFlags - Displays whether the item is progression or a trap.\nHidden - Only displays the name of the item's owner.\nNothing - No information is given about the item."; break;
                    case 11: infoScript.info = "Displays the sprite for the item that will be given for opening a Chest or breaking an Item Box, adhering to the setting of Item Information."; break;
                    case 12: infoScript.info = "Makes clearing a level in Fists of Frogs (accessible in the map's pause menu) send a random location hint."; break;
                    case 13: infoScript.info = "Makes most text act like it does in the Super Mario 64 Archipelago, where certain characters are missing and thus replaced by whatever the previous character was."; break;

                    // This should never appear. If it does then I fucked up.
                    default: infoScript.info = "The programmer has a nap. Hold out! Programmer!"; break;
                }

                // Don't bother running the rest of this now that the menu is off screen.
                return;
            }

            // Change the options when right or left are pressed.
            if (FPStage.menuInput.right)
            {
                switch (menuSelection)
                {
                    case 0: // DeathLink Override.
                        if (Plugin.configDeathLinkOverride.Value < 2)
                        {
                            Plugin.configDeathLinkOverride.Value++;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 1: // RingLink Override.
                        if (Plugin.configRingLinkOverride.Value < 1)
                        {
                            Plugin.configRingLinkOverride.Value++;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 2: // TrapLink Override.
                        if (Plugin.configTrapLinkOverride.Value < 1)
                        {
                            Plugin.configTrapLinkOverride.Value++;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 3: // DamageLink Override.
                        if (Plugin.configDamageLinkOverride.Value < 1)
                        {
                            Plugin.configDamageLinkOverride.Value++;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 4: // Knockback Override.
                        if (Plugin.configKnockbackLinkOverride.Value < 1)
                        {
                            Plugin.configKnockbackLinkOverride.Value++;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 5: // Remote Players.
                        if (!Plugin.configRemotePlayers.Value)
                        {
                            Plugin.configRemotePlayers.Value = true;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 6: // Chat Piping.
                        if (Plugin.configChat.Value < 2)
                        {
                            Plugin.configChat.Value++;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 7: // Shop Hints.
                        if (Plugin.configShopHints.Value < 2)
                        {
                            Plugin.configShopHints.Value++;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 8: // Shop Owner.
                        if (Plugin.configShopOwner.Value < 2)
                        {
                            Plugin.configShopOwner.Value++;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 9: // Trivia Trap Difficulty.
                        if (Plugin.configTriviaDifficulty.Value < 2)
                        {
                            Plugin.configTriviaDifficulty.Value++;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 10: // Item Information.
                        if (Plugin.configItemInfo.Value < 3)
                        {
                            Plugin.configItemInfo.Value++;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 11: // Item Box/Chest Display.
                        if (!Plugin.configItemBoxDisplay.Value)
                        {
                            Plugin.configItemBoxDisplay.Value = true;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 12: // Fists of Frog Hints.
                        if (!Plugin.configFoFHints.Value)
                        {
                            Plugin.configFoFHints.Value = true;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 13: // Super Mario 64 Text.
                        if (!Plugin.configSM64Text.Value)
                        {
                            Plugin.configSM64Text.Value = true;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                }
            }
            else if (FPStage.menuInput.left)
            {
                switch (menuSelection)
                {
                    case 0: // DeathLink Override.
                        if (Plugin.configDeathLinkOverride.Value > -1)
                        {
                            Plugin.configDeathLinkOverride.Value--;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 1: // RingLink Override.
                        if (Plugin.configRingLinkOverride.Value > -1)
                        {
                            Plugin.configRingLinkOverride.Value--;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 2: // TrapLink Override.
                        if (Plugin.configTrapLinkOverride.Value > -1)
                        {
                            Plugin.configTrapLinkOverride.Value--;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 3: // DamageLink Override.
                        if (Plugin.configDamageLinkOverride.Value > -1)
                        {
                            Plugin.configDamageLinkOverride.Value--;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 4: // KnockbackLink Override.
                        if (Plugin.configKnockbackLinkOverride.Value > -1)
                        {
                            Plugin.configKnockbackLinkOverride.Value--;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 5: // Remote Players.
                        if (Plugin.configRemotePlayers.Value)
                        {
                            Plugin.configRemotePlayers.Value = false;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 6: // Chat Piping.
                        if (Plugin.configChat.Value > 0)
                        {
                            Plugin.configChat.Value--;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 7: // Shop Hints.
                        if (Plugin.configShopHints.Value > 0)
                        {
                            Plugin.configShopHints.Value--;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 8: // Shop Owner.
                        if (Plugin.configShopOwner.Value > 0)
                        {
                            Plugin.configShopOwner.Value--;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 9: // Trivia Trap Difficulty.
                        if (Plugin.configTriviaDifficulty.Value > 0)
                        {
                            Plugin.configTriviaDifficulty.Value--;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 10: // Item Information.
                        if (Plugin.configItemInfo.Value > 0)
                        {
                            Plugin.configItemInfo.Value--;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 11: // Item Box/Chest Display.
                        if (Plugin.configItemBoxDisplay.Value)
                        {
                            Plugin.configItemBoxDisplay.Value = false;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 12: // Fists of Frog Hints.
                        if (Plugin.configFoFHints.Value)
                        {
                            Plugin.configFoFHints.Value = false;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                    case 13: // Super Mario 64 Text.
                        if (Plugin.configSM64Text.Value)
                        {
                            Plugin.configSM64Text.Value = false;
                            FPAudio.PlayMenuSfx(11);
                            cursor.Refresh(20f);
                        }
                        break;
                }
            }

            // Update the displayed slider values and option labels.
            UpdateSliders();

            // Check if we're pressing the close button.
            if (menuSelection == menuOptions.Length - 1 && (FPStage.menuInput.confirm || FPStage.menuInput.cancel) && !movedToCloseThisFrame)
            {
                // Move the source menu back onto the screen.
                sourceMenu?.transform.localPosition = new Vector3(0f, 0f, 0f);

                // Get our slot's tags.
                List<string> tags = [.. Plugin.session.ConnectionInfo.Tags];

                // Toggle the various link settings.
                ToggleLinks(Plugin.configDeathLinkOverride.Value, "death_link", Plugin.SlotDataDeathLink, "DeathLink");
                ToggleLinks(Plugin.configRingLinkOverride.Value, "ring_link", Plugin.SlotDataRingLink, "RingLink");
                ToggleLinks(Plugin.configTrapLinkOverride.Value, "trap_link", Plugin.SlotDataTrapLink, "TrapLink");
                ToggleLinks(Plugin.configDamageLinkOverride.Value, "damage_link", Plugin.SlotDataDamageLink, "SharedDamage");
                ToggleLinks(Plugin.configKnockbackLinkOverride.Value, "knockback_link", Plugin.SlotDataKnockbackLink, "KnockbackLink");

                void ToggleLinks(long configValue, string slotDataEntry, long storedValue, string tag)
                {
                    switch (configValue)
                    {
                        case -1: // Defer to the YAML option.
                            Plugin.slotData[slotDataEntry] = storedValue;
                            if (storedValue == 0) tags.Remove(tag);
                            else tags.Add(tag);
                            break;

                        case 0: // Disable.
                            Plugin.slotData[slotDataEntry] = configValue;
                            tags.Remove(tag);
                            break;

                        case 1: // Enable.
                        case 2: // Enable Survive (only used by DeathLink).
                            Plugin.slotData[slotDataEntry] = configValue;
                            tags.Add(tag);
                            break;
                    }
                }

                // Push our tags to our slot, making sure there's no duplicates.
                Plugin.session.ConnectionInfo.UpdateConnectionOptions([.. tags.Distinct()]);

                // Check if we're using remote players and set them up if so.
                if (Plugin.configRemotePlayers.Value == true)
                    Helpers.SetupRemotePlayers();

                // Destroy this menu and play the selection sound.
                UnityEngine.Object.Destroy(base.gameObject);
                FPAudio.PlayMenuSfx(2);
            }

            // Update all the option positions.
            UpdateMenuPosition();
        }

        /// <summary>
        /// Waits for the infoActive flag to become false then puts the menu back on screen and returns to the main state.
        /// </summary>
        private void State_WaitForMenu()
        {
            if (!infoActive)
            {
                base.transform.position = new Vector3(0f, 0f, 0f);
                state = State_Main;
            }
        }

        /// <summary>
        /// Moves the sliders to the appropriate position and updates the displayed option value.
        /// </summary>
        private void UpdateSliders()
        {
            switch (Plugin.configDeathLinkOverride.Value)
            {
                case -1: pfSliderBar[0].transform.localPosition = new Vector3(224, 0, -1); pfSliderText[0].textMesh.text = "YAML"; break;
                case 0: pfSliderBar[0].transform.localPosition = new Vector3(256, 0, -1); pfSliderText[0].textMesh.text = "Disabled"; break;
                case 1: pfSliderBar[0].transform.localPosition = new Vector3(288, 0, -1); pfSliderText[0].textMesh.text = "Enabled"; break;
                case 2: pfSliderBar[0].transform.localPosition = new Vector3(320, 0, -1); pfSliderText[0].textMesh.text = "Survive"; break;
            }

            switch (Plugin.configRingLinkOverride.Value)
            {
                case -1: pfSliderBar[1].transform.localPosition = new Vector3(224, 0, -1); pfSliderText[1].textMesh.text = "YAML"; break;
                case 0: pfSliderBar[1].transform.localPosition = new Vector3(272, 0, -1); pfSliderText[1].textMesh.text = "Disabled"; break;
                case 1: pfSliderBar[1].transform.localPosition = new Vector3(320, 0, -1); pfSliderText[1].textMesh.text = "Enabled"; break;
            }

            switch (Plugin.configTrapLinkOverride.Value)
            {
                case -1: pfSliderBar[2].transform.localPosition = new Vector3(224, 0, -1); pfSliderText[2].textMesh.text = "YAML"; break;
                case 0: pfSliderBar[2].transform.localPosition = new Vector3(272, 0, -1); pfSliderText[2].textMesh.text = "Disabled"; break;
                case 1: pfSliderBar[2].transform.localPosition = new Vector3(320, 0, -1); pfSliderText[2].textMesh.text = "Enabled"; break;
            }

            switch (Plugin.configDamageLinkOverride.Value)
            {
                case -1: pfSliderBar[3].transform.localPosition = new Vector3(224, 0, -1); pfSliderText[3].textMesh.text = "YAML"; break;
                case 0: pfSliderBar[3].transform.localPosition = new Vector3(272, 0, -1); pfSliderText[3].textMesh.text = "Disabled"; break;
                case 1: pfSliderBar[3].transform.localPosition = new Vector3(320, 0, -1); pfSliderText[3].textMesh.text = "Enabled"; break;
            }

            switch (Plugin.configKnockbackLinkOverride.Value)
            {
                case -1: pfSliderBar[4].transform.localPosition = new Vector3(224, 0, -1); pfSliderText[4].textMesh.text = "YAML"; break;
                case 0: pfSliderBar[4].transform.localPosition = new Vector3(272, 0, -1); pfSliderText[4].textMesh.text = "Disabled"; break;
                case 1: pfSliderBar[4].transform.localPosition = new Vector3(320, 0, -1); pfSliderText[4].textMesh.text = "Enabled"; break;
            }

            switch (Plugin.configRemotePlayers.Value)
            {
                case false: pfSliderBar[5].transform.localPosition = new Vector3(224, 0, -1); pfSliderText[5].textMesh.text = "Disabled"; break;
                case true: pfSliderBar[5].transform.localPosition = new Vector3(320, 0, -1); pfSliderText[5].textMesh.text = "Enabled"; break;
            }

            switch (Plugin.configChat.Value)
            {
                case 0: pfSliderBar[6].transform.localPosition = new Vector3(224, 0, -1); pfSliderText[6].textMesh.text = "Disabled"; break;
                case 1: pfSliderBar[6].transform.localPosition = new Vector3(272, 0, -1); pfSliderText[6].textMesh.text = "Chat Only"; break;
                case 2: pfSliderBar[6].transform.localPosition = new Vector3(320, 0, -1); pfSliderText[6].textMesh.text = "Full"; break;
            }

            switch (Plugin.configShopHints.Value)
            {
                case 0: pfSliderBar[7].transform.localPosition = new Vector3(224, 0, -1); pfSliderText[7].textMesh.text = "Disabled"; break;
                case 1: pfSliderBar[7].transform.localPosition = new Vector3(272, 0, -1); pfSliderText[7].textMesh.text = "Prog. Only"; break;
                case 2: pfSliderBar[7].transform.localPosition = new Vector3(320, 0, -1); pfSliderText[7].textMesh.text = "All"; break;
            }

            switch (Plugin.configShopOwner.Value)
            {
                case 0: pfSliderBar[8].transform.localPosition = new Vector3(224, 0, -1); pfSliderText[8].textMesh.text = "None"; break;
                case 1: pfSliderBar[8].transform.localPosition = new Vector3(272, 0, -1); pfSliderText[8].textMesh.text = "Us"; break;
                case 2: pfSliderBar[8].transform.localPosition = new Vector3(320, 0, -1); pfSliderText[8].textMesh.text = "Anyone"; break;
            }

            switch (Plugin.configTriviaDifficulty.Value)
            {
                case 0: pfSliderBar[9].transform.localPosition = new Vector3(224, 0, -1); pfSliderText[9].textMesh.text = "Easy"; break;
                case 1: pfSliderBar[9].transform.localPosition = new Vector3(272, 0, -1); pfSliderText[9].textMesh.text = "Medium"; break;
                case 2: pfSliderBar[9].transform.localPosition = new Vector3(320, 0, -1); pfSliderText[9].textMesh.text = "Hard"; break;
            }

            switch (Plugin.configItemInfo.Value)
            {
                case 0: pfSliderBar[10].transform.localPosition = new Vector3(224, 0, -1); pfSliderText[10].textMesh.text = "Full"; break;
                case 1: pfSliderBar[10].transform.localPosition = new Vector3(256, 0, -1); pfSliderText[10].textMesh.text = "Flags"; break;
                case 2: pfSliderBar[10].transform.localPosition = new Vector3(288, 0, -1); pfSliderText[10].textMesh.text = "Hidden"; break;
                case 3: pfSliderBar[10].transform.localPosition = new Vector3(320, 0, -1); pfSliderText[10].textMesh.text = "Nothing"; break;
            }

            switch (Plugin.configItemBoxDisplay.Value)
            {
                case false: pfSliderBar[11].transform.localPosition = new Vector3(224, 0, -1); pfSliderText[11].textMesh.text = "Disabled"; break;
                case true: pfSliderBar[11].transform.localPosition = new Vector3(320, 0, -1); pfSliderText[11].textMesh.text = "Enabled"; break;
            }

            switch (Plugin.configFoFHints.Value)
            {
                case false: pfSliderBar[12].transform.localPosition = new Vector3(224, 0, -1); pfSliderText[12].textMesh.text = "Disabled"; break;
                case true: pfSliderBar[12].transform.localPosition = new Vector3(320, 0, -1); pfSliderText[12].textMesh.text = "Enabled"; break;
            }

            switch (Plugin.configSM64Text.Value)
            {
                case false: pfSliderBar[13].transform.localPosition = new Vector3(224, 0, -1); pfSliderText[13].textMesh.text = "Disabled"; break;
                case true: pfSliderBar[13].transform.localPosition = new Vector3(320, 0, -1); pfSliderText[13].textMesh.text = "Enabled"; break;
            }

            // Move the scroll bar using the original game's maths.
            if (scrollbar != null && 0 <= menuSelection && menuSelection < menuOptions.Length - 1)
                scrollbar.transform.localPosition = new Vector3(scrollbar.transform.localPosition.x, scrollbarStart + scrollbarMaxDistance * ((float)GetSelectedButtonIndexAmongActive() / (float)Mathf.Max(menuOptions.Length - 2, 1)), scrollbar.transform.localPosition.z);
        }
    }

    public class MenuArchipelagoInfo : MonoBehaviour
    {
        /// <summary>
        /// This information box's state.
        /// </summary>
        public FPObjectState state;

        /// <summary>
        /// The menu that spawned this information box.
        /// </summary>
        public MenuArchipelago sourceMenu;

        /// <summary>
        /// The text this information box should display.
        /// </summary>
        public string info;

        private void Start()
        {
            // Split the provided information on line breaks and run the WrapText method on each split.
            // This is done because the WrapText method doesn't take line breaks into account, resulting in really ugly splits.
            string[] split = info.Split('\n');
            for (int lineIndex = 0; lineIndex < split.Length; lineIndex++) split[lineIndex] = FPStage.WrapText(split[lineIndex], 56);

            // Set the contents of the text mesh to the wrapped splits and go to the main state.
            transform.GetChild(transform.childCount - 1).GetComponent<TextMesh>().text = String.Join("\n", split);
            state = State_Main;
        }

        private void Update()
        {
            if (FPStage.state != FPStageState.STATE_PAUSED)
                FPStage.UpdateMenuInput();

            if (FPStage.objectsRegistered && state != null)
                state();
        }

        private void State_Main()
        {
            // If the confirm or cancel button is pressed, then play the selection sound, reset the infoActive flag on the menu and destroy this info panel.
            if (FPStage.menuInput.confirm || FPStage.menuInput.cancel)
            {
                FPAudio.PlayMenuSfx(2);
                sourceMenu.infoActive = false;
                GameObject.Destroy(base.gameObject);
            }
        }
    }
}
