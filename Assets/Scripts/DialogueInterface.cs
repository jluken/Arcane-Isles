using NUnit.Framework;
using PixelCrushers.DialogueSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.Multiplayer.Center.Common;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.Windows;

public class DialogueInterface : MonoBehaviour
{

    public static DialogueInterface Instance { get; private set; }

    public GameObject DialogueCanvas;
    //public ScrollRect chatWindowScroll;

    public AbstractBarkUI descriptionBarkUIPrefab;
    private AbstractBarkUI descriptionBarkUI;
    public AbstractBarkUI speakBarkUIPrefab;
    private AbstractBarkUI speakBarkUI;

    private List<string> chatHistory;
    public delegate void ChatEvent(List<string> currChatHistory);
    public event ChatEvent updateChatLog;

    private Character actor;
    private Character conversant;

    public delegate void DialogueEvent(string tag);
    public event DialogueEvent dialogueEvent;

    //private int prevSpeakerId;

    private void Awake()
    {
        Instance = this;
    }

    public void Start()
    {
        DialogueManager.instance.conversationEnded += (sender) => { actor = null; conversant = null;  };
        DialogueManager.instance.conversationLinePrepared += RecordLine;
        //DialogueManager.instance. += RecordLine;
        //DialogueSystemEvents.BarkEvents.onBarkLine += RecordLine;
        //DialogueSystemEvents.ConversationEvents.onConversationLineEnd += LogConversation;

        chatHistory = new List<string>();

        DialogueCanvas.SetActive(true);

        Debug.Log("ui prefab: " + speakBarkUIPrefab);
        Debug.Log("ui prefab: " + descriptionBarkUIPrefab);
        //speakBarkUI = Instantiate(speakBarkUIPrefab, transform) as AbstractBarkUI;
        //descriptionBarkUI = Instantiate(descriptionBarkUIPrefab, transform) as AbstractBarkUI;
    }

    public void ResetChat()
    {
        chatHistory = new List<string>(); // TODO: maybe save
    }

    void OnEnable()
    {
        Lua.RegisterFunction("SpeechEvent", this, typeof(DialogueInterface).GetMethod("SpeechEvent"));

        Lua.RegisterFunction("SkillCheck", this, typeof(DialogueInterface).GetMethod("SkillCheck"));
        Lua.RegisterFunction("IsHurt", this, typeof(DialogueInterface).GetMethod("IsHurt"));
        Lua.RegisterFunction("ItemCheck", this, typeof(DialogueInterface).GetMethod("ItemCheck"));
        Lua.RegisterFunction("RemoveItem", this, typeof(DialogueInterface).GetMethod("RemoveItem"));
        Lua.RegisterFunction("AddItem", this, typeof(DialogueInterface).GetMethod("AddItem"));
        Lua.RegisterFunction("SetStat", this, typeof(DialogueInterface).GetMethod("SetStat"));
        Lua.RegisterFunction("Recruit", this, typeof(DialogueInterface).GetMethod("TalkRecruit"));
        Lua.RegisterFunction("HealthChange", this, typeof(DialogueInterface).GetMethod("HealthChange"));
        Lua.RegisterFunction("RestoreMagick", this, typeof(DialogueInterface).GetMethod("RestoreMagick"));
        Lua.RegisterFunction("Teleport", this, typeof(DialogueInterface).GetMethod("Teleport"));

        Lua.RegisterFunction("StartQuest", this, typeof(DialogueInterface).GetMethod("StartQuest"));
        Lua.RegisterFunction("ActivateQuestEntry", this, typeof(DialogueInterface).GetMethod("ActivateQuestEntry"));
        Lua.RegisterFunction("FinishQuest", this, typeof(DialogueInterface).GetMethod("FinishQuest"));
        Lua.RegisterFunction("AddXP", this, typeof(DialogueInterface).GetMethod("AddXP"));
    }

