using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using static CharStats;
//ing UnityEngine.UIElements;

public class DefaultUI : MenuScreen 
{
    public static DefaultUI Instance { get; private set; }

    public GameObject UIBar;

    public GameObject ActionMenu;
    public Button NextTurnButton;
    public GameObject ActionButtonPrefab;

    public GameObject CharIconPrefab;
    public GameObject initiativeBar;
    private List<GameObject> initiativeIcons;

    public List<GameObject> actionButtons;
    //private List<AbilityAction> buttonActions;

    public GameObject ActionPointBar;
    public List<GameObject> ActionPointPips;
    public GameObject pipPrefab;
    public Sprite fullPip;
    public Sprite prepPip;
    public Sprite errPip;
    public Sprite emptyPip;

    public ScrollRect chatWindowScroll;
    public GameObject chatWindowContent;

    public GameObject JournalNotification;

    public GameObject portraitPanel;
    public charIcon[] charIcons = new charIcon[PartyController.maxParty];

    public bool UIActive;

    //private CharStats charStats;

    private void Awake()
    {
        Instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Start UI");
        //charStats = player.GetComponent<CharStats>();
        //charStats.updateStatEvent += UpdateStats;
        //actionButtons = new List<GameObject>();
        //buttonActions = new List<AbilityAction>();
        initiativeIcons = new List<GameObject>();
        //ActionPointPips = new List<GameObject>();

        PartyController.Instance.updatePartyEvent += UpdateStats;
        DialogueInterface.Instance.updateChatLog += UpdateChatUI;
        UpdateChatUI(new List<string>());
        CombatManager.Instance.combatStatUpdate += UpdateStats;
        CombatManager.Instance.combatActionUpdate += UpdateActions;
    }

    public void SetScrollToBottom()
    {
        chatWindowScroll.GetComponent<ScrollRect>().verticalNormalizedPosition = 0f;
    }

    public void UpdateStats()
    {
        var currentParty = PartyController.Instance.party;
        if (!UIActive) return;

        for (int i = 0; i < charIcons.Length; i++) { 
            charIcon charIcon = charIcons[i];
            if (i + 1 > currentParty.Count) charIcon.gameObject.SetActive(false);
            else
            {
                charIcon.gameObject.SetActive(true);
                charIcon.UpdateIcon(currentParty[i], true);
            }
        }

        JournalNotification.SetActive(PartyController.Instance.GetLevelByXP() > PartyController.Instance.playerChar.charStats.GetCurrStat(StatVal.level));

        UpdateActions();
        UpdateInitiative();  // TODO: break out initiative trigger into its own event listener
    }

    public void ActivateCombat()
    {
        ActivateMenu();
        NextTurnButton.interactable = true;
        initiativeBar.SetActive(true);
        Debug.Log("DESTROYING ICONS"); // TODO: fix destroy leak
        foreach (GameObject icon in initiativeIcons) Destroy(icon);
        initiativeIcons.Clear();
    }

    public void UpdateActions()
    {
        var selectedNPC = PartyController.Instance.selectedPartyMember;
        FillActionPoints(selectedNPC);
        //if (buttonActions.Select(x => x.actionName).SequenceEqual(selectedNPC.GetActions().Select(x=>x.actionName))) return;
        //foreach (GameObject but in actionButtons) Destroy(but);
        //actionButtons.Clear();
        for(int i = 0; i < actionButtons.Count; i++)
        {
            actionButtons[i].GetComponent<Button>().onClick.RemoveAllListeners();
            actionButtons[i].SetActive(false);
        }
        if (!CombatManager.Instance.IsPartyTurn)
        {
            ActionMenu.SetActive(false);
            NextTurnButton.interactable = false;
        }
        else
        {
            var actions = CombatManager.Instance.actions;  // TODO: handle updating actions without creating event loop
            //CombatManager.Instance.SetActions(selectedNPC.GetWeaponAbilities(), selectedNPC.GetSigilAbilities());
            ActionMenu.SetActive(true);
            NextTurnButton.interactable = CombatManager.Instance.combatActive;
            for (int i = 0; i < actions.Length; i++)
            {
                //var nextActionButton = Instantiate(ActionButtonPrefab, ActionMenu.transform);
                //actionButtons.Add(nextActionButton);
                actionButtons[i].GetComponent<Button>().image.sprite = actions[i] == null ? null : actions[i].icon;
                actionButtons[i].GetComponent<InfoHover>().title = actions[i] == null ? "" : actions[i].actionName;
                actionButtons[i].GetComponent<InfoHover>().text = actions[i] == null ? "" : actions[i].ActionInfo();
                int iCopy = i;
                actionButtons[i].GetComponent<Button>().onClick.AddListener(() => CombatManager.Instance.SetCurrentAction(iCopy));
                if (selectedNPC != PartyController.Instance.activePartyMember || CombatManager.Instance.InAction()) actionButtons[i].GetComponent<Button>().interactable = false;
                else actionButtons[i].GetComponent<Button>().interactable = true;
                //buttonActions.Add(action);
                if(i == CombatManager.Instance.ActionIdx) actionButtons[i].GetComponent<Button>().image.color = Color.orange; // TODO: temp effect
                else actionButtons[i].GetComponent<Button>().image.color = Color.white;
                actionButtons[i].SetActive(actions[i] != null);  // TODO: refactor for brevity
            }
        }
    }

