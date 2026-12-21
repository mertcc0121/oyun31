using LastLantern.Events;
using LastLantern.Progression.Meta;
using TMPro;
using UnityEngine;

namespace LastLantern.UI
{
    /// <summary>Köz'deki banka göstergesi: kalıcı gold ve ore.</summary>
    public sealed class WalletHud : MonoBehaviour
    {
        [SerializeField] private TMP_Text goldLabel;
        [SerializeField] private TMP_Text oreLabel;

        private void OnEnable()
        {
            EventBus.Subscribe<MetaChanged>(OnMetaChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<MetaChanged>(OnMetaChanged);
        }

        private void OnMetaChanged(MetaChanged evt)
        {
            goldLabel.SetText("Gold {0}", evt.State.gold);
            oreLabel.SetText("Ore {0}", evt.State.ore);
        }
    }
}
