using System.Collections.Generic;
using UnityEngine;

namespace WorldBetweenAnswers
{
    /// <summary>
    /// Orchard of Almosts: paths that cannot all be taken. The moment the player commits to one
    /// branch, the Quiet prunes the other, together with whatever version of the evidence it held.
    /// </summary>
    public sealed class BranchPruner : MonoBehaviour
    {
        sealed class Branch
        {
            public Bounds Entry;
            public List<GameObject> Pieces;
            public List<Vector3> Rest;
            public string Label;
        }

        const float PruneSeconds = 2.5f;

        readonly List<Branch> _branches = new List<Branch>();
        int _chosen = -1;
        float _pruneT;

        public void AddBranch(Bounds entry, List<GameObject> pieces, string label)
        {
            var rest = new List<Vector3>();
            foreach (var piece in pieces) rest.Add(piece.transform.position);
            _branches.Add(new Branch { Entry = entry, Pieces = pieces, Rest = rest, Label = label });
        }

        void Update()
        {
            if (_chosen < 0)
            {
                var player = GameBootstrap.Instance != null ? GameBootstrap.Instance.Player : null;
                if (player == null) return;
                var point = player.transform.position + Vector3.up;
                for (int i = 0; i < _branches.Count; i++)
                {
                    if (!_branches[i].Entry.Contains(point)) continue;
                    _chosen = i;
                    HUD.Narrative("A branch is pruned", $"You step onto the {_branches[i].Label} branch, and behind you the other one withers. Some paths cannot all be taken.");
                    if (MissionRuntime.Instance != null) MissionRuntime.Instance.Log($"took the {_branches[i].Label} branch");
                    break;
                }
                return;
            }

            if (_pruneT >= 1f) return;
            _pruneT = Mathf.MoveTowards(_pruneT, 1f, Time.deltaTime / PruneSeconds);
            for (int b = 0; b < _branches.Count; b++)
            {
                if (b == _chosen) continue;
                var branch = _branches[b];
                for (int i = 0; i < branch.Pieces.Count; i++)
                {
                    var piece = branch.Pieces[i];
                    if (piece == null) continue;
                    piece.transform.position = branch.Rest[i] + Vector3.down * (10f * _pruneT * _pruneT);
                    if (_pruneT > 0.3f)
                        foreach (var col in piece.GetComponentsInChildren<Collider>()) col.enabled = false;
                    if (_pruneT >= 1f) piece.SetActive(false);
                }
            }
        }
    }
}
