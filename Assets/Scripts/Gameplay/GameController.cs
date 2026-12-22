using System.Collections;
using System.Linq;
using SlotGame.Core;
using SlotGame.Data;
using SlotGame.Presentation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SlotGame.Gameplay
{
    /// <summary>
    /// Connects the rules (<see cref="SlotMachine"/>) with the views and runs the spin sequence.
    /// The views never talk to the rules or to each other's input; everything passes through here.
    /// </summary>
    public sealed class GameController : MonoBehaviour
    {
        private const string IdleMessage = "PULL THE LEVER!";

        [SerializeField] private SlotMachineConfig _config;

        [Header("Views")]
        [SerializeField] private ReelGroupView _reels;
        [SerializeField] private LeverView _lever;
        [SerializeField] private BetSelectorView _betSelector;
        [SerializeField] private HudView _hud;
        [SerializeField] private PaytableView _paytable;
        [SerializeField] private WinPresenter _winPresenter;
        [SerializeField] private ConfirmPopup _popup;
        [SerializeField] private SoundPlayer _sound;

        [Header("Input")]
        [SerializeField] private InputAction _spinAction = new InputAction("Spin", binding: "<Keyboard>/space");

        [Tooltip("Pause before a free spin starts on its own.")]
        [SerializeField, Min(0f)] private float _freeSpinDelay = 0.7f;

        private readonly CryptoRandomSource _random = new CryptoRandomSource();
        private SlotMachine _machine;
        private bool _isBusy;

        /// <summary>The bet the next spin will be played at.</summary>
        private int ActiveBet => _machine.HasFreeSpins ? _machine.FreeSpinBet : _betSelector.CurrentBet;

        private void OnEnable()
        {
            _lever.Clicked += RequestSpin;
            _hud.SpinClicked += RequestSpin;
            _hud.SoundClicked += ToggleSound;
            _hud.RestartClicked += AskToRestart;
            _betSelector.BetChanged += OnBetChanged;
            _reels.ReelLanded += _sound.PlayReelStop;
            _spinAction.performed += OnSpinAction;
            _spinAction.Enable();
        }

        private void OnDisable()
        {
            _lever.Clicked -= RequestSpin;
            _hud.SpinClicked -= RequestSpin;
            _hud.SoundClicked -= ToggleSound;
            _hud.RestartClicked -= AskToRestart;
            _betSelector.BetChanged -= OnBetChanged;
            _reels.ReelLanded -= _sound.PlayReelStop;
            _spinAction.performed -= OnSpinAction;
            _spinAction.Disable();
        }

        private void Start()
        {
            SymbolDefinition topSymbol = _config.Symbols.First(symbol => symbol.WinsJackpot);
            _reels.Initialize(_config.CreateReelStrip(), id => _config.GetSymbol(id).Sprite, topSymbol.Id);
            _betSelector.Initialize(_config.BetOptions);
            _paytable.Initialize(_config.Symbols);
            _hud.ShowSoundState(!_sound.IsMuted);

            StartGame(PlayerProgress.Load() ?? CreateNewProgress());
        }

        private void OnDestroy() => _random.Dispose();

        private PlayerProgress CreateNewProgress() => new PlayerProgress
        {
            Balance = _config.StartingCredits,
            JackpotPool = _config.JackpotSeed
        };

        private void StartGame(PlayerProgress progress)
        {
            ReelStrip strip = _config.CreateReelStrip();
            _machine = new SlotMachine(
                Enumerable.Repeat(strip, _reels.ReelCount).ToArray(),
                _config.CreatePayoutTable(),
                _random,
                new Wallet(progress.Balance),
                new ProgressiveJackpot(
                    _config.JackpotSeed, _config.JackpotContribution, _config.MaxBet, progress.JackpotPool),
                progress.FreeSpinsRemaining,
                progress.FreeSpinBet);
            SaveProgress();

            _betSelector.Select(ActiveBet);
            _winPresenter.Clear();
            _hud.SetValuesImmediately(_machine.Wallet.Balance, 0, _machine.Jackpot.PrizeFor(ActiveBet));
            _paytable.ShowPayoutsFor(ActiveBet);
            _hud.ShowMessage(IdleMessage);
            SetBusy(false);

            // A saved game can end in the middle of a free spin round or without enough credits.
            ContinueAfterSpin();
        }

        private void OnSpinAction(InputAction.CallbackContext context) => RequestSpin();

        private void RequestSpin()
        {
            if (_isBusy || _popup.IsOpen)
            {
                return;
            }

            if (!_machine.TrySpin(_betSelector.CurrentBet, out SpinResult result))
            {
                _sound.PlayDenied();
                _hud.ShowMessage("NOT ENOUGH CREDITS - LOWER YOUR BET");
                return;
            }

            // Saved before the reels turn: the result is already final, even if the tab is closed now.
            SaveProgress();
            StartCoroutine(PlaySpin(result));
        }

        private IEnumerator PlaySpin(SpinResult result)
        {
            SetBusy(true);
            _winPresenter.Clear();
            _hud.ClearLastWin();
            _paytable.ShowPayoutsFor(result.Bet);

            // The wallet already holds the winnings. Leave them out so the display cannot spoil the result.
            _hud.ShowBalance(_machine.Wallet.Balance - result.TotalPayout);
            if (!result.IsJackpot)
            {
                _hud.ShowJackpot(_machine.Jackpot.PrizeFor(result.Bet));
            }

            _hud.ShowMessage(result.WasFreeSpin
                ? $"FREE SPIN - {_machine.FreeSpinsRemaining - result.FreeSpinsAwarded} LEFT"
                : "GOOD LUCK!");

            _lever.PlayPull();
            _sound.PlayLever();
            _sound.StartSpinLoop();
            yield return _reels.Spin(result);
            _sound.StopSpinLoop();

            if (result.IsWin)
            {
                yield return PresentWin(result);
            }
            else
            {
                _hud.ShowMessage(IdleMessage);
            }

            SetBusy(false);
            ContinueAfterSpin();
        }

        private IEnumerator PresentWin(SpinResult result)
        {
            _hud.ShowLastWin(result.TotalPayout);
            _hud.ShowBalance(_machine.Wallet.Balance);
            _hud.ShowMessage(result.IsJackpot
                ? $"JACKPOT! {CreditFormat.Format(result.TotalPayout)}"
                : $"YOU WIN {CreditFormat.Format(result.TotalPayout)}!");
            yield return _winPresenter.Present(result, _config.GetSymbol(result.WinningSymbol.Value));

            _hud.ShowJackpot(_machine.Jackpot.PrizeFor(result.Bet));
            if (result.FreeSpinsAwarded > 0)
            {
                _sound.PlayFreeSpins();
                _hud.ShowMessage($"{result.FreeSpinsAwarded} FREE SPINS!");
                yield return new WaitForSeconds(1.5f);
            }
        }

        /// <summary>Starts the next free spin, or offers new credits when the player cannot go on.</summary>
        private void ContinueAfterSpin()
        {
            if (_machine.HasFreeSpins)
            {
                StartCoroutine(StartFreeSpin());
                return;
            }

            // After the last free spin, the displays return to the bet that is selected.
            _hud.ShowJackpot(_machine.Jackpot.PrizeFor(ActiveBet));
            _paytable.ShowPayoutsFor(ActiveBet);

            if (!_machine.Wallet.CanAfford(_config.MinBet))
            {
                _popup.Show(
                    "OUT OF CREDITS",
                    $"Start again with {CreditFormat.Format(_config.StartingCredits)} credits?",
                    OnRestartAnswered);
            }
        }

        private IEnumerator StartFreeSpin()
        {
            SetBusy(true);
            yield return new WaitForSeconds(_freeSpinDelay);
            SetBusy(false);
            RequestSpin();
        }

        private void AskToRestart()
        {
            if (_isBusy || _popup.IsOpen)
            {
                return;
            }

            _sound.PlayClick();
            _popup.Show(
                "NEW GAME",
                $"Give up your balance and restart with {CreditFormat.Format(_config.StartingCredits)} credits?",
                OnRestartAnswered);
        }

        private void OnRestartAnswered(bool isConfirmed)
        {
            _sound.PlayClick();
            if (!isConfirmed)
            {
                return;
            }

            // The jackpot belongs to the machine, so a new player inherits it.
            PlayerProgress progress = CreateNewProgress();
            progress.JackpotPool = _machine.Jackpot.Pool;
            StartGame(progress);
        }

        private void OnBetChanged(int bet)
        {
            _sound.PlayClick();
            _paytable.ShowPayoutsFor(bet);
            _hud.ShowJackpot(_machine.Jackpot.PrizeFor(bet));
            _hud.ShowMessage(IdleMessage);
        }

        private void ToggleSound()
        {
            _sound.ToggleMuted();
            _sound.PlayClick();
            _hud.ShowSoundState(!_sound.IsMuted);
        }

        private void SetBusy(bool isBusy)
        {
            _isBusy = isBusy;
            _lever.SetInteractable(!isBusy);
            _hud.SetInteractable(!isBusy);
            _betSelector.SetInteractable(!isBusy);
        }

        private void SaveProgress() => new PlayerProgress
        {
            Balance = _machine.Wallet.Balance,
            JackpotPool = _machine.Jackpot.Pool,
            FreeSpinsRemaining = _machine.FreeSpinsRemaining,
            FreeSpinBet = _machine.FreeSpinBet
        }.Save();
    }
}