    void OnDisable()
    {
        Lua.UnregisterFunction("SkillCheck");
        Lua.UnregisterFunction("IsHurt");
        Lua.UnregisterFunction("ItemCheck");
        Lua.UnregisterFunction("RemoveItem");
        Lua.UnregisterFunction("AddItem");
        Lua.UnregisterFunction("SpeechEvent");
        Lua.UnregisterFunction("SetStat");
        Lua.UnregisterFunction("Recruit");
        Lua.UnregisterFunction("HealthChange");
        Lua.UnregisterFunction("RestoreMagick");
        Lua.UnregisterFunction("Teleport");

        Lua.UnregisterFunction("StartQuest");
        Lua.UnregisterFunction("ActivateQuestEntry");
        Lua.UnregisterFunction("FinishQuest");
        Lua.UnregisterFunction("AddXP");
    }

    public void StartPlayerObjConversation(string conversationName, Character player, Selectable obj)
    {
        DialogueLua.SetActorField("Player", "Display Name", player.charStats.charName);
        DialogueManager.masterDatabase.GetActor("Player").spritePortrait = player.charStats.charImage;
        actor = player;
        //prevSpeakerId = -1;
        DialogueManager.StartConversation(conversationName, player.transform, obj.transform);
        //DialogueManager.Set
    }

    //public void OnConversationLine(Subtitle subtitle)
    //{
    //    Debug.Log("Conv update");
    //    if (subtitle == null || subtitle.speakerInfo == null) return;

    //    int currentSpeakerID = subtitle.speakerInfo.id;

    //    if (prevSpeakerId != -1 && currentSpeakerID != prevSpeakerId)
    //    {
    //        string speakerTag = String.IsNullOrEmpty(subtitle.speakerInfo.Name) ? "" : $"<b>{subtitle.speakerInfo.Name}:</b> ";
    //        subtitle.formattedText.text = "\n" + speakerTag + subtitle.formattedText.text;
    //    }

    //    prevSpeakerId = currentSpeakerID;
    //    StartCoroutine(DisplayNewDialogue());
    //}

    //private IEnumerator DisplayNewDialogue()
    //{
    //    yield return new WaitForEndOfFrame();
    //    Debug.Log("Conv scroll");
    //    chatWindowScroll.verticalNormalizedPosition = 0f;
    //}

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartPlayerCharConversation(string conversationName, Character player, Character npc)
    {
        DialogueLua.SetActorField("NPC", "Display Name", npc.charStats.charName);
        DialogueManager.masterDatabase.GetActor("NPC").spritePortrait = npc.charStats.charImage;
        conversant = npc;

        StartPlayerObjConversation(conversationName, player, npc);

        //DialogueLua.SetActorField("Player", "Display Name", player.charStats.charName);
        //DialogueManager.masterDatabase.GetActor("Player").spritePortrait = player.charStats.charImage;
        //actor = player;
        //DialogueManager.StartConversation(conversationName, player.transform, npc.transform);
        ////DialogueManager.Set
    }

    public void RecordLine(Subtitle line)
    {
        //Debug.Log("Record:");
        var speaker = PixelCrushers.DialogueSystem.CharacterInfo.GetLocalizedDisplayNameInDatabase(line.speakerInfo.nameInDatabase);
        var words = FormattedText.Parse(line.dialogueEntry.currentDialogueText).text;
        if (String.IsNullOrEmpty(words)) return;
        if(words.StartsWith("[")) words = Regex.Replace(words, @"#\[.*\] ", string.Empty);
        chatHistory.Add(!string.IsNullOrEmpty(speaker) ? (speaker + ": " + words) : words );
        updateChatLog.Invoke(chatHistory);
    }

    public void LogLine(string line)
    {
        chatHistory.Add(line);
        updateChatLog.Invoke(chatHistory);
    }

