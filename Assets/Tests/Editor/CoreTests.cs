using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SlotMachine.Tests
{
    public class CoreTests
    {
        private static SymbolDefinition CreateSymbol(int payout, int weight)
        {
            var symbol = ScriptableObject.CreateInstance<SymbolDefinition>();
            var serialized = new SerializedObject(symbol);
            serialized.FindProperty("payoutMultiplier").intValue = payout;
            serialized.FindProperty("weight").intValue = weight;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return symbol;
        }

        [Test]
        public void MatchingPayline_PaysBetTimesMultiplier()
        {
            SymbolDefinition bell = CreateSymbol(payout: 10, weight: 1);
            Assert.AreEqual(500, PayoutCalculator.Calculate(new[] { bell, bell, bell }, 50));
        }

        [Test]
        public void MixedPayline_PaysNothing()
        {
            SymbolDefinition bell = CreateSymbol(payout: 10, weight: 1);
            SymbolDefinition cherry = CreateSymbol(payout: 5, weight: 1);
            Assert.AreEqual(0, PayoutCalculator.Calculate(new[] { bell, bell, cherry }, 50));
        }

        [Test]
        public void Rolls_AreSharedOutByWeight()
        {
            int[] weights = { 2, 0, 3 };
            int[] picks = Enumerable.Range(0, 5).Select(roll => SymbolPicker.IndexForRoll(weights, roll)).ToArray();
            CollectionAssert.AreEqual(new[] { 0, 0, 2, 2, 2 }, picks);
        }

        [Test]
        public void Credits_RefuseToOverspend()
        {
            var credits = new PlayerCredits(wallet: 500, balance: 100);
            Assert.IsFalse(credits.TryBet(101));
            Assert.IsFalse(credits.TryDeposit(501));
            Assert.IsTrue(credits.TryBet(100));
            Assert.AreEqual(0, credits.Balance);
            Assert.AreEqual(500, credits.Wallet);
        }

        [Test]
        public void Credits_MoveBetweenTheWalletAndTheMachine()
        {
            var credits = new PlayerCredits(wallet: 5000, balance: 100);
            credits.TryBet(50);
            credits.AddWinnings(250);

            Assert.IsTrue(credits.TryDeposit(1000));
            Assert.AreEqual(1300, credits.Balance);
            Assert.AreEqual(4000, credits.Wallet);

            credits.TryBet(100);
            Assert.AreEqual(1200, credits.WithdrawAll());
            Assert.AreEqual(0, credits.Balance);
            Assert.AreEqual(5200, credits.Wallet);
        }

        [Test]
        public void DepositAmount_StaysBetweenOneStepAndTheWholeWallet()
        {
            Assert.AreEqual(500, DepositPopup.LimitAmount(0, 500, 5000));
            Assert.AreEqual(5000, DepositPopup.LimitAmount(5500, 500, 5000));
            Assert.AreEqual(300, DepositPopup.LimitAmount(0, 500, 300));
        }

        [Test]
        public void LedBorder_GoesRoundTheEdgeClockwise()
        {
            var rect = new Rect(0f, 0f, 10f, 4f);
            Assert.AreEqual(new Vector2(0f, 4f), LedBorder.PointOnEdge(rect, 0f));
            Assert.AreEqual(new Vector2(10f, 3f), LedBorder.PointOnEdge(rect, 11f));
            Assert.AreEqual(new Vector2(9f, 0f), LedBorder.PointOnEdge(rect, 15f));
            Assert.AreEqual(new Vector2(0f, 1f), LedBorder.PointOnEdge(rect, 25f));
        }

        [Test]
        public void ReelMotion_MovesForwardThenStopsExactlyOnTheSymbol()
        {
            const float duration = 1.5f;
            const int distance = 24;
            float previous = 0f;

            for (float time = 0f; time < duration; time += 0.01f)
            {
                float travelled = ReelMotion.Travelled(time, duration, distance);
                Assert.GreaterOrEqual(travelled, previous);
                previous = travelled;
            }

            Assert.AreEqual(0f, ReelMotion.Travelled(0f, duration, distance));
            Assert.AreEqual(distance, ReelMotion.Travelled(duration + ReelMotion.SettleDuration, duration, distance));
        }

        [Test]
        public void Lever_IsHeavyAtTheStartAndLightAtTheEnd()
        {
            float firstQuarter = Lever.ResistedPull(0.25f, 2f);
            float lastQuarter = 1f - Lever.ResistedPull(0.75f, 2f);

            Assert.Less(firstQuarter, lastQuarter);
            Assert.AreEqual(0f, Lever.ResistedPull(-1f, 2f));
            Assert.AreEqual(1f, Lever.ResistedPull(2f, 2f));
        }

        [Test]
        public void GameConfig_FavoursTheHouse()
        {
            var config = AssetDatabase.LoadAssetAtPath<SlotMachineConfig>("Assets/Data/SlotMachineConfig.asset");
            float totalWeight = config.Symbols.Sum(symbol => symbol.Weight);

            // Expected return per credit bet: the chance of three in a row times what it pays.
            float expectedReturn = config.Symbols.Sum(
                symbol => Mathf.Pow(symbol.Weight / totalWeight, 3) * symbol.PayoutMultiplier);

            Assert.That(expectedReturn, Is.InRange(0.85f, 0.98f));
        }
    }
}