    public void UpdateChatUI(List<string> latestChatLog)
    {
        Debug.Log("Update Chat UI");
        chatWindowContent.GetComponent<TextMeshProUGUI>().text = "";
        foreach (var logEntry in latestChatLog)
        {
            chatWindowContent.GetComponent<TextMeshProUGUI>().text += logEntry + "\n";
        }
        StartCoroutine(DisplayNewText());
    }

    private IEnumerator DisplayNewText()
    {
        yield return new WaitForEndOfFrame();
        Debug.Log("Scroll Down");
        chatWindowScroll.verticalNormalizedPosition = 0f;
    }

    public void UpdateInitiative()
    {
        if (!CombatManager.Instance.combatActive) { initiativeBar.SetActive(false); return; }
        var combatants = CombatManager.Instance.GetInitiativeOrder();
        initiativeBar.SetActive(true);
        if (combatants.Count < initiativeIcons.Count)
        {
            for (int i = combatants.Count; i < initiativeIcons.Count; i++) Destroy(initiativeIcons[i]);
            initiativeIcons.RemoveRange(combatants.Count, initiativeIcons.Count - combatants.Count);
        }
        else if (initiativeIcons.Count < combatants.Count)
        {
            for (int i = initiativeIcons.Count; i < combatants.Count; i++) initiativeIcons.Add(Instantiate(CharIconPrefab, initiativeBar.transform));
        }

        for(int i = 0;  i < initiativeIcons.Count; i++) initiativeIcons[i].GetComponent<charIcon>().UpdateIcon(combatants[i]);

        //foreach (GameObject icon in initiativeIcons) Destroy(icon);
        //initiativeIcons.Clear();
        //foreach (Character npc in combatants)
        //{
        //    var icon = Instantiate(CharIconPrefab, initiativeBar.transform);
        //    initiativeIcons.Add(icon);
        //    icon.GetComponent<charIcon>().UpdateIcon(npc);
        //}
    }

    public void FillActionPoints(Character selectedNPC)
    {
        //foreach (GameObject pip in ActionPointPips) Destroy(pip);
        //ActionPointPips.Clear();
        ActionPointBar.SetActive(CombatManager.Instance.combatActive && CombatManager.Instance.IsPartyTurn);
        for (int i = 0; i < ActionPointPips.Count; i++)
        {
            ActionPointPips[i].SetActive(false);
        }
        if (!PartyController.Instance.party.Contains(selectedNPC)) return;
        var currentAP = CombatManager.Instance.GetCurrentAP(selectedNPC);
        var prepAP = CombatManager.Instance.GetCurrentOnDeckAP(selectedNPC);
        for (int i = 0; i < selectedNPC.charStats.GetCurrStat(CharStats.StatVal.actionPoints); i++)
        {
            //ActionPointPips.Add(Instantiate(pipPrefab, ActionPointBar.transform));
            ActionPointPips[i].SetActive(true);
            if (currentAP < prepAP && i < currentAP) ActionPointPips[i].GetComponent<Image>().sprite = errPip;
            else if (i < (currentAP- prepAP)) ActionPointPips[i].GetComponent<Image>().sprite = fullPip;
            else if (i < currentAP) ActionPointPips[i].GetComponent<Image>().sprite = prepPip;
            else ActionPointPips[i].GetComponent<Image>().sprite = emptyPip;
        }
    }

    public void NextTurn()
    {
        CombatManager.Instance.NextTurn();
    }

    public override void DeactivateMenu()
    {
        portraitPanel.SetActive(false);
        UIBar.SetActive(false);
        initiativeBar.SetActive(false);
        //TextMenu.SetActive(false);
        UIActive = false;
    }

    public override void ActivateMenu()
    {
        //Debug.Log("Activate Default");
        UIActive = true;
        portraitPanel.SetActive(true);
        UIBar.SetActive(true);
        NextTurnButton.interactable = false;
        initiativeBar.SetActive(false);
        UpdateStats();
        //TextMenu.SetActive(true);
    }

    public override bool IsActive()
    {
        return UIActive;
    }
}
