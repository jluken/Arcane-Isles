using PixelCrushers.DialogueSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;
//using UnityEngine.Device;

public class UIController : MonoBehaviour
{
    public static UIController Instance { get; private set; }

    public TMP_FontAsset cursiveFont; // TODO: purchase Bonhomme Richard commercial license
    public TMP_FontAsset printFont;

    //Scene pages - restricted interation and no buttons allowed. Time paused
    public MainMenu mainMenu;
    public LoadingScreen loadingScreen;
    public CharCreateMenu charCreateMenu;
    //public CharacterMenu initCharMenu;
    public GameOverScreen gameOverScreen;
    public Slides slideScreen;
    public NavMapScript NavMap;

    // Default gameplay UI
    public DefaultUI defaultUI;

    //Journal menus - accessible during normal gameplay through key/button press. Time Paused
    public MapScript mapScript;
    public JournalScript journalScript;
    public PlayerInventoryMenu charInventoryMenu;
    public CharacterMenu characterMenu;

    // Special menus which override 
    public PauseMenuScript pauseScreenScript;
    public SettingsMenu settingsMenu;
    public SavesMenuScript savesMenu;

    //Interaction menus - accessed by specific interactions
    public ContainerInventoryMenu containerScreenScript;
    public TradingMenu tradeScreenScript;

    // Special in-frame menu that does not pause - sticks around until custom condition
    public ItemSelectMenu itemSelectMenu;
    public MenuDropdown menuDropdown;
    public InfoBox infoBox;

    private List<MenuScreen> SceneScreens;
    private List<MenuScreen> LogbookMenus;
    private List<MenuScreen> PauseMenus;
    private List<MenuScreen> InteractionMenus;

    //Groupings
    private List<MenuScreen> OverlayMenus;
    private List<MenuScreen> JournalLockMenus;

    private List<MenuScreen> AllMenus;

    private InputActionMap uiActions;
    private Dictionary<string, MenuScreen> screenKeyCodes;

    private bool talking;
    public bool intro;  // todo: find more elegant solution

    private void Awake()
    {
        Instance = this;

        SceneScreens = new List<MenuScreen>() {
            mainMenu,
            loadingScreen,
            charCreateMenu,
            //initCharMenu,
            gameOverScreen,
            slideScreen,
            NavMap
        };

        LogbookMenus = new List<MenuScreen>()
        {
            mapScript,
            journalScript,
            charInventoryMenu,
            characterMenu
        };

        PauseMenus = new List<MenuScreen>() {
            pauseScreenScript,
            settingsMenu,
            savesMenu
        };

        InteractionMenus = new List<MenuScreen>()
        {
            containerScreenScript,
            tradeScreenScript
        };

        JournalLockMenus = new List<MenuScreen>();
        JournalLockMenus.AddRange(SceneScreens);
        JournalLockMenus.AddRange(PauseMenus);
        JournalLockMenus.AddRange(InteractionMenus);


        OverlayMenus = new List<MenuScreen>();
        OverlayMenus.AddRange(PauseMenus);
        OverlayMenus.AddRange(InteractionMenus);
        OverlayMenus.AddRange(LogbookMenus);
        OverlayMenus.Add(itemSelectMenu);
        OverlayMenus.Add(menuDropdown);
        OverlayMenus.Add(infoBox);

        AllMenus = new List<MenuScreen>();
        AllMenus.AddRange(SceneScreens);
        AllMenus.AddRange(LogbookMenus);
        AllMenus.AddRange(PauseMenus);
        AllMenus.AddRange(InteractionMenus);
        AllMenus.Add(defaultUI);
        AllMenus.Add(itemSelectMenu);
        AllMenus.Add(menuDropdown);
        AllMenus.Add(infoBox);

        uiActions = InputSystem.actions.FindActionMap("UI");
        screenKeyCodes = new Dictionary<string, MenuScreen>
        {
            { "Map", NavMap },
            { "Journal", journalScript },
            { "Inventory" , charInventoryMenu},
            { "CharScreen" , characterMenu}
        };
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DialogueManager.instance.conversationStarted += (sender) => ToggleConversationUI(true);
        DialogueManager.instance.conversationEnded += (sender) => ToggleConversationUI(false);

        foreach (string key in screenKeyCodes.Keys) uiActions.FindAction(key).performed += (sender) => HandleJournalKey(key);
        uiActions.FindAction("Cancel").performed += (sender) => HandleCancel();

        audioSource = GetComponent<AudioSource>();
    }

