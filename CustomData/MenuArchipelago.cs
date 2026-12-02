// TODO: Understand how the original code works and clean it up properly.
// TODO: Make better icons for some options.

namespace Freedom_Planet_2_Archipelago.CustomData
{
    public class MenuArchipelago : MonoBehaviour
    {
        public FPObjectState state;

        [Header("Prefabs")]
        public MenuCursor cursor;

        public MenuOption[] menuOptions;

        public MenuText[] pfText;

        private GameObject[] pfSliderBar;

        private MenuText[] pfSliderText;

        private SpriteRenderer[][] pfSpriteRenderers;

        private MenuText[][] pfMenuTexts;

        [Header("Layout")]
        public float upperFullVisibilityValue = -98;

        public float upperNoVisibilityOffset = 26;

        public float lowerFullVisibilityValue = -228;

        public float lowerNoVisibilityOffset = -26;

        private float yButtonShift;

        private float yCursorTarget;

        public GameObject scrollbar;

        public float scrollbarMaxDistance = -118;

        private float scrollbarStart;

        [Header("Menus")]
        public MenuSettings sourceMenu;

        public bool infoActive;

        private int menuSelection;

        private int lastSettingMenuSelection;

        private bool menuSelectionChanged;

        private int buttonCount;

        private int buttonActiveOptionsCount;

        private bool movedToOkayThisFrame;

        private bool movedToOkayWithCancel;

        private float genericTimer;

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


            buttonCount = menuOptions.Length;
            menuSelection = 0;
            pfSliderBar = new GameObject[menuOptions.Length - 1];
            pfSliderText = new MenuText[menuOptions.Length - 1];
            pfSpriteRenderers = new SpriteRenderer[menuOptions.Length - 1][];
            pfMenuTexts = new MenuText[menuOptions.Length - 1][];
            for (int i = 0; i < menuOptions.Length; i++)
            {
                Transform transform = menuOptions[i].transform.Find("slider");
                if (transform != null)
                {
                    pfSliderBar[i] = transform.gameObject;
                }
                Transform transform2 = menuOptions[i].transform.Find("slidertext");
                if (transform2 != null)
                {
                    pfSliderText[i] = transform2.GetComponent<MenuText>();
                }
                if (menuOptions[i].textbox != null)
                {
                    menuOptions[i].textbox.SetActive(false);
                }
            }
            for (int j = 0; j < menuOptions.Length - 1; j++)
            {
                pfSpriteRenderers[j] = menuOptions[j].gameObject.GetComponentsInChildren<SpriteRenderer>(true);
                pfMenuTexts[j] = menuOptions[j].gameObject.GetComponentsInChildren<MenuText>(true);
            }
            for (int l = 0; l < buttonCount - 1; l++)
            {
                if (menuOptions[l].gameObject.activeSelf)
                {
                    buttonActiveOptionsCount++;
                }
            }
            for (int m = 0; m < buttonCount; m++)
            {
                if (menuOptions[m].gameObject.activeSelf)
                {
                    menuSelection = m;
                    break;
                }
            }
            if (scrollbar != null)
            {
                scrollbarStart = scrollbar.transform.localPosition.y;
            }
            UpdateMenuPosition();
            for (int n = 0; n < buttonCount - 1; n++)
            {
                UpdateMenuOptionTransparency(n);
            }
            UpdateSliders();
            lastSettingMenuSelection = menuSelection;
            state = State_Main;
        }

        private int GetSelectedButtonIndexAmongActive() => GetSelectedButtonIndexAmongActive(menuSelection);

        private int GetSelectedButtonIndexAmongActive(int selectedIndex)
        {
            int i = 0;
            int num = menuOptions.Length - 1;
            int num2 = 0;
            for (; i < num && i < selectedIndex; i++)
            {
                if (menuOptions[i].gameObject.activeSelf)
                {
                    num2++;
                }
            }
            return num2;
        }

