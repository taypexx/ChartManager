using ChartManager.Managers;
using Il2CppAssets.Scripts.PeroTools.Nice.Events;
using UnityEngine;
using UnityEngine.UI;

namespace ChartManager.UI.Extensions
{
    internal static class PnlCloudExtension
    {
        private static GameObject Message;
        private static GameObject ImgBase;
        private static GameObject PendingMsg;
        private static GameObject CompletedMsg;
        private static GameObject FailMsg;

        private static Text PendingText;

        /// <summary>
        /// Enables the <see cref="PnlCloudMessage"/> and sets its <paramref name="text"/> (or default text if <see langword="null"/>).
        /// </summary>
        /// <param name="text">Text to display.</param>
        internal static void Start(string text = "Loading...")
        {
            if (Message.active) return;

            PendingText.text = text;

            CompletedMsg.SetActive(false);
            FailMsg.SetActive(false);

            PendingMsg.SetActive(true);
            Message.SetActive(true);
        }

        /// <summary>
        /// Updates the <see cref="PnlCloudMessage"/> text.
        /// </summary>
        /// <param name="text">Text to display.</param>
        internal static void Update(string text)
        { 
            if (!PendingMsg.active) return;

            PendingText.text = text;
        }

        /// <summary>
        /// Finishes the <see cref="PnlCloudMessage"/> animation.
        /// </summary>
        /// <param name="success">Will display completed or failed.</param>
        internal static void Finish(bool success)
        {
            if (!Message.active) return;

            PendingMsg.gameObject.SetActive(false);
            (success ? CompletedMsg : FailMsg).SetActive(true);
        }

        internal static void Create()
        {
            var original = UIManager.PnlCloudMessage;
            Message = GameObject.Instantiate(original, original.transform.parent);
            Message.name = "PnlCloudMessageChartManager";
            Message.SetActive(false);

            ImgBase = Message.transform.Find("ImgBase").gameObject;

            PendingMsg = ImgBase.transform.Find("Synchronizing").gameObject;
            CompletedMsg = ImgBase.transform.Find("SynchronizingCompleted").gameObject;
            FailMsg = ImgBase.transform.Find("SynchronizingFail").gameObject;

            Component.Destroy(PendingMsg.GetComponent<OnCustomEvent>());
            Component.Destroy(CompletedMsg.GetComponent<OnCustomEvent>());
            Component.Destroy(FailMsg.GetComponent<OnCustomEvent>());

            PendingText = PendingMsg.transform.Find("TxtSynchronizing").GetComponent<Text>();
            Component.Destroy(PendingText.GetComponent<Il2CppAssets.Scripts.PeroTools.GeneralLocalization.Localization>());
            Component.Destroy(PendingMsg.GetComponent<OnCustomEvent>());
            CompletedMsg.GetComponent<OnActivate>().enabled = true;
            FailMsg.GetComponent<OnActivate>().enabled = true;
        }
    }
}
