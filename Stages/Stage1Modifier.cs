using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using ModCommon.Util;
using UnityEngine;

namespace RadianceRush.Stages
{
    internal class Stage1BeamSweeperClone : MonoBehaviour
    {
        private PlayMakerFSM _control;

        private void Awake()
        {
            RadianceRush.Instance.Log("[Stage1BeamSweeperClone] Awake.");
            _control = gameObject.LocateMyFSM("Control");
        }

        private void Start()
        {
            RadianceRush.Instance.Log("[Stage1BeamSweeperClone] Configurando beam sweeper clonado.");
            _control.GetAction<GetOwner>("Init", 0).storeGameObject = gameObject;


            _control.ChangeTransition("Idle", "BEAM SWEEP L", "Beam Sweep R");
            _control.ChangeTransition("Idle", "BEAM SWEEP R", "Beam Sweep L");
            _control.ChangeTransition("Idle", "BEAM SWEEP L 2", "Beam Sweep R 2");
            _control.ChangeTransition("Idle", "BEAM SWEEP R 2", "Beam Sweep L 2");

            _control.RemoveAction("Beam Sweep L", 0);
            _control.RemoveAction("Beam Sweep R", 0);
            _control.RemoveAction("Beam Sweep L 2", 0);
            _control.RemoveAction("Beam Sweep R 2", 2);

            RadianceRush.Instance.Log("[Stage1BeamSweeperClone] Configuracion completa.");
        }
    }


    internal class Stage1Modifier : MonoBehaviour
    {
        private const int ExtraHP = 2000;
        private const int FullSpikesHealth = 750;
        private const int OnePlatHealth = 500;
        private const int PlatSpikesHealth = 500;

        private GameObject _spikeMaster;
        private GameObject _spikeTemplate;
        private GameObject _spikeClone;
        private GameObject _spikeClone2;
        private GameObject _spikeClone3;
        private GameObject _spikeClone4;
        private GameObject _spikeClone5;
        private GameObject _beamsweeper;
        private GameObject _beamsweeper2;
        private GameObject _knight;

        private HealthManager _hm;
        private PlayMakerFSM _attackChoices;
        private PlayMakerFSM _attackCommands;
        private PlayMakerFSM _control;
        private PlayMakerFSM _phaseControl;
        private PlayMakerFSM _spikeMasterControl;
        private PlayMakerFSM _beamsweepercontrol;
        private PlayMakerFSM _beamsweeper2control;
        private PlayMakerFSM _spellControl;

        private int _cwRepeats = 0;
        private bool _fullSpikesSet = false;
        private bool _disableBeamSet = false;
        private bool _arena2Set = false;
        private bool _onePlatSet = false;
        private bool _platSpikesSet = false;

        private void Awake()
        {
            RadianceRush.Instance.Log("[Stage1Modifier] Awake. Obteniendo referencias...");

            _hm = gameObject.GetComponent<HealthManager>();
            _attackChoices = gameObject.LocateMyFSM("Attack Choices");
            _attackCommands = gameObject.LocateMyFSM("Attack Commands");
            _control = gameObject.LocateMyFSM("Control");
            _phaseControl = gameObject.LocateMyFSM("Phase Control");

            _spikeMaster = GameObject.Find("Spike Control");
            if (_spikeMaster == null)
                RadianceRush.Instance.Log("[Stage1Modifier] ERROR: 'Spike Control' no encontrado.");

            _spikeMasterControl = _spikeMaster?.LocateMyFSM("Control");
            _spikeTemplate = GameObject.Find("Radiant Spike");

            if (_spikeTemplate == null)
                RadianceRush.Instance.Log("[Stage1Modifier] ERROR: 'Radiant Spike' no encontrado.");

            _beamsweeper = GameObject.Find("Beam Sweeper");
            if (_beamsweeper == null)
                RadianceRush.Instance.Log("[Stage1Modifier] ERROR: 'Beam Sweeper' no encontrado.");

            if (_beamsweeper != null)
            {
                _beamsweeper2 = Instantiate(_beamsweeper);
                _beamsweeper2.AddComponent<Stage1BeamSweeperClone>();
                _beamsweepercontrol = _beamsweeper.LocateMyFSM("Control");
                _beamsweeper2control = _beamsweeper2.LocateMyFSM("Control");
                RadianceRush.Instance.Log("[Stage1Modifier] Beam Sweeper clonado correctamente.");
            }

            _knight = GameObject.Find("Knight");
            if (_knight == null)
                RadianceRush.Instance.Log("[Stage1Modifier] ERROR: 'Knight' no encontrado.");

            _spellControl = _knight?.LocateMyFSM("Spell Control");

            RadianceRush.Instance.Log("[Stage1Modifier] Awake completo.");
        }