        private void HideMenuOption(int optionIndex)
        {
            if (0 > optionIndex || optionIndex >= buttonCount)
            {
                return;
            }
            menuOptions[optionIndex].gameObject.SetActive(false);
            if (optionIndex < buttonCount - 1)
            {
                float num = menuOptions[optionIndex].transform.localPosition.y - menuOptions[optionIndex + 1].transform.localPosition.y;
                for (int i = optionIndex + 1; i < buttonCount - 1; i++)
                {
                    menuOptions[i].start.y += num;
                    menuOptions[i].transform.localPosition = new Vector3(menuOptions[i].transform.localPosition.x, menuOptions[i].transform.localPosition.y + num, menuOptions[i].transform.localPosition.z);
                }
            }
        }

        public void ResetMenuPosition()
        {
            for (int i = 0; i < buttonCount; i++)
            {
                float x = menuOptions[i].start.x;
                float y = menuOptions[i].start.y;
                float z = menuOptions[i].transform.position.z;
                menuOptions[i].transform.position = new Vector3(x, y, z);
            }
        }

        private void UpdateMenuPosition()
        {
            for (int i = 0; i < buttonCount; i++)
            {
                menuOptions[i].selected = i == menuSelection;
            }
            yCursorTarget = menuOptions[menuSelection].transform.localPosition.y;
            if (menuSelection < buttonCount - 1)
            {
                if (yCursorTarget < lowerFullVisibilityValue)
                {
                    if (menuSelectionChanged)
                    {
                        yButtonShift += lowerFullVisibilityValue - yCursorTarget;
                    }
                    yCursorTarget = lowerFullVisibilityValue;
                }
                if (yCursorTarget > upperFullVisibilityValue)
                {
                    if (menuSelectionChanged)
                    {
                        yButtonShift += upperFullVisibilityValue - yCursorTarget;
                    }
                    yCursorTarget = upperFullVisibilityValue;
                }
            }
            cursor.transform.position = new Vector3(menuOptions[menuSelection].transform.position.x - 24f, yCursorTarget, menuOptions[menuSelection].transform.position.z);
            if (Mathf.Abs(yButtonShift) > 0f)
            {
                float num = 5f * FPStage.frameScale;
                float num2 = yButtonShift * (num - 1f) / num;
                if (Mathf.Abs(yButtonShift) < 0.25f)
                {
                    num2 = yButtonShift;
                }
                for (int j = 0; j < buttonCount - 1; j++)
                {
                    menuOptions[j].transform.localPosition = new Vector3(menuOptions[j].transform.localPosition.x, menuOptions[j].transform.localPosition.y + num2, menuOptions[j].transform.localPosition.z);
                    menuOptions[j].start.y += num2;
                    UpdateMenuOptionTransparency(j);
                }
                yButtonShift -= num2;
            }
        }

