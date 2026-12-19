using UnityEngine;
using UnityEngine.AI;
using Blackout.Core;
using Blackout.CameraRig;
using Blackout.Power;
using Blackout.Player;
using Blackout.Shelter;

namespace Blackout.World
{
    public sealed class DistrictView : MonoBehaviour
    {
        public Transform left, right, rotor, resident;
        public GameObject lightsOn, radioOn, motorOn, canal, supply;
        public GameObject[] buildings;
        public Light torch;
        private Session run;
        private NavMeshAgent agent;
        private int revision = -1;
        private float gait;
        private void Start()
        {
            run = ServiceLocator.Instance.Resolve<Session>();
            new GameObject("Roadside").AddComponent<StreetDetails>().Setup(run);
            agent = GetComponent<NavMeshAgent>();
            var p = new Vector3(run.State.x,0,run.State.z);
            if (NavMesh.SamplePosition(p,out var hit,4,NavMesh.AllAreas)) agent.Warp(hit.position + Vector3.up * agent.baseOffset);
            FindAnyObjectByType<IsometricCameraRig>().SnapToTarget();
            Refresh();
        }
        private void Refresh()
        {
            revision = run.Revision;
            for (int i = 0; i < buildings.Length; i++) buildings[i].SetActive(!canal && run.State.Has((Room)(1 << i)));
            if (canal)
            {
                canal.SetActive(Pumpworks.Powered(run.State));
                supply.SetActive(Pumpworks.Pumping(run.State));
            }
            lightsOn.SetActive(!canal && run.Grid.Lit(Circuit.Lights));
            radioOn.SetActive(!canal && run.Grid.Lit(Circuit.Radio));
            motorOn.SetActive(!canal && run.State.running);
            resident.gameObject.SetActive(!canal && run.State.crew > 0);
            torch.enabled = run.Night;
            agent.speed = 4.6f - run.State.wounds * 0.45f;
        }
        private void Update()
        {
            if (run == null || run.State.industrial != (canal != null)) return;
            if (agent.isOnNavMesh && agent.isStopped != run.Clock.IsPaused) agent.isStopped = run.Clock.IsPaused;
            var pos = transform.position;
            run.State.x = pos.x;
            run.State.z = pos.z;
            if (run.Revision != revision) Refresh();
            if (run.Clock.IsPaused) return;
            if (run.State.running) rotor.Rotate(0,0,390 * Time.deltaTime);
            if (run.State.crew > 0)
            {
                Vector3 target = run.State.role == 0 ? new Vector3(-4,0,-5) :
                    run.State.role == 1 ? new Vector3(-7,0,-2) : new Vector3(-4,0,-1);
                resident.position = Vector3.MoveTowards(resident.position,target,Time.deltaTime * 1.6f);
            }
            float speed = agent.velocity.magnitude;
            gait += speed * Time.deltaTime * 3.4f;
            float angle = Mathf.Sin(gait) * Mathf.Min(1,speed) * 28;
            left.localRotation = Quaternion.Euler(angle,0,0);
            right.localRotation = Quaternion.Euler(-angle,0,0);
        }
    }
}
