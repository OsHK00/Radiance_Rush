using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ModCommon.Util;
using HutongGames.PlayMaker.Actions;
using UnityEngine;
using UnityEngine.SceneManagement;
using USceneManager = UnityEngine.SceneManagement.SceneManager;
using Modding;

namespace RadianceRush
{
    internal class RushManager : MonoBehaviour
    {
        internal static int rushStage = 0;
        internal static bool radianceDefeated = false;

        // Flag para evitar que TakeDamage dispare VictorySequence mas de una vez por pelea
        private bool _victoryTriggered = false;

        private string _previousScene = "";

        private void Awake()
        {
            rushStage = 0;
            radianceDefeated = false;
            _victoryTriggered = false;
            RadianceRush.Instance.Log("[RushManager] Awake. rushStage=0, flags reseteados.");
        }

        private void Start()
        {
            USceneManager.sceneLoaded += OnSceneLoaded;
            ModHooks.BeforeSceneLoadHook += OnBeforeSceneLoad;
            On.BossSceneController.DoDreamReturn += OnDoDreamReturn;
            On.HealthManager.TakeDamage += OnHealthManagerTakeDamage;
            RadianceRush.Instance.Log("[RushManager] Hooks registrados.");
        }

        private void OnDestroy()
        {
            USceneManager.sceneLoaded -= OnSceneLoaded;
            ModHooks.BeforeSceneLoadHook -= OnBeforeSceneLoad;
            On.BossSceneController.DoDreamReturn -= OnDoDreamReturn;
            On.HealthManager.TakeDamage -= OnHealthManagerTakeDamage;
            RadianceRush.Instance.Log("[RushManager] Hooks desregistrados (OnDestroy).");
        }

        private string OnBeforeSceneLoad(string sceneName)
        {
            _previousScene = GameManager.instance.sceneName;
            RadianceRush.Instance.Log($"[RushManager] BeforeSceneLoad: saliendo de '{_previousScene}', cargando '{sceneName}'.");
            return sceneName;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            RadianceRush.Instance.Log($"[RushManager] OnSceneLoaded: '{scene.name}'. previousScene='{_previousScene}'.");

            var existing = GetComponent<RadianceFinder>();
            if (existing != null)
            {
                RadianceRush.Instance.Log("[RushManager] Destruyendo RadianceFinder anterior.");
                Destroy(existing);
            }

            // Reseteamos flags al entrar a cualquier escena
            radianceDefeated = false;
            _victoryTriggered = false;
            RadianceRush.Instance.Log("[RushManager] Flags reseteados al cargar escena.");

            bool isValidEntry = _previousScene == "GG_Workshop" || _previousScene == "GG_Radiance";

            if (scene.name == "GG_Radiance" && isValidEntry)
            {
                RadianceRush.Instance.Log($"[RushManager] Entrada valida a GG_Radiance desde '{_previousScene}'. Stage actual: {rushStage}. Añadiendo RadianceFinder.");
                gameObject.AddComponent<RadianceFinder>();
            }
            else if (scene.name == "GG_Radiance")
            {
                RadianceRush.Instance.Log($"[RushManager] GG_Radiance cargada pero entrada no valida (previousScene='{_previousScene}'). Mod inactivo.");
            }
        }

        // Arreglar despues

        private void OnHealthManagerTakeDamage(On.HealthManager.orig_TakeDamage orig,
            HealthManager self, HitInstance hitInstance)
        {
            orig(self, hitInstance);

            if (GameManager.instance.sceneName != "GG_Radiance") return;
            if (self.gameObject.name != "Absolute Radiance") return;
            if (_victoryTriggered) return;

            int hpAfter = self.hp;
            RadianceRush.Instance.Log($"[RushManager] Absolute Radiance recibio daño. HP actual: {hpAfter}.");

            if (hpAfter <= 700)
            {
                RadianceRush.Instance.Log($"[RushManager] HP <= 700 detectado ({hpAfter}). Iniciando secuencia de victoria para stage {rushStage}.");
                _victoryTriggered = true;
                radianceDefeated = true;
                StartCoroutine(VictorySequence());
            }
        }

