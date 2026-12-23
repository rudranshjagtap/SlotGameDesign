using System.Collections;
using System.Linq;
using UnityEngine;

namespace SlotMachine
{
    /// <summary>
    /// Runs one round from bet to payout. The rules live in the Core classes and the visuals in the
    /// reels, lever and UI; this class only decides what happens in which order.
    /// </summary>
    public class SlotMachineController : MonoBehaviour
    {
        private const string ReadyMessage = "DRAG THE LEVER DOWN";
        private const string LowerBetMessage = "LOWER YOUR BET";

        [SerializeField] private SlotMachineConfig config;

        [Header("Machine")]
        [SerializeField] private Reel[] reels;
        [SerializeField] private Lever lever;
        [SerializeField] private SlotAudio sounds;

        [Header("UI")]
        [SerializeField] private HudView hud;
        [SerializeField] private PaytableView paytable;
        [SerializeField] private DepositPopup depositPopup;
        [SerializeField] private RefillPopup refillPopup;
        [SerializeField] private JackpotCelebration jackpotCelebration;
        [SerializeField] private WinFlash winFlash;
        [SerializeField] private LedBorder leds;

        [Header("Timing (seconds)")]
        [SerializeField] private float firstReelDuration = 1.4f;

        [Tooltip("Order in which the reels stop, as positions in the Reels list. Must name every reel once.")]
        [SerializeField] private int[] stopOrder = { 0, 1, 2 };

        [Tooltip("How much longer each reel spins than the one that stops before it.")]
        [SerializeField] private float delayBetweenStops = 0.8f;

        [Tooltip("Extra spin time for the last reel to stop when all the others match. Set to 0 to turn it off.")]
        [SerializeField] private float suspenseDuration = 1f;

        private PlayerCredits _credits;
        private SymbolPicker _picker;
        private int _betIndex;
        private bool _isBusy;

        private int Bet => config.BetOptions[_betIndex];

        /// <summary>The player cannot pay this bet but could pay the lowest one.</summary>
        private bool IsBetTooHigh => !_credits.CanAfford(Bet) && _credits.CanAfford(config.BetOptions[0]);

        private void Awake()
        {
            _credits = new PlayerCredits(config.StartingWallet, config.StartingCredits);
            _picker = new SymbolPicker(config.Symbols);
        }

        private void OnEnable()
        {
            lever.PullStarted += sounds.PlayLeverPull;
            lever.Pulled += TrySpin;
            lever.Latched += sounds.PlayLeverLatch;
            lever.Returned += sounds.PlayLeverReturn;
            hud.SpinClicked += TrySpin;
            hud.BetChangeClicked += ChangeBet;
            hud.DepositClicked += ShowDeposit;
            hud.WithdrawClicked += Withdraw;
            depositPopup.DepositConfirmed += Deposit;
            refillPopup.RefillAccepted += StartAgain;
        }

        private void OnDisable()
        {
            lever.PullStarted -= sounds.PlayLeverPull;
            lever.Pulled -= TrySpin;
            lever.Latched -= sounds.PlayLeverLatch;
            lever.Returned -= sounds.PlayLeverReturn;
            hud.SpinClicked -= TrySpin;
            hud.BetChangeClicked -= ChangeBet;
            hud.DepositClicked -= ShowDeposit;
            hud.WithdrawClicked -= Withdraw;
            depositPopup.DepositConfirmed -= Deposit;
            refillPopup.RefillAccepted -= StartAgain;
        }

        private void Start()
        {
            foreach (Reel reel in reels)
            {
                reel.Initialize(_picker);
            }

            paytable.Build(config.Symbols);
            ShowCredits();
            hud.SetLastWin(0);
            hud.SetMessage(ReadyMessage);
            RefreshControls();
        }

        private void TrySpin()
        {
            if (_isBusy)
            {
                return;
            }

            if (_credits.TryBet(Bet))
            {
                StartCoroutine(PlayRound());
            }
            else if (IsBetTooHigh)
            {
                hud.SetMessage(LowerBetMessage);
            }
            else
            {
                OfferMoreCredits();
            }
        }