    public bool PauseAll()
    {
        var pausedMenus = new List<MenuScreen>();
        pausedMenus.AddRange(LogbookMenus);
        pausedMenus.AddRange(PauseMenus);
        pausedMenus.AddRange(InteractionMenus);
        pausedMenus.AddRange(SceneScreens);
        return pausedMenus.Any(menu => menu.IsActive()) || talking;
    }

    public bool StopClock()
    {
        return PauseAll() || SceneScreens.Any(menu => menu.IsActive());  // TODO: still needed?
    }

    void Update()
    {
        Time.timeScale = PauseAll() ? 0 : 1;
    }

    private void HandleCancel()
    {
        if (CombatManager.Instance.ValidSelectedAction()) { CombatManager.Instance.UnsetAction(); return; } // Canceling current action takes precedent
        bool noButtonMenus = SceneScreens.Any(menu => menu.IsActive()) || talking;
        if (OverlayMenus.Any(menu => menu.IsActive())) ActivateDefaultScreen();
        else if (!noButtonMenus) ActivatePauseMenu();
        else if (NavMap.IsActive() && !NavMap.traveling) ActivateDefaultScreen();
        else if (intro) ActivateCharacterCreation();
    }

    private bool JournalLocked()
    {
        return JournalLockMenus.Any(menu => menu.IsActive() && (menu != NavMap || NavMap.traveling)) || talking || intro;
    }

    public void HandleJournalKey(string key)
    {
        //bool noButtonMenus = SceneScreens.Any(menu => menu.IsActive()) || talking || intro;
        if (!JournalLocked())
        {
            var currOpen = screenKeyCodes[key].IsActive();
            Debug.Log("Go close book");
            CloseLogbook();
            if (!currOpen)
            {
                defaultUI.DeactivateMenu();
                CloseOverlays();
                PlaySound(paperOpen);
                screenKeyCodes[key].ActivateMenu();
            }
        }
    }

    public void ActivatePauseMenu()
    {
        pauseScreenScript.ActivateMenu();
    }

    public void CloseLogbook()
    {
        foreach (var menu in LogbookMenus) { menu.DeactivateMenu(); }
        NavMap.DeactivateMenu(); // TODO: temp duct tape for special map handling case
        defaultUI.ActivateMenu();
    }

    public void CloseOverlays()
    {
        foreach (var menu in OverlayMenus) { menu.DeactivateMenu(); }
    }

    public void DeactivateAllMenus()
    {
        foreach (var menu in AllMenus) { menu.DeactivateMenu(); }
    }

    public void ActivateCharacterCreation(bool reset = false)
    {
        DeactivateAllMenus();
        if (reset) charCreateMenu.ResetStats();
        PlaySound(paperOpen);
        charCreateMenu.ActivateMenu();
    }

    public void ActivateInitCharMenu()
    {
        DeactivateAllMenus();
        intro = true;
        characterMenu.SetInitLevel(true);
        PlaySound(paperOpen);
        characterMenu.ActivateMenu();
    }

    public void StartSlides(SlideshowImages images)
    {
        DeactivateAllMenus();
        slideScreen.SetSlides(images);
        slideScreen.ActivateMenu();
        //PlaySound(mainTheme);
    }

    public void ActivateDefaultScreen()
    {
        Debug.Log("Activate Default Screen");
        DeactivateAllMenus();
        defaultUI.ActivateMenu();
    }

    public void ActivateGameOver()
    {
        DeactivateAllMenus();
        gameOverScreen.ActivateMenu();
    }

    public void ActivateCombatUI()
    {
        DeactivateAllMenus();
        defaultUI.ActivateCombat();
    }

