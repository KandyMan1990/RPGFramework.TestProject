using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Store;
using RPGFramework.Menu.SharedTypes.Constants;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// The whole roster joined, thirteen members, more than the Item menu's list of whom to use something on has room for.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenEveryoneHasJoined
    {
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
        public IEnumerator ThenTheLastMemberScrollsIntoView()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, UseCaseItems.SPAWN);

            IPartyStore party = UseCaseGame.Resolve<IPartyStore>();
            int         last  = party.RosterSize - 1;

            for (int record = 0; record <= last; record++)
            {
                party.SetJoined(party.GetCharacter(record), true);
            }

            yield return UseCaseGame.OpenMenu(MenuIds.Item, 0);
            yield return Wait.Until(() => UseCaseMenu.FocusedItemRow == UseCaseItems.POTION_ROW, 5f, "the Item menu opened on the Potions");
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedMember == 0, "a Potion chosen, the cursor on the first member");
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => UseCaseMenu.FocusedMember == last, "the cursor reached the last member");
            yield return Wait.Seconds(0.3f);

            Rect menu   = UseCaseUI.Find(UseCaseMenu.ITEM_LAYOUT).worldBound;
            Rect member = UseCaseMenu.Focused().worldBound;

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(member.yMin, Is.GreaterThanOrEqualTo(menu.yMin), "the last member starts inside the menu");
            Assert.That(member.yMax, Is.LessThanOrEqualTo(menu.yMax), "and ends inside it");
        }
    }
}
