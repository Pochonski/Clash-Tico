using UnityEngine;
using ClashTico.Application.UseCases;
using ClashTico.Domain.Entities;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;
using ClashTico.Presentation.Units;
using ClashTico.Presentation.Wireup;

namespace ClashTico.Presentation.Arena
{
    public class ArenaController : MonoBehaviour
    {
        [Header("Arena dimensions (tiles)")]
        [SerializeField] private int _widthTiles = 18;
        [SerializeField] private int _heightTiles = 24;

        [Header("Spawn points (tile coords)")]
        [SerializeField] private int _leftSpawnX = 3;
        [SerializeField] private int _leftSpawnY = 4;
        [SerializeField] private int _rightSpawnX = 14;
        [SerializeField] private int _rightSpawnY = 4;

        [Header("Colors")]
        [SerializeField] private Color _floorColor = new Color(0.22f, 0.32f, 0.18f);
        [SerializeField] private Color _leftColor = new Color(0.30f, 0.70f, 1.00f);
        [SerializeField] private Color _rightColor = new Color(1.00f, 0.30f, 0.30f);

        [Header("Phase 1 demo units (real card stats)")]
        [SerializeField] private string _leftCardId = "la_llorona";
        [SerializeField] private string _rightCardId = "la_cegua";

        private Unit _leftUnit;
        private Unit _rightUnit;
        private UnitView _leftView;
        private UnitView _rightView;
        private ResolveAttackUseCase _resolveAttack;
        private float _leftCooldown;
        private float _rightCooldown;
        private bool _matchOver;
        private string _winner;
        private string _matchSummary;

        private void Awake()
        {
            var bootstrap = FindAnyObjectByType<Bootstrap>();
            if (bootstrap == null || bootstrap.Context == null)
            {
                Debug.LogError("[Arena] Bootstrap not found or Context not initialized.");
                enabled = false;
                return;
            }
            _resolveAttack = bootstrap.Context.ResolveAttackUseCase;
            if (_resolveAttack == null)
            {
                Debug.LogError("[Arena] ResolveAttackUseCase missing from Context.");
                enabled = false;
                return;
            }
            BuildArena();
        }

        private void BuildArena()
        {
            UnitFactory.CreateFloor(_widthTiles, _heightTiles, _floorColor);
            UnitFactory.CreateSpawnMarker(new TilePosition(_leftSpawnX, _leftSpawnY), _leftColor, "Left");
            UnitFactory.CreateSpawnMarker(new TilePosition(_rightSpawnX, _rightSpawnY), _rightColor, "Right");

            _leftUnit = CreateUnitFromStats("la_llorona", "La Llorona",
                hp: 1400, dmg: 80, dmgType: DamageType.Physical,
                moveSpeed: 1.5f, attackSpeed: 1.5f, range: 1,
                pos: new TilePosition(_leftSpawnX, _leftSpawnY), side: PlayerSide.Left);

            _rightUnit = CreateUnitFromStats("la_cegua", "La Cegua",
                hp: 600, dmg: 200, dmgType: DamageType.Physical,
                moveSpeed: 3.0f, attackSpeed: 0.8f, range: 1,
                pos: new TilePosition(_rightSpawnX, _rightSpawnY), side: PlayerSide.Right);

            _leftView = UnitFactory.Create(_leftUnit, _leftColor, $"Unit_{_leftCardId}");
            _rightView = UnitFactory.Create(_rightUnit, _rightColor, $"Unit_{_rightCardId}");

            Debug.Log($"[Arena] Spawned Left={_leftUnit.DisplayName} (HP {_leftUnit.MaxHp}, DMG {_leftUnit.AttackDamage.Amount}, SPD {_leftUnit.MovementSpeed}, ATK/S {_leftUnit.AttackSpeed})");
            Debug.Log($"[Arena] Spawned Right={_rightUnit.DisplayName} (HP {_rightUnit.MaxHp}, DMG {_rightUnit.AttackDamage.Amount}, SPD {_rightUnit.MovementSpeed}, ATK/S {_rightUnit.AttackSpeed})");
        }

