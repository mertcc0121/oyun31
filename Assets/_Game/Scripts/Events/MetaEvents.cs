namespace LastLantern.Events
{
    /// <summary>Köz'deki ekranlar.</summary>
    public enum AppScreen
    {
        Hub,
        SkillTree,
        Smith
    }

    /// <summary>Kalıcı ilerleme değişti (satın alma, sıfırlama, debug ekleme). State o anki kaydın görüntüsüdür.</summary>
    public readonly struct MetaChanged
    {
        public readonly Progression.Meta.SaveData State;

        public MetaChanged(Progression.Meta.SaveData state)
        {
            State = state;
        }
    }

    /// <summary>Kandil Ağacı'nda bir düğüm alınmak isteniyor.</summary>
    public readonly struct TreeUpgradeRequested
    {
        public readonly string NodeId;

        public TreeUpgradeRequested(string nodeId)
        {
            NodeId = nodeId;
        }
    }

    /// <summary>Demirci'de bir ekipman yükseltilmek isteniyor.</summary>
    public readonly struct EquipmentUpgradeRequested
    {
        public readonly Progression.Meta.EquipmentKind Kind;

        public EquipmentUpgradeRequested(Progression.Meta.EquipmentKind kind)
        {
            Kind = kind;
        }
    }

    /// <summary>Kayıt sıfırlansın (debug).</summary>
    public readonly struct SaveResetRequested
    {
    }

    /// <summary>Debug: bankaya gold ekle.</summary>
    public readonly struct DebugGoldRequested
    {
        public readonly int Amount;

        public DebugGoldRequested(int amount)
        {
            Amount = amount;
        }
    }

    /// <summary>Debug: bankaya ore ekle.</summary>
    public readonly struct DebugOreRequested
    {
        public readonly int Amount;

        public DebugOreRequested(int amount)
        {
            Amount = amount;
        }
    }

    /// <summary>Oyuncu Köz'den sefere çıkmak istiyor.</summary>
    public readonly struct RunStartRequested
    {
    }

    /// <summary>Sefer bitti; Köz'e (Hub sahnesine) dönülsün.</summary>
    public readonly struct HubReturnRequested
    {
    }

    /// <summary>Köz'de başka bir ekran açılsın.</summary>
    public readonly struct ScreenRequested
    {
        public readonly AppScreen Screen;

        public ScreenRequested(AppScreen screen)
        {
            Screen = screen;
        }
    }
}
