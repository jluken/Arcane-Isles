using PixelCrushers.DialogueSystem;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUICustom : MonoBehaviour
{
    public ScrollRect chatWindowScroll;

    private int prevSpeakerId;

    private void HandleConversationStarted(Transform actor)
    {
        prevSpeakerId = -1;
    }

    private void OnConversationLine(Subtitle subtitle)
    {
        Debug.Log("Conv update w/ subtitle " + subtitle.formattedText.text);
        if (subtitle == null || subtitle.speakerInfo == null) return;

        int currentSpeakerID = subtitle.speakerInfo.id;

        if (prevSpeakerId != -1 && currentSpeakerID != prevSpeakerId)
        {
            string speakerTag = String.IsNullOrEmpty(subtitle.speakerInfo.Name) ? "" : $"<b>{subtitle.speakerInfo.Name}:</b> ";
            subtitle.formattedText.text = "\n" + speakerTag + subtitle.formattedText.text;
        }

        prevSpeakerId = currentSpeakerID;
        StartCoroutine(DisplayNewDialogue());
    }

    private IEnumerator DisplayNewDialogue()
    {
        yield return new WaitForEndOfFrame();
        Debug.Log("Conv scroll");
        chatWindowScroll.verticalNormalizedPosition = 0f;
    }
}