        private static Unit CreateUnitFromStats(
            string id, string displayName, int hp, int dmg, DamageType dmgType,
            float moveSpeed, float attackSpeed, int range,
            TilePosition pos, PlayerSide side)
        {
            return new Unit(id, displayName, 1, "Phase 1 demo unit",
                hp, new Damage(dmg, dmgType), moveSpeed, attackSpeed, range, pos, side);
        }

        private void Update()
        {
            if (_matchOver) return;
            float dt = Time.deltaTime;
            TickUnit(_leftUnit, _rightUnit, ref _leftCooldown, dt);
            TickUnit(_rightUnit, _leftUnit, ref _rightCooldown, dt);
            CheckWinner();
        }

        private void TickUnit(Unit attacker, Unit target, ref float cooldown, float dt)
        {
            if (attacker.IsDead || target.IsDead) return;

            int dx = target.Position.X - attacker.Position.X;
            int dy = target.Position.Y - attacker.Position.Y;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);

            if (dist > attacker.AttackRange)
            {
                Vector2 dir = new Vector2(dx, dy);
                if (dir.sqrMagnitude < 0.0001f) return;
                dir.Normalize();
                float step = attacker.MovementSpeed * dt;
                int newX = Mathf.RoundToInt(attacker.Position.X + dir.x * step);
                int newY = Mathf.RoundToInt(attacker.Position.Y + dir.y * step);
                newX = Mathf.Clamp(newX, 0, _widthTiles - 1);
                newY = Mathf.Clamp(newY, 0, _heightTiles - 1);
                attacker.MoveTo(new TilePosition(newX, newY));
            }
            else
            {
                cooldown -= dt;
                if (cooldown <= 0f)
                {
                    _resolveAttack.Resolve(attacker, target);
                    cooldown = 1f / Mathf.Max(0.1f, attacker.AttackSpeed);
                }
            }
        }

        private void CheckWinner()
        {
            bool leftDead = _leftUnit.IsDead;
            bool rightDead = _rightUnit.IsDead;
            if (leftDead && rightDead) { EndMatch("DRAW"); return; }
            if (leftDead) { EndMatch("RIGHT"); return; }
            if (rightDead) { EndMatch("LEFT"); return; }
        }

        private void EndMatch(string winner)
        {
            _matchOver = true;
            _winner = winner;
            _matchSummary = $"Left={_leftUnit.DisplayName} HP={_leftUnit.CurrentHp}/{_leftUnit.MaxHp} | " +
                            $"Right={_rightUnit.DisplayName} HP={_rightUnit.CurrentHp}/{_rightUnit.MaxHp}";
            Debug.Log($"[Arena] WINNER: {winner} | {_matchSummary}");
            if (_leftView != null) Destroy(_leftView.gameObject, 0.1f);
            if (_rightView != null) Destroy(_rightView.gameObject, 0.1f);
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(0, 0, Screen.width, 50), GUIContent.none);

            var style = new GUIStyle(GUI.skin.label);
            style.fontSize = 22;
            style.normal.textColor = Color.white;

            string leftText = _leftUnit != null
                ? $"LEFT  {_leftUnit.DisplayName}  HP: {_leftUnit.CurrentHp} / {_leftUnit.MaxHp}"
                : "LEFT  -";
            string rightText = _rightUnit != null
                ? $"RIGHT {_rightUnit.DisplayName}  HP: {_rightUnit.CurrentHp} / {_rightUnit.MaxHp}"
                : "RIGHT -";
            GUI.Label(new Rect(10, 10, 600, 40), leftText, style);
            GUI.Label(new Rect(Screen.width - 610, 10, 600, 40), rightText, style);

            if (_matchOver)
            {
                var winStyle = new GUIStyle(GUI.skin.label);
                winStyle.fontSize = 56;
                winStyle.normal.textColor = Color.yellow;
                winStyle.alignment = TextAnchor.MiddleCenter;
                winStyle.fontStyle = FontStyle.Bold;
                GUI.Label(new Rect(0, Screen.height / 2 - 60, Screen.width, 80), $"WINNER: {_winner}", winStyle);

                var subStyle = new GUIStyle(GUI.skin.label);
                subStyle.fontSize = 20;
                subStyle.normal.textColor = Color.white;
                subStyle.alignment = TextAnchor.MiddleCenter;
                GUI.Label(new Rect(0, Screen.height / 2 + 20, Screen.width, 40), _matchSummary, subStyle);
            }
        }
    }
}