    public void DescriptionBark(Selectable item)
    {
        //item.GetComponent<DialogueActor>().barkUISettings.barkUI = Instantiate<AbstractBarkUI>(descriptionBarkUIPrefab, item.transform);

        //var barkUI = Instantiate<AbstractBarkUI>(descriptionBarkUIPrefab, item.transform);
        //item.GetComponent<DialogueActor>().barkUISettings.barkUI = barkUI;
        //barkUI.transform.localPosition = item.GetComponent<DialogueActor>().barkUISettings.barkUIOffset;
        //barkUI.transform.localRotation = Quaternion.identity;

        //Instantiate(item.GetComponent<DialogueActor>().barkUISettings.barkUI);
        //DialogueLua.SetVariable("DescriptionText", item.description);
        //DialogueManager.Bark("DescriptionBark", item.transform);
        chatHistory.Add(item.description);
        updateChatLog.Invoke(chatHistory);
        //item.GetComponent<DialogueActor>().barkUISettings.barkUI = speakBarkUI;
    }

    public static void SpeakBark(Character npc, string text)
    {
        //npc.GetComponent<DialogueActor>().barkUISettings.barkUI = speakBarkUI;
        //DialogueLua.SetVariable("BarkText", text);  //TODO: maybe look at "default" for description
        DialogueManager.BarkString(text, npc.transform);
    }

    //public void RecordBark()
    //{

    //}

    public void SpeechEvent(string tag)
    {
        // Used to trigger custom scripts through listeners
        dialogueEvent?.Invoke(tag);
    }

    public static double SkillCheck(string skill)
    {
        Debug.Log("Dialogue skill check");
        if (!Enum.TryParse(skill, out CharStats.StatVal skillType)) Debug.LogError("Invalid skill type " + skill);
        Debug.Log("Dialogue skill check preview: " + PartyController.Instance.selectedPartyMember.charStats.GetCurrStat(skillType));
        return (double)PartyController.Instance.selectedPartyMember.charStats.GetCurrStat(skillType);
    }

    public static bool ItemCheck(string item, double count = 1)
    {
        //if (!Enum.TryParse(skill, out CharStats.StatVal skillType)) Debug.LogError("Invalid skill type " + skill);
        //return (double)PartyController.Instance.selectedPartyMember.charStats.GetCurrStat(skillType);

        return PartyController.Instance.party.Any(member => member.inventory.ItemCheck(item, (int)count));
    }

    public static void RemoveItem(string itemName, double count = 1) // TODO: check companions too
    {
        PartyController.Instance.playerChar.inventory.RemoveItem(itemName, (int)count);
    }

    public static void AddItem(string itemName)
    {
        var itemData = Resources.Load<InventoryData>("Scriptables/" + itemName);
        PartyController.Instance.playerChar.inventory.AddNewItem(itemData);
    }

    public static bool IsHurt()
    {
        return PartyController.Instance.selectedPartyMember.charStats.GetCurrStat(CharStats.StatVal.health) < PartyController.Instance.selectedPartyMember.charStats.GetCurrStat(CharStats.StatVal.maxHealth);
    }

    public static void SetStat(string skill, double value)
    {
        Debug.Log("Set Stat");
        if (!Enum.TryParse(skill, out CharStats.StatVal skillType)) Debug.LogError("Invalid skill type " + skill);
        PartyController.Instance.selectedPartyMember.charStats.SetStat(skillType, (int)value);
    }

    public void HealthChange(double hp)
    {
        Debug.Log("update health: " + hp);
        PartyController.Instance.activePartyMember.charStats.updateHealth((int)hp);
        if (PartyController.Instance.activePartyMember.charStats.GetCurrStat(CharStats.StatVal.health) <= 0) DialogueManager.StopConversation();
    }

    public void TalkRecruit()
    {
        Debug.Log("Recruit");
        DialogueInterface.Instance.ActivateQuestEntry("Stranded", 4);  // TODO: put in custom dialogue trigger
        //if (!Enum.TryParse(skill, out CharStats.StatVal skillType)) Debug.LogError("Invalid skill type " + skill);
        //PartyController.Instance.leader.charStats.resetStat(skillType, (int)value);
        var recruitAct = new Recruit();
        recruitAct.Interact(actor, conversant);
    }