        private IEnumerator PlayRound()
        {
            SetBusy(true);
            winFlash.Stop();
            leds.ShowSpin();
            lever.PlayPull();
            ShowCredits();
            hud.SetLastWin(0);
            hud.SetMessage("GOOD LUCK!");

            // The result is decided before the reels move, so the animation can never affect the odds.
            SymbolDefinition[] payline = reels.Select(_ => _picker.Pick()).ToArray();
            yield return SpinReels(payline);

            int payout = PayoutCalculator.Calculate(payline, Bet);
            if (payout > 0)
            {
                yield return PayOut(payout, payline[0].IsJackpot);
            }
            else
            {
                leds.ShowIdle();
                hud.SetMessage("TRY AGAIN!");
            }

            SetBusy(false);

            if (!_credits.CanAfford(config.BetOptions[0]))
            {
                OfferMoreCredits();
            }
        }

        /// <summary>Starts all reels together and waits for them to stop one after another.</summary>
        private IEnumerator SpinReels(SymbolDefinition[] payline)
        {
            int lastStop = stopOrder.Length - 1;
            SymbolDefinition[] shownBeforeLast = stopOrder.Take(lastStop).Select(reel => payline[reel]).ToArray();
            bool isSuspenseful = suspenseDuration > 0f && PayoutCalculator.IsWin(shownBeforeLast);
            Coroutine lastSpin = null;

            sounds.StartSpinLoop();
            for (int stop = 0; stop < stopOrder.Length; stop++)
            {
                float duration = firstReelDuration + stop * delayBetweenStops;
                if (stop == lastStop && isSuspenseful)
                {
                    duration += suspenseDuration;
                }

                int reel = stopOrder[stop];
                lastSpin = StartCoroutine(reels[reel].Spin(payline[reel], duration));
            }

            for (int stop = 0; stop < stopOrder.Length; stop++)
            {
                Reel reel = reels[stopOrder[stop]];
                yield return new WaitUntil(() => reel.IsLanding);
                sounds.PlayReelStop();

                if (stop == lastStop - 1 && isSuspenseful)
                {
                    hud.SetMessage("ONE MORE...");
                }
            }

            sounds.StopSpinLoop();
            yield return lastSpin;
        }

        private IEnumerator PayOut(int payout, bool isJackpot)
        {
            _credits.AddWinnings(payout);
            ShowCredits();
            hud.SetLastWin(payout);
            hud.SetMessage(isJackpot ? "JACKPOT!" : $"YOU WIN {payout:N0}!");

            winFlash.Play(isJackpot);
            foreach (Reel reel in reels)
            {
                reel.PlayWinAnimation();
            }

            if (isJackpot)
            {
                sounds.PlayJackpot();
                yield return jackpotCelebration.Play(payout);
            }
            else
            {
                sounds.PlayWin();
            }
        }

        private void ChangeBet(int step)
        {
            _betIndex = Mathf.Clamp(_betIndex + step, 0, config.BetOptions.Count - 1);
            hud.SetMessage(IsBetTooHigh ? LowerBetMessage : ReadyMessage);
            RefreshControls();
        }

        /// <summary>The machine is empty: refill it from the wallet, or start over if that is empty too.</summary>
        private void OfferMoreCredits()
        {
            sounds.PlayOutOfCredits();

            if (_credits.Wallet > 0)
            {
                ShowDeposit();
            }
            else
            {
                refillPopup.Show();
            }
        }

        private void ShowDeposit()
        {
            depositPopup.Show(_credits.Wallet, config.StartingCredits, config.DepositStep);
        }

        private void Deposit(int amount)
        {
            if (_credits.TryDeposit(amount))
            {
                ShowCredits();
                RefreshControls();
                hud.SetMessage($"DEPOSITED {amount:N0}");
            }
        }

        private void StartAgain()
        {
            _credits = new PlayerCredits(config.StartingWallet, config.StartingCredits);
            ShowCredits();
            RefreshControls();
            hud.SetMessage(ReadyMessage);
        }

        private void Withdraw()
        {
            int amount = _credits.WithdrawAll();
            ShowCredits();
            RefreshControls();
            hud.SetMessage($"WITHDREW {amount:N0}");
        }

        private void ShowCredits() => hud.SetCredits(_credits);

        private void SetBusy(bool isBusy)
        {
            _isBusy = isBusy;
            RefreshControls();
        }

        private void RefreshControls()
        {
            hud.SetBet(Bet, _betIndex > 0, _betIndex < config.BetOptions.Count - 1, !_isBusy);
            hud.SetCashButtons(!_isBusy && _credits.Wallet > 0, !_isBusy && _credits.Balance > 0);
        }
    }
}