        private void OnDoDreamReturn(On.BossSceneController.orig_DoDreamReturn orig, BossSceneController self)
        {
            RadianceRush.Instance.Log($"[RushManager] DoDreamReturn llamado. radianceDefeated={radianceDefeated}.");

            if (radianceDefeated)
            {
                RadianceRush.Instance.Log("[RushManager] DoDreamReturn BLOQUEADO (Radiance derrotada, VictorySequence maneja la transicion).");
                return;
            }

            RadianceRush.Instance.Log("[RushManager] Jugador murio. Reseteando rush stage a 0.");
            rushStage = 0;
            _victoryTriggered = false;
            orig(self);
        }

        private IEnumerator VictorySequence()
        {
            RadianceRush.Instance.Log($"[RushManager] VictorySequence iniciada para stage {rushStage}. Esperando 3 segundos...");
            yield return new WaitForSecondsRealtime(3f);

            rushStage++;
            RadianceRush.Instance.Log($"[RushManager] Avanzando a stage {rushStage}. Llamando ReloadArena...");
            StartCoroutine(ReloadArena());
        }

        private IEnumerator ReloadArena()
        {
            RadianceRush.Instance.Log("[RushManager] ReloadArena: limpiando Radiant Nails...");

            var allObjects = Resources.FindObjectsOfTypeAll<GameObject>().ToList();
            int nailsDestroyed = 0;
            foreach (var obj in allObjects)
            {
                if (obj.name.Contains("Radiant Nail(Clone)"))
                {
                    obj.GetComponent<PolygonCollider2D>().enabled = false;
                    obj.GetComponent<MeshRenderer>().enabled = false;
                    obj.GetComponent<Rigidbody2D>().isKinematic = false;
                    obj.Recycle();
                    nailsDestroyed++;
                }
            }
            RadianceRush.Instance.Log($"[RushManager] Radiant Nails recicladas: {nailsDestroyed}.");

            RadianceRush.Instance.Log("[RushManager] Configurando dreamReturnScene y enviando eventos PlayMaker...");
            PlayerData.instance.dreamReturnScene = "GG_Workshop";
            PlayMakerFSM.BroadcastEvent("BOX DOWN DREAM");
            PlayMakerFSM.BroadcastEvent("CONVO CANCEL");

            RadianceRush.Instance.Log("[RushManager] Buscando objeto Inspect para transicion...");
            var inspect = RadianceRush.PreloadedObjects["Inspect"];
            var transition = inspect.LocateMyFSM("GG Boss UI").GetAction<CreateObject>("Transition", 0).gameObject;
            RadianceRush.Instance.Log($"[RushManager] Transition object encontrado: {transition.Value?.name ?? "NULL"}.");

            foreach (var fsm in transition.Value.GetComponentsInChildren<PlayMakerFSM>())
            {
                RadianceRush.Instance.Log($"[RushManager] Enviando GG TRANSITION OUT a FSM: {fsm.name}/{fsm.FsmName}.");
                fsm.SendEvent("GG TRANSITION OUT");
            }

            var hc = HeroController.instance;
            var gm = GameManager.instance;

            hc.ClearMPSendEvents();
            gm.TimePasses();
            gm.ResetSemiPersistentItems();
            hc.enterWithoutInput = true;
            hc.AcceptInput();

            RadianceRush.Instance.Log("[RushManager] Llamando BeginSceneTransition a GG_Radiance...");
            gm.BeginSceneTransition(new GameManager.SceneLoadInfo
            {
                SceneName = "GG_Radiance",
                EntryGateName = "door_dreamEnter",
                EntryDelay = 0,
                Visualization = GameManager.SceneLoadVisualizations.GodsAndGlory,
                PreventCameraFadeOut = true
            });

            RadianceRush.Instance.Log("[RushManager] Esperando WaitForFinishedEnteringScene...");
            yield return new WaitForFinishedEnteringScene();
            yield return null;
            yield return new WaitForSeconds(1f);

            RadianceRush.Instance.Log("[RushManager] Escena cargada. Arreglando medidor de alma.");
            hc.AddMPCharge(1);
            hc.AddMPCharge(-1);
            RadianceRush.Instance.Log("[RushManager] ReloadArena completado.");
        }
    }
}