    public void RestoreMagick()
    {
        PartyController.Instance.activePartyMember.charStats.updateMagick(1000);
    }

    public void Teleport(double spawnPt)
    {
        SceneLoader.Instance.SetToLevelSpawn(null, (int)spawnPt);
    }


    //Wrapper classes around Quest behavior
    private string QuestEntryField(int entryNum, string field) { return "Entry " + entryNum + (field == null ? "" : (" " + field)); }

    public void StartQuest(string questName, double initEntryNum)
    {
        if (QuestLog.GetQuestState(questName) != QuestState.Unassigned) return;
        QuestLog.SetQuestState(questName, QuestState.Active);
        DialogueLua.SetQuestField(questName, "StartTime", GameData.Instance.gameTime);
        if(initEntryNum > 0) ActivateQuestEntry(questName, initEntryNum);
        //LogLine("Journal updated");
    }

    public void ActivateQuestEntry(string questName, double entryNumd)
    {
        int entryNum = (int)entryNumd;
        if (QuestLog.GetQuestState(questName) == QuestState.Unassigned) StartQuest(questName, entryNum);
        if (QuestLog.GetQuestEntryState(questName, entryNum) != QuestState.Unassigned) return;
        QuestLog.SetQuestEntryState(questName, entryNum, QuestState.Active);
        DialogueLua.SetQuestField(questName, QuestEntryField(entryNum, "StartTime"), GameData.Instance.gameTime);

        int objectiveXP = DialogueLua.GetQuestField(questName, QuestEntryField(entryNum, "XP")).asInt;
        if (objectiveXP > 0)
        {
            AddXP(objectiveXP);
        }
        LogLine("Journal updated");
    }

    public void FinishQuest(string questName)
    {
        QuestLog.CompleteQuest(questName);
        //int totalXp = 0;
        //for (int e = 1; e <= QuestLog.GetQuestEntryCount(questName); e++) {
        //    if (QuestLog.GetQuestEntryState(questName, e) == QuestState.Success)
        //    {
        //        totalXp += DialogueLua.GetQuestField(questName, QuestEntryField(e, "XP")).asInt;
        //    }
        //}
        //PartyController.Instance.xp += totalXp;
        //LogLine("+" + totalXp + "XP");
        //LogLine("Journal updated");
    }

    public void AddXP(double xp)
    {
        var intXp = (int)xp;
        PartyController.Instance.xp += intXp;
        LogLine("+" + intXp + "XP");
        DefaultUI.Instance.UpdateStats();
    }

    public struct QuestData
    {
        public string entry;
        public double startTime;
        public QuestState state;
    }

    public List<QuestData> GetQuests()
    {
        List<QuestData> quests = new List<QuestData>();
        
        Debug.Log(QuestLog.GetAllQuests(QuestState.Success | QuestState.Failure | QuestState.Active).Length);
        Debug.Log(QuestLog.GetAllQuests(QuestState.Unassigned).Length);
        foreach (string quest in QuestLog.GetAllQuests(QuestState.Success | QuestState.Failure | QuestState.Active)){
            quests.Add(
                new QuestData() { entry=quest, 
                    startTime=DialogueLua.GetQuestField(quest, "StartTime").asFloat, 
                    state= QuestLog.GetQuestState(quest) });
        }
        return quests;
    }

    public List<QuestData> GetQuestDetails(string quest)
    {
        // Return list of (entryNum, entry JournalDesc, entry start time, status)
        List<QuestData> questEntries = new List<QuestData>();
        for (int e = 1; e <= QuestLog.GetQuestEntryCount(quest); e++)
        {
            questEntries.Add(new QuestData()
            {
                entry = DialogueLua.GetQuestField(quest, QuestEntryField(e, null)).AsString,
                startTime = DialogueLua.GetQuestField(quest, QuestEntryField(e, "StartTime")).asFloat,
                state = QuestLog.GetQuestEntryState(quest, e)
            });
        }
        return questEntries;
    }
}