    public void ActivateTradeScreen(Merchant merchant, bool isBuying = true)
    {
        Debug.Log("trader is buying: " + isBuying);
        CloseOverlays();
        defaultUI.DeactivateMenu();
        tradeScreenScript.SetInventory(merchant.inventory, merchant, isBuying);
        tradeScreenScript.ActivateMenu();
    }

    public void ActivateContainerScreen(EntityInventory inventory)
    {
        CloseOverlays();
        defaultUI.DeactivateMenu();
        containerScreenScript.SetInventory(inventory);
        PlaySound(chestOpen);
        containerScreenScript.ActivateMenu();
    }

    public void ActivateItemSelect(Vector3 pos, List<SelectionData> actionList)
    {
        itemSelectMenu.SetItemSelection(pos, actionList);
        itemSelectMenu.ActivateMenu();
    }

    public void ActivateMenuDropdown(Vector3 pos, Vector3 itemPos, ItemSlot itemSlot)
    {
        menuDropdown.SetItemSelection(pos, itemPos, itemSlot);
        menuDropdown.ActivateMenu();
    }

    public void ActivateInfobox(string title, string text)
    {
        infoBox.SetInfo(SelectionController.MousePosition(), title, text);
        infoBox.ActivateMenu();
    }

    public void DeactivateInfobox()
    {
        infoBox.DeactivateMenu();
    }

    public void ActivateSettings()
    {
        CloseOverlays();
        defaultUI.DeactivateMenu();
        settingsMenu.ActivateMenu();
    }

    public void ActivateSaveMenu()
    {
        CloseOverlays();
        //defaultUI.DeactivateMenu();
        savesMenu.SetSaveMode();
        savesMenu.ActivateMenu();
    }

    public void ActivateLoadMenu()
    {
        CloseOverlays();
        // defaultUI.DeactivateMenu();
        savesMenu.SetLoadMode();
        savesMenu.ActivateMenu();
    }

    public void ActivateLoadingScreen()
    {
        DeactivateAllMenus();
        loadingScreen.ActivateMenu();
    }

    public void ActivateMainMenu()
    {
        DeactivateAllMenus();
        mainMenu.ActivateMenu();
    }

    public void ActivateNavMap()
    {
        DeactivateAllMenus();
        NavMap.traveling = true;
        PlaySound(paperOpen);
        NavMap.ActivateMenu();
    }

    public void ToggleConversationUI(bool setTalking)
    {
        talking = setTalking;

    }

    public Dictionary<string, byte[]> GetMapSaveData()
    {
        // TODO: put this somewhere better
        var mapSaveData = new Dictionary<string, byte[]>();
        mapSaveData["worldShadow"] = ((Texture2D)NavMap.worldMapContent.GetComponent<NavMapPage>().mapShadow.texture).EncodeToPNG();

        return mapSaveData;
    }

    public void InstantiateMapsFromData(Dictionary<string, byte[]> mapData)
    {
        if (mapData == null) return;

        var defaultShadow = (Texture2D)NavMap.worldMapContent.GetComponent<NavMapPage>().mapShadow.texture;
        var loadShadow = new Texture2D(defaultShadow.width, defaultShadow.height);
        loadShadow.LoadImage(mapData["worldShadow"]);
        NavMap.worldMapContent.GetComponent<NavMapPage>().mapShadow.texture = loadShadow;
    }

    // UI Sounds
    private AudioSource audioSource;
    public AudioSource audioMusicSource;

    public AudioClip paperOpen;  // TODO: put these in a single place
    public AudioClip chestOpen;
    public AudioClip scribble;

    public AudioClip mainTheme;

    public void PlaySound(AudioClip clip, float vol = 0.5f)
    {
        audioSource.clip = clip;
        audioSource.volume = vol;
        audioSource.Play();
    }

    public void PlayMusic(AudioClip clip, float vol = 0.5f)
    {
        audioMusicSource.clip = clip;
        audioMusicSource.Play();
    }

    public void CutSound()
    {
        if(audioMusicSource != null) audioMusicSource.Stop();
    }

    public void ButtonClickSound() { PlaySound(scribble, 0.1f); }

}