        private void UpdateMenuOptionTransparency(int index)
        {
            if (0 > index || index >= buttonCount - 1)
            {
                return;
            }
            float y = menuOptions[index].transform.localPosition.y;
            float a = 1f;
            if (upperFullVisibilityValue < y)
            {
                a = ((!(upperFullVisibilityValue + upperNoVisibilityOffset <= y)) ? (1f - (upperFullVisibilityValue - y) / (0f - upperNoVisibilityOffset)) : 0f);
            }
            else if (y < lowerFullVisibilityValue)
            {
                a = ((!(lowerFullVisibilityValue + lowerNoVisibilityOffset >= y)) ? (1f - (lowerFullVisibilityValue - y) / (0f - lowerNoVisibilityOffset)) : 0f);
            }
            for (int i = 0; i < pfSpriteRenderers[index].Length; i++)
            {
                if (!(menuOptions[index].textbox == pfSpriteRenderers[index][i].gameObject))
                {
                    pfSpriteRenderers[index][i].color = new UnityEngine.Color(pfSpriteRenderers[index][i].color.r, pfSpriteRenderers[index][i].color.g, pfSpriteRenderers[index][i].color.b, a);
                }
            }
            for (int j = 0; j < pfMenuTexts[index].Length; j++)
            {
                if (pfMenuTexts[index][j].textMesh == null)
                {
                    pfMenuTexts[index][j].GetTextMesh();
                }
                pfMenuTexts[index][j].textMesh.color = new UnityEngine.Color(pfSpriteRenderers[index][j].color.r, pfSpriteRenderers[index][j].color.g, pfSpriteRenderers[index][j].color.b, a);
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
            menuSelectionChanged = false;
            movedToOkayThisFrame = false;
            if (FPStage.menuInput.up)
            {
                menuSelectionChanged = true;
                if (menuSelection == buttonCount - 1)
                {
                    if (movedToOkayWithCancel)
                    {
                        menuSelection = lastSettingMenuSelection;
                        movedToOkayWithCancel = false;
                    }
                    else
                    {
                        menuSelection--;
                    }
                }
                else
                {
                    lastSettingMenuSelection = menuSelection;
                    menuSelection--;
                }
                if (menuSelection < 0)
                {
                    menuSelection = buttonCount - 1;
                }
                FPAudio.PlayMenuSfx(1);
            }
            else if (FPStage.menuInput.down)
            {
                menuSelectionChanged = true;
                if (menuSelection >= buttonCount - 1)
                {
                    if (movedToOkayWithCancel)
                    {
                        menuSelection = lastSettingMenuSelection;
                        movedToOkayWithCancel = false;
                    }
                    else
                    {
                        menuSelection = 0;
                    }
                }
                else
                {
                    if (menuSelection < buttonCount - 1)
                    {
                        lastSettingMenuSelection = menuSelection;
                    }
                    menuSelection++;
                }
                if (menuSelection > buttonCount - 1)
                {
                    menuSelection = buttonCount - 1;
                }
                FPAudio.PlayMenuSfx(1);
            }

            // If cancel is pressed and we're not highlighting the close button, then move to it and set the delay values.
            else if (FPStage.menuInput.cancel && menuSelection < buttonCount - 1)
            {
                menuSelectionChanged = true;
                lastSettingMenuSelection = menuSelection;
                menuSelection = buttonCount - 1;
                movedToOkayWithCancel = true;
                movedToOkayThisFrame = true;
                genericTimer = 10f;
                FPAudio.PlayMenuSfx(1);
            }

            // Check if the confirm button is pressed and the quit button isn't selected.
            else if (FPStage.menuInput.confirm && menuSelection < buttonCount - 1)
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
                    case 5: infoScript.info = "Allows other Freedom Planet 2 players in the multiworld session to visually appear if in the same level. This option isn't particularly recommended, as it can be very wonky."; break;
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
            UpdateSliders();

            if (genericTimer > 0f)
                genericTimer -= FPStage.frame;

            // Check if we're pressing the close button.
            if (menuSelection == buttonCount - 1 && (FPStage.menuInput.confirm || FPStage.menuInput.cancel) && !movedToOkayThisFrame)
            {
                // Move the source menu back onto the screen.
                sourceMenu?.transform.localPosition = new Vector3(0f, 0f, 0f);

                // Enable or Disable DeathLink depending on the value of its slider.
                // We do this up here due to the DeathLink helper handling tags on its own.
                switch (Plugin.configDeathLinkOverride.Value)
                {
                    case -1:
                        Plugin.slotData["death_link"] = Plugin.SlotDataDeathLink;
                        if (Plugin.SlotDataDeathLink == 0) Plugin.DeathLink.DisableDeathLink();
                        else Plugin.DeathLink.EnableDeathLink();
                        break;

                    case 0:
                        Plugin.slotData["death_link"] = Plugin.configDeathLinkOverride.Value;
                        Plugin.DeathLink.DisableDeathLink();
                        break;

                    case 1:
                    case 2:
                        Plugin.slotData["death_link"] = Plugin.configDeathLinkOverride.Value;
                        Plugin.DeathLink.EnableDeathLink();
                        break;
                }

                // Get our slot's tags.
                List<string> tags = [.. Plugin.session.ConnectionInfo.Tags];

                // Enable or Disable RingLink depending on the value of its slider.
                switch (Plugin.configRingLinkOverride.Value)
                {
                    case -1:
                        Plugin.slotData["ring_link"] = Plugin.SlotDataRingLink;
                        if (Plugin.SlotDataDeathLink == 0) tags.Remove("RingLink");
                        else tags.Add("RingLink");
                        break;

                    case 0:
                        Plugin.slotData["ring_link"] = Plugin.configDeathLinkOverride.Value;
                        tags.Remove("RingLink");
                        break;

                    case 1:
                        Plugin.slotData["ring_link"] = Plugin.configDeathLinkOverride.Value;
                        tags.Add("RingLink");
                        break;
                }

                // Enable or Disable TrapLink depending on the value of its slider.
                switch (Plugin.configTrapLinkOverride.Value)
                {
                    case -1:
                        Plugin.slotData["trap_link"] = Plugin.SlotDataTrapLink;
                        if (Plugin.SlotDataDeathLink == 0) tags.Remove("RingLink");
                        else tags.Add("TrapLink");
                        break;

                    case 0:
                        Plugin.slotData["trap_link"] = Plugin.configDeathLinkOverride.Value;
                        tags.Remove("TrapLink");
                        break;

                    case 1:
                        Plugin.slotData["trap_link"] = Plugin.configDeathLinkOverride.Value;
                        tags.Add("TrapLink");
                        break;
                }

                // Enable or Disable DamageLink depending on the value of its slider.
                switch (Plugin.configDamageLinkOverride.Value)
                {
                    case -1:
                        Plugin.slotData["damage_link"] = Plugin.SlotDataTrapLink;
                        if (Plugin.SlotDataDeathLink == 0) tags.Remove("SharedDamage");
                        else tags.Add("SharedDamage");
                        break;

                    case 0:
                        Plugin.slotData["damage_link"] = Plugin.configDeathLinkOverride.Value;
                        tags.Remove("SharedDamage");
                        break;

                    case 1:
                        Plugin.slotData["damage_link"] = Plugin.configDeathLinkOverride.Value;
                        tags.Add("SharedDamage");
                        break;
                }

                // Enable or Disable DamageLink depending on the value of its slider.
                switch (Plugin.configKnockbackLinkOverride.Value)
                {
                    case -1:
                        Plugin.slotData["knockback_link"] = Plugin.SlotDataTrapLink;
                        if (Plugin.SlotDataDeathLink == 0) tags.Remove("KnockbackLink");
                        else tags.Add("KnockbackLink");
                        break;

                    case 0:
                        Plugin.slotData["knockback_link"] = Plugin.configDeathLinkOverride.Value;
                        tags.Remove("KnockbackLink");
                        break;

                    case 1:
                        Plugin.slotData["knockback_link"] = Plugin.configDeathLinkOverride.Value;
                        tags.Add("KnockbackLink");
                        break;
                }

                // Push our tags to our slot, making sure there's no duplicates.
                Plugin.session.ConnectionInfo.UpdateConnectionOptions([.. tags.Distinct()]);

                // Destroy this menu and play the selection sound.
                UnityEngine.Object.Destroy(base.gameObject);
                FPAudio.PlayMenuSfx(2);
            }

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
            if (scrollbar != null && 0 <= menuSelection && menuSelection < buttonCount - 1)
                scrollbar.transform.localPosition = new Vector3(scrollbar.transform.localPosition.x, scrollbarStart + scrollbarMaxDistance * ((float)GetSelectedButtonIndexAmongActive() / (float)Mathf.Max(buttonActiveOptionsCount - 1, 1)), scrollbar.transform.localPosition.z);
        }
    }

    public class MenuArchipelagoInfo : MonoBehaviour
    {
        public FPObjectState state;

        public MenuArchipelago sourceMenu;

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
