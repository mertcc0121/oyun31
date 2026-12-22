using System.Collections.Generic;
using LastLantern.Core.Health;
using LastLantern.Core.Run;
using LastLantern.Events;
using NUnit.Framework;
using UnityEngine;

namespace LastLantern.Tests.EditMode
{
    /// <summary>
    /// Kamp (29. tur): HP'yi doldurur, akma bu odada durur, oyuncu hazır olunca odayı bitirir.
    /// EditMode'da Awake/OnEnable çağrılmadığı için olay işleyicileri doğrudan çağrılır;
    /// sahne bağlantıları (CampPanel düğmesi, TurnFlow) PlayMode'daki tam sefer botunda sınanır.
    /// </summary>
    public class CampTests
    {
        private GameObject _roomObject;
        private CampRoom _room;
        private HealthModel _health;
        private readonly List<RoomCompleted> _completed = new List<RoomCompleted>();

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
            _completed.Clear();   // NUnit fixture nesnesini testler arasında yeniden kullanır
            _roomObject = new GameObject("CampRoom");
            _room = _roomObject.AddComponent<CampRoom>();
            _health = new HealthModel(40f, 0f);
            EventBus.Subscribe<HeroHealRequested>(OnHealRequested);
            EventBus.Subscribe<RoomCompleted>(OnRoomCompleted);
        }

        [TearDown]
        public void TearDown()
        {
            EventBus.Unsubscribe<HeroHealRequested>(OnHealRequested);
            EventBus.Unsubscribe<RoomCompleted>(OnRoomCompleted);
            Object.DestroyImmediate(_roomObject);
            EventBus.Clear();
        }

        private void OnHealRequested(HeroHealRequested evt)
        {
            if (evt.Full) _health.HealFull();
            else _health.Heal(evt.Amount);
        }

        private void OnRoomCompleted(RoomCompleted evt)
        {
            _completed.Add(evt);
        }

        [Test]
        public void EnteringCamp_FillsHealthToFull()
        {
            _health.Drain(31f, 1f);
            Assert.AreEqual(9f, _health.Current, 0.001f, "önkoşul: kamp öncesi HP düşük");

            _room.OnRoomEntered(new RoomEntered(29, RoomKind.Camp, -1, 1));

            Assert.AreEqual(40f, _health.Current, 0.001f, "kamp HP'yi tamamen doldurur");
        }

        [Test]
        public void WaitingInCamp_RoomDoesNotEndByItself()
        {
            _room.OnRoomEntered(new RoomEntered(29, RoomKind.Camp, -1, 1));
            Assert.IsEmpty(_completed, "kamp süreye bağlı değil: oyuncu bekledikçe açık kalır");
        }

        [Test]
        public void ReadyButtonRequested_CompletesTheCampRoom_Once()
        {
            _room.OnRoomEntered(new RoomEntered(29, RoomKind.Camp, -1, 1));

            _room.OnBossReady(new BossReadyRequested());
            _room.OnBossReady(new BossReadyRequested());

            Assert.AreEqual(1, _completed.Count, "odada tekrar gelen 'hazırım' odayı ikinci kez bitirmez");
            Assert.AreEqual(29, _completed[0].Turn);
        }

        [Test]
        public void OtherRooms_AreIgnored()
        {
            _health.Drain(10f, 1f);
            _room.OnRoomEntered(new RoomEntered(12, RoomKind.Combat, 0, 1));
            Assert.AreEqual(30f, _health.Current, 0.001f, "savaş odasında iyileştirme yok");

            _room.OnBossReady(new BossReadyRequested());
            Assert.IsEmpty(_completed, "kamp açık değilken 'hazırım' bir şey yapmaz");
        }

        [Test]
        public void DrainPausesInCamp_AndRunsEverywhereElse()
        {
            Assert.IsTrue(RoomKindRules.PausesDrain(RoomKind.Camp));
            Assert.IsFalse(RoomKindRules.PausesDrain(RoomKind.Boss), "boss savaşında akma sürer (GDD)");
            Assert.IsFalse(RoomKindRules.PausesDrain(RoomKind.Combat));
            Assert.IsFalse(RoomKindRules.PausesDrain(RoomKind.Mine));
            Assert.IsFalse(RoomKindRules.PausesDrain(RoomKind.Chest));
        }
    }
}