        private void Start()
        {
            RadianceRush.Instance.Log("[Stage1Modifier] Start. Aplicando modificadores de combate...");

            _hm.hp += ExtraHP;
            RadianceRush.Instance.Log($"[Stage1Modifier] HP aumentado en {ExtraHP}. HP actual: {_hm.hp}.");

            _phaseControl.FsmVariables.GetFsmInt("P2 Spike Waves").Value += 1750;
            _phaseControl.FsmVariables.GetFsmInt("P3 A1 Rage").Value += 1000;
            _phaseControl.FsmVariables.GetFsmInt("P4 Stun1").Value += 1000;
            _phaseControl.FsmVariables.GetFsmInt("P5 Acend").Value += 1000;
            FsmutilExt.GetAction<SetHP>(_control, "Scream", 7).hp = 2000;

            RadianceRush.Instance.Log("[Stage1Modifier] Variables de fase ajustadas.");

            if (_spikeTemplate != null)
            {
                _spikeClone = Instantiate(_spikeTemplate);
                _spikeClone.transform.SetPositionX(58f);
                _spikeClone.transform.SetPositionY(153.8f);

                _spikeClone2 = Instantiate(_spikeTemplate);
                _spikeClone2.transform.SetPositionX(57.5f);
                _spikeClone2.transform.SetPositionY(153.8f);

                _spikeClone3 = Instantiate(_spikeTemplate);
                _spikeClone3.transform.SetPositionX(57f);
                _spikeClone3.transform.SetPositionY(153.8f);

                _spikeClone4 = Instantiate(_spikeTemplate);
                _spikeClone4.transform.SetPositionX(58.5f);
                _spikeClone4.transform.SetPositionY(153.8f);

                _spikeClone5 = Instantiate(_spikeTemplate);
                _spikeClone5.transform.SetPositionX(59f);
                _spikeClone5.transform.SetPositionY(153.8f);

                _spikeClone.LocateMyFSM("Control").SendEvent("DOWN");
                _spikeClone2.LocateMyFSM("Control").SendEvent("DOWN");
                _spikeClone3.LocateMyFSM("Control").SendEvent("DOWN");
                _spikeClone4.LocateMyFSM("Control").SendEvent("DOWN");
                _spikeClone5.LocateMyFSM("Control").SendEvent("DOWN");

                RadianceRush.Instance.Log("[Stage1Modifier] Spike clones instanciados y enviados DOWN.");
            }

            // Orbs
            FsmutilExt.GetAction<Wait>(_attackCommands, "Orb Antic", 0).time = 0.1f;
            FsmutilExt.GetAction<SetIntValue>(_attackCommands, "Orb Antic", 1).intValue = 12;
            FsmutilExt.GetAction<RandomInt>(_attackCommands, "Orb Antic", 2).min = 10;
            FsmutilExt.GetAction<RandomInt>(_attackCommands, "Orb Antic", 2).max = 14;
            FsmutilExt.GetAction<Wait>(_attackCommands, "Orb Summon", 2).time = 0.1f;
            FsmutilExt.GetAction<Wait>(_attackCommands, "Orb Pause", 0).time = 0.1f;
            FsmutilExt.GetAction<Wait>(_attackChoices, "Orb Recover", 0).time = 0.5f;

            // CW/CCW
            FsmutilExt.GetAction<Wait>(_attackCommands, "CW Repeat", 0).time = -0.5f;
            FsmutilExt.GetAction<Wait>(_attackCommands, "CCW Repeat", 0).time = -0.5f;
            FsmutilExt.GetAction<FloatAdd>(_attackCommands, "CW Restart", 2).add = -10f;
            FsmutilExt.GetAction<FloatAdd>(_attackCommands, "CCW Restart", 2).add = 10f;
            FsmutilExt.RemoveAction(_attackCommands, "CW Restart", 1);
            FsmutilExt.RemoveAction(_attackCommands, "CCW Restart", 1);

            // Beam sweeps
            FsmutilExt.GetAction<Wait>(_attackChoices, "Beam Sweep L", 0).time = 0.5f;
            FsmutilExt.GetAction<Wait>(_attackChoices, "Beam Sweep R", 0).time = 0.5f;
            FsmutilExt.ChangeTransition(_attackChoices, "A1 Choice", "BEAM SWEEP R", "Beam Sweep L");
            FsmutilExt.ChangeTransition(_attackChoices, "A2 Choice", "BEAM SWEEP R", "Beam Sweep L 2");
            FsmutilExt.GetAction<Wait>(_attackChoices, "Beam Sweep L 2", 0).time = 5.05f;
            FsmutilExt.GetAction<Wait>(_attackChoices, "Beam Sweep R 2", 0).time = 5.05f;
            FsmutilExt.GetAction<SendEventByName>(_attackChoices, "Beam Sweep L 2", 1).sendEvent = "BEAM SWEEP L";
            FsmutilExt.GetAction<SendEventByName>(_attackChoices, "Beam Sweep R 2", 1).sendEvent = "BEAM SWEEP R";

            // Eye beams
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 1", 9).delay = 0.3f;
            FsmutilExt.GetAction<Wait>(_attackCommands, "EB 1", 10).time = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 2", 9).delay = 0.3f;
            FsmutilExt.GetAction<Wait>(_attackCommands, "EB 2", 10).time = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 3", 9).delay = 0.3f;
            FsmutilExt.GetAction<Wait>(_attackCommands, "EB 3", 10).time = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 4", 4).delay = 0.3f;
            FsmutilExt.GetAction<Wait>(_attackCommands, "EB 4", 5).time = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 5", 5).delay = 0.3f;
            FsmutilExt.GetAction<Wait>(_attackCommands, "EB 5", 6).time = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 6", 5).delay = 0.3f;
            FsmutilExt.GetAction<Wait>(_attackCommands, "EB 6", 6).time = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 7", 8).delay = 0.3f;
            FsmutilExt.GetAction<Wait>(_attackCommands, "EB 7", 9).time = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 8", 8).delay = 0.3f;
            FsmutilExt.GetAction<Wait>(_attackCommands, "EB 8", 9).time = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 9", 8).delay = 0.3f;
            FsmutilExt.GetAction<Wait>(_attackCommands, "EB 9", 9).time = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "Aim", 10).delay = 1f;
            FsmutilExt.GetAction<Wait>(_attackCommands, "Aim", 11).time = 0.5f;
            FsmutilExt.GetAction<Wait>(_attackCommands, "Eb Extra Wait", 0).time = 0.05f;

