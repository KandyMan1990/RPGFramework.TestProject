using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Localisation;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseTutorial, from spawn point 38 of UseCaseWindows: talked to, it says a line and then `RUN_TUTORIAL Equipping`,
    /// which plays the party and Equip menus on a save of its own and puts the IronSword on the leader there.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenATutorialIsRun
    {
        private const string TUTORIALS = "Tutorials";
        private const string TITLE     = "Tutorials/Equipping";
        private const string MAX_HP    = "MaxHp";

        private UseCaseInput m_Input;

        [SetUp]
        public void SetUp()
        {
            m_Input = new UseCaseInput();
        }

        [TearDown]
        public void TearDown()
        {
            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenItPlaysOnItsOwnSave()
        {
            yield return UseCaseTutorials.BeTaught(m_Input);

            Assert.That(UseCaseMenu.ShownMoney, Is.EqualTo(UseCaseTutorials.MONEY), "the scenario's money in the party menu");

            yield return UseCaseTutorials.Cancel(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenThePlaythroughIsAsItWasOnceItEnds()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, UseCaseTutorials.SPAWN);

            uint money = UseCaseTutorials.Money;
            uint maxHp = UseCaseGame.ReadUint(CoreVariables.ROSTER, UseCaseItems.LEADER, MAX_HP);

            yield return UseCaseTutorials.BeTaught(m_Input);
            yield return UseCaseTutorials.WatchToTheEnd(m_Input);

            Assert.That(UseCaseTutorials.Money, Is.EqualTo(money), "the money");
            Assert.That(UseCaseGame.ReadUint(CoreVariables.ROSTER, UseCaseItems.LEADER, MAX_HP), Is.EqualTo(maxHp), "the leader's highest HP");
            Assert.That(UseCaseEquipment.IsWorn(UseCaseEquipment.WEAPON, UseCaseEquipment.BRONZE_SWORD), "the leader still in the BronzeSword");
            Assert.That(UseCaseEquipment.Carried(UseCaseEquipment.IRON_SWORD), Is.EqualTo(1), "the IronSword still carried");
        }

        [UnityTest]
        public IEnumerator ThenThePlayersCancelEndsIt()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, UseCaseTutorials.SPAWN);

            uint money = UseCaseTutorials.Money;

            yield return UseCaseTutorials.BeTaught(m_Input);
            yield return UseCaseTutorials.Cancel(m_Input);

            Assert.That(UseCaseTutorials.Money, Is.EqualTo(money), "the playthrough's money again");
        }

        [UnityTest]
        public IEnumerator ThenItsEntryIsInTheCodex()
        {
            yield return UseCaseTutorials.BeTaught(m_Input);
            yield return UseCaseTutorials.Cancel(m_Input);
            yield return UseCaseMenu.OpenCodex(m_Input, TUTORIALS);
            yield return UseCaseMenu.ReadEntry();

            Assert.That(UseCaseMenu.ReadTitle, Is.EqualTo(UseCaseGame.Resolve<ILocalisationService>().Get(TITLE)), "the only tutorial listed the one played");

            yield return UseCaseGame.CloseMenu(m_Input);
        }
    }
}
