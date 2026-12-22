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
        [SerializeField] private SlotMachineConfig config;

        [Header("Machine")]
        [SerializeField] private Reel[] reels;
        [SerializeField] private Lever lever;
        [SerializeField] private SlotAudio sounds;

        [Header("UI")]
        [SerializeField] private HudView hud;
        [SerializeField] private PaytableView paytable;
        [SerializeField] private RefillPopup refillPopup;
        [SerializeField] private JackpotCelebration jackpotCelebration;
        [SerializeField] private WinFlash winFlash;
        [SerializeField] private LedBorder leds;

        [Header("Timing (seconds)")]
        [SerializeField] private float firstReelDuration = 1.4f;

        [Tooltip("Order in which the reels stop, as positions in the Reels list. Must name every reel once.")]
        [SerializeField] private int[] stopOrder = { 0, 2, 1 };

        [Tooltip("How much longer each reel spins than the one that stops before it.")]
        [SerializeField] private float delayBetweenStops = 0.5f;

        [Tooltip("Extra spin time for the last reel to stop when all the others match. Set to 0 to turn it off.")]
        [SerializeField] private float suspenseDuration = 1f;

        private Wallet _wallet;
        private SymbolPicker _picker;
        private int _betIndex;
        private bool _isBusy;

        private int Bet => config.BetOptions[_betIndex];

        private void Awake()
        {
            _wallet = new Wallet(config.StartingCredits);
            _picker = new SymbolPicker(config.Symbols);
        }

        private void OnEnable()
        {
            lever.Pulled += TrySpin;
            hud.SpinClicked += TrySpin;
            hud.BetChangeClicked += ChangeBet;
            hud.DepositClicked += Deposit;
            hud.WithdrawClicked += Withdraw;
            refillPopup.RefillAccepted += Deposit;
        }

        private void OnDisable()
        {
            lever.Pulled -= TrySpin;
            hud.SpinClicked -= TrySpin;
            hud.BetChangeClicked -= ChangeBet;
            hud.DepositClicked -= Deposit;
            hud.WithdrawClicked -= Withdraw;
            refillPopup.RefillAccepted -= Deposit;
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
            hud.SetMessage("DRAG THE LEVER DOWN");
            RefreshControls();
        }

        private void TrySpin()
        {
            if (_isBusy)
            {
                return;
            }

            if (_wallet.TryBet(Bet))
            {
                StartCoroutine(PlayRound());
            }
            else if (_wallet.CanAfford(config.BetOptions[0]))
            {
                hud.SetMessage("LOWER YOUR BET");
            }
            else
            {
                OfferRefill();
            }
        }

        private IEnumerator PlayRound()
        {
            SetBusy(true);
            winFlash.Stop();
            leds.ShowSpin();
            lever.PlayPull();
            sounds.PlayLever();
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

            if (!_wallet.CanAfford(config.BetOptions[0]))
            {
                OfferRefill();
            }
        }

        /// <summary>Starts all reels together and waits for them to stop one after another.</summary>
        private IEnumerator SpinReels(SymbolDefinition[] payline)
        {
            int lastStop = stopOrder.Length - 1;
            SymbolDefinition[] shownBeforeLast = stopOrder.Take(lastStop).Select(reel => payline[reel]).ToArray();
            bool isSuspenseful = suspenseDuration > 0f && PayoutCalculator.IsWin(shownBeforeLast);
            var spins = new Coroutine[stopOrder.Length];

            sounds.StartSpinLoop();
            for (int stop = 0; stop < stopOrder.Length; stop++)
            {
                float duration = firstReelDuration + stop * delayBetweenStops;
                if (stop == lastStop && isSuspenseful)
                {
                    duration += suspenseDuration;
                }

                int reel = stopOrder[stop];
                spins[stop] = StartCoroutine(reels[reel].Spin(payline[reel], duration));
            }

            for (int stop = 0; stop < stopOrder.Length; stop++)
            {
                yield return spins[stop];
                sounds.PlayReelStop();

                if (stop == lastStop - 1 && isSuspenseful)
                {
                    hud.SetMessage("ONE MORE...");
                }
            }

            sounds.StopSpinLoop();
        }

        private IEnumerator PayOut(int payout, bool isJackpot)
        {
            _wallet.AddWinnings(payout);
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
            RefreshControls();
        }

        private void OfferRefill()
        {
            sounds.PlayOutOfCredits();
            refillPopup.Show(config.StartingCredits);
        }

        /// <summary>Adds a fresh stack of simulated credits, from the deposit button or the refill popup.</summary>
        private void Deposit()
        {
            _wallet.Deposit(config.StartingCredits);
            ShowCredits();
            RefreshControls();
            hud.SetMessage($"DEPOSITED {config.StartingCredits:N0}");
        }

        private void Withdraw()
        {
            int amount = _wallet.WithdrawAll();
            ShowCredits();
            RefreshControls();
            hud.SetMessage($"WITHDREW {amount:N0}");
        }

        private void ShowCredits() => hud.SetCredits(_wallet.Balance, _wallet.NetEarned);

        private void SetBusy(bool isBusy)
        {
            _isBusy = isBusy;
            RefreshControls();
        }

        private void RefreshControls()
        {
            hud.SetBet(Bet, _betIndex > 0, _betIndex < config.BetOptions.Count - 1, !_isBusy);
            hud.SetCashButtons(!_isBusy, !_isBusy && _wallet.Balance > 0);
        }
    }
}