            // Nail sweeps
            FsmutilExt.GetAction<SendEventByName>(_attackChoices, "Nail Top Sweep", 1).delay = 0.35f;
            FsmutilExt.GetAction<SendEventByName>(_attackChoices, "Nail Top Sweep", 2).delay = 0.7f;
            FsmutilExt.GetAction<SendEventByName>(_attackChoices, "Nail Top Sweep", 3).delay = 1.05f;
            FsmutilExt.GetAction<Wait>(_attackChoices, "Nail Top Sweep", 4).time = 2.3f;
            FsmutilExt.GetAction<Wait>(_control, "Rage Comb", 0).time = 0.35f;
            FsmutilExt.GetAction<SendEventByName>(_attackChoices, "Nail L Sweep", 1).delay = 0.25f;
            FsmutilExt.GetAction<SendEventByName>(_attackChoices, "Nail L Sweep", 1).delay = 1.85f;
            FsmutilExt.GetAction<SendEventByName>(_attackChoices, "Nail L Sweep", 2).delay = 3.45f;
            FsmutilExt.GetAction<Wait>(_attackChoices, "Nail L Sweep", 3).time = 5f;
            FsmutilExt.GetAction<SendEventByName>(_attackChoices, "Nail R Sweep", 1).delay = 0.25f;
            FsmutilExt.GetAction<SendEventByName>(_attackChoices, "Nail R Sweep", 1).delay = 1.85f;
            FsmutilExt.GetAction<SendEventByName>(_attackChoices, "Nail R Sweep", 2).delay = 3.45f;
            FsmutilExt.GetAction<Wait>(_attackChoices, "Nail R Sweep", 3).time = 5f;

