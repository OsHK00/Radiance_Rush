using UnityEngine;
using RadianceRush.Stages;

namespace RadianceRush
{
    // Se añade al GameManager cada vez que entramos a GG_Radiance.
    // Su unica responsabilidad es encontrar el GameObject de Radiance
    // y aplicarle el modificador que corresponde al stage actual.
    // La deteccion de victoria la maneja RushManager via On.HealthManager.Die.
    internal class RadianceFinder : MonoBehaviour
    {
        private GameObject _radiance;
        private bool _modifierApplied;

        private void Update()
        {
            // Una vez que encontramos a Radiance y le aplicamos el mod, no hacemos nada mas
            if (_modifierApplied) return;

            // Buscamos el GameObject en cada frame hasta encontrarlo
            // (tarda un poco en aparecer al cargar la escena)
            if (_radiance == null)
                _radiance = GameObject.Find("Absolute Radiance");

            if (_radiance == null) return;

            _modifierApplied = true;
            RadianceRush.Instance.Log($"[RadianceFinder] Encontrada Absolute Radiance. Aplicando modificador de stage {RushManager.rushStage}.");
            ApplyModifier();
        }

        private void ApplyModifier()
        {
            switch (RushManager.rushStage)
            {
                case 0:

                    RadianceRush.Instance.Log("[RadianceFinder] Stage 0: Sin modificadores. Radiance vanilla.");
                    break;

                case 1:
                    RadianceRush.Instance.Log("[RadianceFinder] Stage 1: Aplicando Stage1Modifier.");
                    _radiance.AddComponent<Stage1Modifier>();
                    break;

                default:
                    RadianceRush.Instance.Log($"[RadianceFinder] Stage {RushManager.rushStage}: No hay modificador definido para este stage.");
                    break;
            }
        }
    }
}