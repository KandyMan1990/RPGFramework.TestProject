using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseBattleSpoils: the layout's two panels each start off the screen, by the class a page has until it is in.
    /// Watched in real time, which their stylesheet's transition moves them by.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheVictoryScreensSlideIn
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
        public IEnumerator ThenEachPanelComesFromItsOwnSide()
        {
            yield return UseCaseSpoils.Win(m_Input, UseCaseSpoils.SPOILS);

            Rect screen     = UseCaseSpoils.Part("Party").panel.visualTree.worldBound;
            Rect partyFirst = UseCaseSpoils.Part("Party").worldBound;
            Rect wonFirst   = UseCaseSpoils.Part("Won").worldBound;

            UseCaseClock.PlayInRealTime();

            float partyLast = partyFirst.xMin;
            float wonLast   = wonFirst.xMax;
            int   between   = 0;

            yield return Wait.Until(() =>
                                    {
                                        Rect party = UseCaseSpoils.Part("Party").worldBound;
                                        Rect won   = UseCaseSpoils.Part("Won").worldBound;

                                        between  += party.xMin > partyLast && won.xMax < wonLast ? 1 : 0;
                                        partyLast =  party.xMin;
                                        wonLast   =  won.xMax;

                                        return IsOn(party, screen) && IsOn(won, screen);
                                    }, 3f, "both panels came onto the screen");

            yield return UseCaseSpoils.Leave();

            Assert.That(partyFirst.xMax, Is.LessThanOrEqualTo(screen.xMin), "the party's panel starting off the left");
            Assert.That(wonFirst.xMin, Is.GreaterThanOrEqualTo(screen.xMax), "what was won starting off the right");
            Assert.That(between, Is.GreaterThan(1), "both moving in over several frames");
        }

        private static bool IsOn(Rect panel, Rect screen)
        {
            return panel.xMin >= screen.xMin && panel.xMax <= screen.xMax;
        }
    }
}