            AddNailWall("Nail L Sweep", "COMB R", 1.3f, 1);
            AddNailWall("Nail R Sweep", "COMB L", 1.3f, 1);
            AddNailWall("Nail L Sweep", "COMB R", 2.9f, 1);
            AddNailWall("Nail R Sweep", "COMB L", 2.9f, 1);
            AddNailWall("Nail L Sweep 2", "COMB R2", 1f, 1);
            AddNailWall("Nail R Sweep 2", "COMB L2", 1f, 1);

            RadianceRush.Instance.Log("[Stage1Modifier] Start completo. Todos los modificadores aplicados.");
        }

        private void Update()
        {
            if (_attackCommands.FsmVariables.GetFsmBool("Repeated").Value)
            {
                switch (_cwRepeats)
                {
                    case 0:
                        _cwRepeats = 1;
                        _attackCommands.FsmVariables.GetFsmBool("Repeated").Value = false;
                        break;
                    case 1:
                        _cwRepeats = 2;
                        break;
                }
            }
            else if (_cwRepeats == 2)
            {
                _cwRepeats = 0;
            }

            // Sincronizamos el beam sweeper clonado con el original
            if (_beamsweepercontrol != null && _beamsweeper2control != null &&
                _beamsweepercontrol.ActiveStateName == _beamsweeper2control.ActiveStateName)
            {
                string state = _beamsweepercontrol.ActiveStateName;
                if (state == "Beam Sweep L")
                    _beamsweeper2control.ChangeState(GetFsmEventByName(_beamsweeper2control, "BEAM SWEEP R"));
                else if (state == "Beam Sweep R")
                    _beamsweeper2control.ChangeState(GetFsmEventByName(_beamsweeper2control, "BEAM SWEEP L"));
            }

            // Full spikes al bajar de cierto HP
            if (!_fullSpikesSet && _spikeMasterControl != null &&
                _hm.hp < _phaseControl.FsmVariables.GetFsmInt("P2 Spike Waves").Value - FullSpikesHealth)
            {
                _fullSpikesSet = true;
                RadianceRush.Instance.Log("[Stage1Modifier] Activando full spikes.");
                SetFullSpikes();
            }

            if (!_disableBeamSet &&
                _hm.hp < _phaseControl.FsmVariables.GetFsmInt("P3 A1 Rage").Value + 30)
            {
                _disableBeamSet = true;
                RadianceRush.Instance.Log("[Stage1Modifier] Desactivando beam en fase rage.");
                FsmutilExt.ChangeTransition(_attackChoices, "A1 Choice", "BEAM SWEEP L", "Orb Wait");
                FsmutilExt.ChangeTransition(_attackChoices, "A1 Choice", "BEAM SWEEP R", "Eye Beam Wait");
            }

            // Arena 2
            if (!_arena2Set && _attackChoices.FsmVariables.GetFsmInt("Arena").Value == 2)
            {
                _arena2Set = true;
                RadianceRush.Instance.Log("[Stage1Modifier] Entrando a Arena 2. Ajustando beam sweepers.");
                SetArena2();
            }

            if (gameObject.transform.position.y < 150f) return;

            if (!_onePlatSet &&
                _hm.hp < _phaseControl.FsmVariables.GetFsmInt("P5 Acend").Value - OnePlatHealth)
            {
                _onePlatSet = true;
                RadianceRush.Instance.Log("[Stage1Modifier] Removiendo plataforma superior derecha.");
                GameObject.Find("Radiant Plat Small (10)")
                    ?.LocateMyFSM("radiant_plat")
                    ?.ChangeState(GetFsmEventByName(
                        GameObject.Find("Radiant Plat Small (10)").LocateMyFSM("radiant_plat"),
                        "SLOW VANISH"));

                FsmutilExt.GetAction<Wait>(_attackCommands, "Orb Antic", 0).time = 0.01f;
                FsmutilExt.GetAction<SetIntValue>(_attackCommands, "Orb Antic", 1).intValue = 5;
                FsmutilExt.GetAction<RandomInt>(_attackCommands, "Orb Antic", 2).min = 4;
                FsmutilExt.GetAction<RandomInt>(_attackCommands, "Orb Antic", 2).max = 6;
                FsmutilExt.GetAction<Wait>(_attackCommands, "Orb Summon", 2).time = 0.01f;
                FsmutilExt.GetAction<Wait>(_attackCommands, "Orb Pause", 0).time = 0.01f;
                FsmutilExt.GetAction<Wait>(_attackChoices, "Orb Recover", 0).time = 0.1f;
            }

            if (!_platSpikesSet &&
                _hm.hp < _phaseControl.FsmVariables.GetFsmInt("P5 Acend").Value - OnePlatHealth - PlatSpikesHealth)
            {
                _platSpikesSet = true;
                RadianceRush.Instance.Log("[Stage1Modifier] Activando spikes en plataforma.");
                _spikeClone?.LocateMyFSM("Control").SendEvent("UP");
                _spikeClone2?.LocateMyFSM("Control").SendEvent("UP");
                _spikeClone3?.LocateMyFSM("Control").SendEvent("UP");
                _spikeClone4?.LocateMyFSM("Control").SendEvent("UP");
                _spikeClone5?.LocateMyFSM("Control").SendEvent("UP");

                GameObject.Find("Radiant Plat Small (10)")
                    ?.LocateMyFSM("radiant_plat")
                    ?.ChangeState(GetFsmEventByName(
                        GameObject.Find("Radiant Plat Small (10)").LocateMyFSM("radiant_plat"),
                        "SLOW VANISH"));
            }
        }

        private void SetFullSpikes()
        {
            var s = _spikeMasterControl;
            string[] leftStates = { "Spikes Left", "Spikes Left", "Spikes Left", "Spikes Left", "Spikes Left" };
            for (int i = 0; i < 5; i++)
                FsmutilExt.GetAction<SendEventByName>(s, "Spikes Left", i).sendEvent = "UP";
            for (int i = 0; i < 5; i++)
                FsmutilExt.GetAction<SendEventByName>(s, "Spikes Right", i).sendEvent = "UP";

            FsmutilExt.GetAction<SendEventByName>(s, "Wave L", 2).sendEvent = "UP";
            FsmutilExt.GetAction<SendEventByName>(s, "Wave L", 3).sendEvent = "UP";
            FsmutilExt.GetAction<SendEventByName>(s, "Wave L", 4).sendEvent = "UP";
            FsmutilExt.GetAction<SendEventByName>(s, "Wave L", 5).sendEvent = "UP";
            FsmutilExt.GetAction<SendEventByName>(s, "Wave L", 6).sendEvent = "UP";
            FsmutilExt.GetAction<WaitRandom>(s, "Wave L", 7).timeMin = 0.1f;
            FsmutilExt.GetAction<WaitRandom>(s, "Wave L", 7).timeMax = 0.1f;
            FsmutilExt.GetAction<SendEventByName>(s, "Wave R", 2).sendEvent = "UP";
            FsmutilExt.GetAction<SendEventByName>(s, "Wave R", 3).sendEvent = "UP";
            FsmutilExt.GetAction<SendEventByName>(s, "Wave R", 4).sendEvent = "UP";
            FsmutilExt.GetAction<SendEventByName>(s, "Wave R", 5).sendEvent = "UP";
            FsmutilExt.GetAction<SendEventByName>(s, "Wave R", 6).sendEvent = "UP";
            FsmutilExt.GetAction<WaitRandom>(s, "Wave R", 7).timeMin = 0.1f;
            FsmutilExt.GetAction<WaitRandom>(s, "Wave R", 7).timeMax = 0.1f;
            s.SetState("Spike Waves");

            FsmutilExt.GetAction<Wait>(_attackCommands, "Orb Summon", 2).time = 0.1f;
            FsmutilExt.GetAction<SetIntValue>(_attackCommands, "Orb Antic", 1).intValue = 12;
            FsmutilExt.GetAction<RandomInt>(_attackCommands, "Orb Antic", 2).min = 10;
            FsmutilExt.GetAction<RandomInt>(_attackCommands, "Orb Antic", 2).max = 14;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 1", 2).delay = 0.3f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 1", 3).delay = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 1", 8).delay = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 1", 9).delay = 0.5f;
            FsmutilExt.GetAction<Wait>(_attackCommands, "EB 1", 10).time = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 2", 3).delay = 0.3f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 2", 4).delay = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 2", 8).delay = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 2", 9).delay = 0.5f;
            FsmutilExt.GetAction<Wait>(_attackCommands, "EB 2", 10).time = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 3", 3).delay = 0.3f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 3", 4).delay = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 3", 8).delay = 0.5f;
            FsmutilExt.GetAction<SendEventByName>(_attackCommands, "EB 3", 9).delay = 0.5f;
            FsmutilExt.GetAction<Wait>(_attackCommands, "EB 3", 10).time = 0.5f;

            RadianceRush.Instance.Log("[Stage1Modifier] Full spikes configurados.");
        }

        private void SetArena2()
        {
            FsmutilExt.GetAction<SetIntValue>(_attackCommands, "Orb Antic", 1).intValue = 12;
            FsmutilExt.GetAction<RandomInt>(_attackCommands, "Orb Antic", 2).min = 10;
            FsmutilExt.GetAction<RandomInt>(_attackCommands, "Orb Antic", 2).max = 14;
            FsmutilExt.GetAction<Wait>(_attackCommands, "Orb Summon", 2).time = 0.1f;

            FsmutilExt.GetAction<SetPosition>(_beamsweepercontrol, "Beam Sweep L", 3).x = 89f;
            FsmutilExt.GetAction<iTweenMoveBy>(_beamsweepercontrol, "Beam Sweep L", 5).vector = new Vector3(-75f, 0f, 0f);
            FsmutilExt.GetAction<iTweenMoveBy>(_beamsweepercontrol, "Beam Sweep L", 5).time = 3f;
            FsmutilExt.GetAction<SetPosition>(_beamsweepercontrol, "Beam Sweep R", 4).x = 32.6f;
            FsmutilExt.GetAction<iTweenMoveBy>(_beamsweepercontrol, "Beam Sweep R", 6).vector = new Vector3(75f, 0f, 0f);
            FsmutilExt.GetAction<iTweenMoveBy>(_beamsweepercontrol, "Beam Sweep R", 6).time = 3f;

            FsmutilExt.GetAction<SetPosition>(_beamsweeper2control, "Beam Sweep L", 2).x = 89f;
            FsmutilExt.GetAction<iTweenMoveBy>(_beamsweeper2control, "Beam Sweep L", 4).vector = new Vector3(-75f, 0f, 0f);
            FsmutilExt.GetAction<iTweenMoveBy>(_beamsweeper2control, "Beam Sweep L", 4).time = 3f;
            FsmutilExt.GetAction<SetPosition>(_beamsweeper2control, "Beam Sweep R", 3).x = 32.6f;
            FsmutilExt.GetAction<iTweenMoveBy>(_beamsweeper2control, "Beam Sweep R", 5).vector = new Vector3(75f, 0f, 0f);
            FsmutilExt.GetAction<iTweenMoveBy>(_beamsweeper2control, "Beam Sweep R", 5).time = 3f;
        }

        private void AddNailWall(string stateName, string eventName, float delay, int index)
        {
            FsmutilExt.InsertAction(_attackChoices, stateName, new SendEventByName
            {
                eventTarget = FsmutilExt.GetAction<SendEventByName>(_attackChoices, "Nail L Sweep", 0).eventTarget,
                sendEvent = eventName,
                delay = delay,
                everyFrame = false
            }, index);
        }

        private static FsmEvent GetFsmEventByName(PlayMakerFSM fsm, string eventName)
        {
            foreach (var fsmEvent in fsm.FsmEvents)
                if (fsmEvent.Name == eventName)
                    return fsmEvent;
            return null;
        }
    }
}