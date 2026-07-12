using UnityEngine;
using ClashTico.Application.UseCases;
using ClashTico.Domain.Entities;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;
using ClashTico.Presentation.Towers;
using ClashTico.Presentation.Units;
using ClashTico.Presentation.Wireup;

namespace ClashTico.Presentation.Arena
{
    public class ArenaController : MonoBehaviour
    {
        [Header("Arena dimensions (tiles)")]
        [SerializeField] private int _widthTiles = 18;
        [SerializeField] private int _heightTiles = 24;

        [Header("Arena visual")]
        [SerializeField] private Sprite _arenaSprite;
        [SerializeField] private Color _floorFallbackColor = new Color(0.22f, 0.32f, 0.18f);

        [Header("Tower sprites")]
        [SerializeField] private Sprite _volcanoLeftSprite;
        [SerializeField] private Sprite _volcanoRightSprite;
        [SerializeField] private Sprite _archerTowerLeftSprite;
        [SerializeField] private Sprite _archerTowerRightSprite;

        [Header("Player levels (MVP: hardcoded)")]
        [SerializeField] private int _leftPlayerLevel = 1;
        [SerializeField] private int _rightPlayerLevel = 1;

        [Header("King Tower (Volcano) stats (base, level 1)")]
        [SerializeField] private int _kingHp = 4000;
        [SerializeField] private int _kingDamage = 100;
        [SerializeField] private float _kingCooldown = 1.5f;
        [SerializeField] private int _kingRange = 5;

        [Header("Princess Tower (Archer Hut) stats (base, level 1)")]
        [SerializeField] private int _princessHp = 2500;
        [SerializeField] private int _princessDamage = 60;
        [SerializeField] private float _princessCooldown = 1.0f;
        [SerializeField] private int _princessRange = 4;

        [Header("Tower positions (tile coords)")]
        [SerializeField] private Vector2Int _kingLeftPos = new Vector2Int(8, 3);
        [SerializeField] private Vector2Int _princessLeftTopPos = new Vector2Int(3, 4);
        [SerializeField] private Vector2Int _princessLeftBottomPos = new Vector2Int(3, 19);
        [SerializeField] private Vector2Int _kingRightPos = new Vector2Int(9, 20);
        [SerializeField] private Vector2Int _princessRightTopPos = new Vector2Int(13, 4);
        [SerializeField] private Vector2Int _princessRightBottomPos = new Vector2Int(13, 19);

        [Header("Unit spawn points (tile coords)")]
        [SerializeField] private Vector2Int _leftUnitSpawnPos = new Vector2Int(3, 6);
        [SerializeField] private Vector2Int _rightUnitSpawnPos = new Vector2Int(14, 18);

        [Header("Phase 1 demo units (real card stats)")]
        [SerializeField] private string _leftCardId = "la_llorona";
        [SerializeField] private string _rightCardId = "la_cegua";

        [Header("Colors (fallback for placeholder sprites)")]
        [SerializeField] private Color _leftColor = new Color(0.30f, 0.70f, 1.00f);
        [SerializeField] private Color _rightColor = new Color(1.00f, 0.30f, 0.30f);

        private Unit _leftUnit;
        private Unit _rightUnit;
        private UnitView _leftView;
        private UnitView _rightView;

        private Tower _kingLeft, _kingRight;
        private Tower _princessLeftTop, _princessLeftBottom;
        private Tower _princessRightTop, _princessRightBottom;
        private TowerView _kingLeftView, _kingRightView;
        private TowerView _princessLeftTopView, _princessLeftBottomView;
        private TowerView _princessRightTopView, _princessRightBottomView;

        private float _kingLeftCooldown, _kingRightCooldown;
        private float _princessLeftTopCooldown, _princessLeftBottomCooldown;
        private float _princessRightTopCooldown, _princessRightBottomCooldown;
        private float _leftUnitCooldown, _rightUnitCooldown;

        private bool _kingLeftActivated, _kingRightActivated;

        private ResolveAttackUseCase _resolveAttack;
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
            LoadSpritesFromResources();
            BuildArena();
        }

        private void LoadSpritesFromResources()
        {
            if (_arenaSprite == null)
            {
                _arenaSprite = Resources.Load<Sprite>("Sprites/Environment/arena");
                Debug.Log($"[Arena] arena sprite: {(_arenaSprite != null ? "LOADED " + _arenaSprite.name + " " + _arenaSprite.rect.size : "FAILED")}");
            }
            if (_volcanoLeftSprite == null)
            {
                _volcanoLeftSprite = Resources.Load<Sprite>("Sprites/Towers/volcano_left");
                Debug.Log($"[Arena] volcano_left sprite: {(_volcanoLeftSprite != null ? "LOADED " + _volcanoLeftSprite.name : "FAILED")}");
            }
            if (_volcanoRightSprite == null)
            {
                _volcanoRightSprite = Resources.Load<Sprite>("Sprites/Towers/volcano_right");
                Debug.Log($"[Arena] volcano_right sprite: {(_volcanoRightSprite != null ? "LOADED " + _volcanoRightSprite.name : "FAILED")}");
            }
            if (_archerTowerLeftSprite == null)
            {
                _archerTowerLeftSprite = Resources.Load<Sprite>("Sprites/Towers/archer_tower_left");
                Debug.Log($"[Arena] archer_tower_left sprite: {(_archerTowerLeftSprite != null ? "LOADED " + _archerTowerLeftSprite.name : "FAILED")}");
            }
            if (_archerTowerRightSprite == null)
            {
                _archerTowerRightSprite = Resources.Load<Sprite>("Sprites/Towers/archer_tower_right");
                Debug.Log($"[Arena] archer_tower_right sprite: {(_archerTowerRightSprite != null ? "LOADED " + _archerTowerRightSprite.name : "FAILED")}");
            }

            int loaded = 0;
            if (_arenaSprite != null) loaded++;
            if (_volcanoLeftSprite != null) loaded++;
            if (_volcanoRightSprite != null) loaded++;
            if (_archerTowerLeftSprite != null) loaded++;
            if (_archerTowerRightSprite != null) loaded++;
            Debug.Log($"[Arena] Loaded {loaded}/5 sprites from Resources");
        }

        private void BuildArena()
        {
            CreateFloor();
            SpawnAllTowers();
            SpawnUnits();
            LogSpawnSummary();
        }

        private void CreateFloor()
        {
            if (_arenaSprite != null)
            {
                Vector2 spriteSize = _arenaSprite.rect.size;
                float ppu = _arenaSprite.pixelsPerUnit;
                Vector2 naturalSize = new Vector2(spriteSize.x / ppu, spriteSize.y / ppu);

                var arena = new GameObject("Arena");
                var sr = arena.AddComponent<SpriteRenderer>();
                sr.sprite = _arenaSprite;
                sr.color = Color.white;
                sr.sortingOrder = -1;
                arena.transform.localScale = new Vector3(
                    _widthTiles / Mathf.Max(0.001f, naturalSize.x),
                    _heightTiles / Mathf.Max(0.001f, naturalSize.y),
                    1f);
                arena.transform.position = new Vector3(_widthTiles / 2f, _heightTiles / 2f, 0f);
            }
            else
            {
                UnitFactory.CreateFloor(_widthTiles, _heightTiles, _floorFallbackColor);
            }
        }

        private void SpawnAllTowers()
        {
            _kingLeft = CreateTower("king_left", "Volcán Rey Izquierdo",
                TowerType.Corona, _kingHp, _kingDamage, _kingRange,
                new TilePosition(_kingLeftPos.x, _kingLeftPos.y), PlayerSide.Left);
            _princessLeftTop = CreateTower("princess_left_top", "Princesa Superior Izquierda",
                TowerType.Aldea, _princessHp, _princessDamage, _princessRange,
                new TilePosition(_princessLeftTopPos.x, _princessLeftTopPos.y), PlayerSide.Left);
            _princessLeftBottom = CreateTower("princess_left_bottom", "Princesa Inferior Izquierda",
                TowerType.Aldea, _princessHp, _princessDamage, _princessRange,
                new TilePosition(_princessLeftBottomPos.x, _princessLeftBottomPos.y), PlayerSide.Left);

            _kingRight = CreateTower("king_right", "Volcán Rey Derecho",
                TowerType.Corona, _kingHp, _kingDamage, _kingRange,
                new TilePosition(_kingRightPos.x, _kingRightPos.y), PlayerSide.Right);
            _princessRightTop = CreateTower("princess_right_top", "Princesa Superior Derecha",
                TowerType.Aldea, _princessHp, _princessDamage, _princessRange,
                new TilePosition(_princessRightTopPos.x, _princessRightTopPos.y), PlayerSide.Right);
            _princessRightBottom = CreateTower("princess_right_bottom", "Princesa Inferior Derecha",
                TowerType.Aldea, _princessHp, _princessDamage, _princessRange,
                new TilePosition(_princessRightBottomPos.x, _princessRightBottomPos.y), PlayerSide.Right);

            _kingLeftView = TowerFactory.Create(_kingLeft, _volcanoLeftSprite, _leftColor, "Tower_King_Left");
            _princessLeftTopView = TowerFactory.Create(_princessLeftTop, _archerTowerLeftSprite, _leftColor, "Tower_Princess_Left_Top");
            _princessLeftBottomView = TowerFactory.Create(_princessLeftBottom, _archerTowerLeftSprite, _leftColor, "Tower_Princess_Left_Bottom");

            _kingRightView = TowerFactory.Create(_kingRight, _volcanoRightSprite, _rightColor, "Tower_King_Right");
            _princessRightTopView = TowerFactory.Create(_princessRightTop, _archerTowerRightSprite, _rightColor, "Tower_Princess_Right_Top");
            _princessRightBottomView = TowerFactory.Create(_princessRightBottom, _archerTowerRightSprite, _rightColor, "Tower_Princess_Right_Bottom");

            _kingLeftActivated = false;
            _kingRightActivated = false;
        }

        private Tower CreateTower(string id, string displayName, TowerType kind,
            int baseHp, int baseDamage, int range,
            TilePosition position, PlayerSide side)
        {
            int level = side == PlayerSide.Left ? _leftPlayerLevel : _rightPlayerLevel;
            return new Tower(id, displayName, 0,
                kind == TowerType.Corona ? "Volcán Rey" : "Torre Princesa",
                kind, baseHp, baseDamage, range, position, side, level);
        }

        private void SpawnUnits()
        {
            _leftUnit = CreateUnitFromStats("la_llorona", "La Llorona",
                hp: 1400, dmg: 80, dmgType: DamageType.Physical,
                moveSpeed: 1.5f, attackSpeed: 1.5f, range: 1,
                pos: new TilePosition(_leftUnitSpawnPos.x, _leftUnitSpawnPos.y), side: PlayerSide.Left);

            _rightUnit = CreateUnitFromStats("la_cegua", "La Cegua",
                hp: 600, dmg: 200, dmgType: DamageType.Physical,
                moveSpeed: 3.0f, attackSpeed: 0.8f, range: 1,
                pos: new TilePosition(_rightUnitSpawnPos.x, _rightUnitSpawnPos.y), side: PlayerSide.Right);

            _leftView = UnitFactory.Create(_leftUnit, _leftColor, $"Unit_{_leftCardId}");
            _rightView = UnitFactory.Create(_rightUnit, _rightColor, $"Unit_{_rightCardId}");
        }

        private static Unit CreateUnitFromStats(
            string id, string displayName, int hp, int dmg, DamageType dmgType,
            float moveSpeed, float attackSpeed, int range,
            TilePosition pos, PlayerSide side)
        {
            return new Unit(id, displayName, 1, "Phase 1 demo unit",
                hp, new Damage(dmg, dmgType), moveSpeed, attackSpeed, range, pos, side);
        }

        private void LogSpawnSummary()
        {
            Debug.Log($"[Arena] King Left  Lvl={_kingLeft.Level} HP={_kingLeft.MaxHp} DMG={_kingLeft.DamagePerSecond} (dormant)");
            Debug.Log($"[Arena] King Right Lvl={_kingRight.Level} HP={_kingRight.MaxHp} DMG={_kingRight.DamagePerSecond} (dormant)");
            Debug.Log($"[Arena] Princesses (active): Princess_L_Top HP={_princessLeftTop.MaxHp}, Princess_L_Bot HP={_princessLeftBottom.MaxHp}, Princess_R_Top HP={_princessRightTop.MaxHp}, Princess_R_Bot HP={_princessRightBottom.MaxHp}");
            Debug.Log($"[Arena] Units: Left={_leftUnit.DisplayName} HP={_leftUnit.MaxHp}, Right={_rightUnit.DisplayName} HP={_rightUnit.MaxHp}");
        }

        private void Update()
        {
            if (_matchOver) return;
            float dt = Time.deltaTime;

            CheckPrincessFallen();

            TickTower(_kingLeft, _kingCooldown, ref _kingLeftCooldown, _kingLeftActivated, dt);
            TickTower(_kingRight, _kingCooldown, ref _kingRightCooldown, _kingRightActivated, dt);
            TickTower(_princessLeftTop, _princessCooldown, ref _princessLeftTopCooldown, true, dt);
            TickTower(_princessLeftBottom, _princessCooldown, ref _princessLeftBottomCooldown, true, dt);
            TickTower(_princessRightTop, _princessCooldown, ref _princessRightTopCooldown, true, dt);
            TickTower(_princessRightBottom, _princessCooldown, ref _princessRightBottomCooldown, true, dt);

            TickUnit(_leftUnit, ref _leftUnitCooldown, dt);
            TickUnit(_rightUnit, ref _rightUnitCooldown, dt);

            CheckWinner();
        }

        private void TickTower(Tower tower, float maxCooldown, ref float cooldown, bool activated, float dt)
        {
            if (tower == null || tower.IsDestroyed || !activated) return;

            Unit nearest = FindNearestEnemyUnitInRange(tower);
            if (nearest == null) return;

            cooldown -= dt;
            if (cooldown <= 0f)
            {
                _resolveAttack.Resolve(tower, nearest);
                cooldown = maxCooldown;
            }
        }

        private Unit FindNearestEnemyUnitInRange(Tower tower)
        {
            Unit enemyUnit = tower.OwnerSide == PlayerSide.Left ? _rightUnit : _leftUnit;
            if (enemyUnit == null || enemyUnit.IsDead) return null;

            int dx = enemyUnit.Position.X - tower.Position.X;
            int dy = enemyUnit.Position.Y - tower.Position.Y;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            return dist <= tower.AttackRange ? enemyUnit : null;
        }

        private void TickUnit(Unit attacker, ref float cooldown, float dt)
        {
            if (attacker == null || attacker.IsDead) return;

            var (closestUnit, closestTower, dx, dy, dist) = FindClosestEnemy(attacker);
            if (closestUnit == null && closestTower == null) return;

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
                    if (closestTower != null)
                        _resolveAttack.Resolve(attacker, closestTower);
                    else
                        _resolveAttack.Resolve(attacker, closestUnit);
                    cooldown = 1f / Mathf.Max(0.1f, attacker.AttackSpeed);
                }
            }
        }

        private (Unit closestUnit, Tower closestTower, int dx, int dy, float dist)
            FindClosestEnemy(Unit attacker)
        {
            Unit closestUnit = null;
            Tower closestTower = null;
            float minDist = float.MaxValue;
            int finalDx = 0, finalDy = 0;

            Unit enemyUnit = attacker.OwnerSide == PlayerSide.Left ? _rightUnit : _leftUnit;
            if (enemyUnit != null && !enemyUnit.IsDead)
            {
                int dx = enemyUnit.Position.X - attacker.Position.X;
                int dy = enemyUnit.Position.Y - attacker.Position.Y;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                if (dist < minDist)
                {
                    minDist = dist;
                    closestUnit = enemyUnit;
                    finalDx = dx;
                    finalDy = dy;
                }
            }

            Tower[] enemyTowers = attacker.OwnerSide == PlayerSide.Left
                ? new[] { _kingRight, _princessRightTop, _princessRightBottom }
                : new[] { _kingLeft, _princessLeftTop, _princessLeftBottom };
            foreach (var tower in enemyTowers)
            {
                if (tower == null || tower.IsDestroyed) continue;
                int dx = tower.Position.X - attacker.Position.X;
                int dy = tower.Position.Y - attacker.Position.Y;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                if (dist < minDist)
                {
                    minDist = dist;
                    closestUnit = null;
                    closestTower = tower;
                    finalDx = dx;
                    finalDy = dy;
                }
            }

            return (closestUnit, closestTower, finalDx, finalDy, minDist);
        }

        private void CheckPrincessFallen()
        {
            if (!_kingLeftActivated
                && _princessLeftTop != null && _princessLeftTop.IsDestroyed
                && _princessLeftBottom != null && _princessLeftBottom.IsDestroyed)
            {
                _kingLeftActivated = true;
                Debug.Log("[Arena] Volcán Izquierdo se ACTIVA (ambas Princesas Izquierdas caídas)");
            }
            if (!_kingRightActivated
                && _princessRightTop != null && _princessRightTop.IsDestroyed
                && _princessRightBottom != null && _princessRightBottom.IsDestroyed)
            {
                _kingRightActivated = true;
                Debug.Log("[Arena] Volcán Derecho se ACTIVA (ambas Princesas Derechas caídas)");
            }
        }

        private void CheckWinner()
        {
            if (_kingLeft != null && _kingLeft.IsDestroyed && _kingRight != null && _kingRight.IsDestroyed)
            { EndMatch("DRAW"); return; }
            if (_kingLeft != null && _kingLeft.IsDestroyed) { EndMatch("RIGHT"); return; }
            if (_kingRight != null && _kingRight.IsDestroyed) { EndMatch("LEFT"); return; }
        }

        private void EndMatch(string winner)
        {
            _matchOver = true;
            _winner = winner;
            _matchSummary =
                $"Left Volcán HP={_kingLeft?.CurrentHp ?? 0}/{_kingLeft?.MaxHp ?? 0} | " +
                $"Right Volcán HP={_kingRight?.CurrentHp ?? 0}/{_kingRight?.MaxHp ?? 0} | " +
                $"Left Unit HP={_leftUnit?.CurrentHp ?? 0}/{_leftUnit?.MaxHp ?? 0} | " +
                $"Right Unit HP={_rightUnit?.CurrentHp ?? 0}/{_rightUnit?.MaxHp ?? 0}";
            Debug.Log($"[Arena] WINNER: {winner} | {_matchSummary}");
            if (_leftView != null) Destroy(_leftView.gameObject, 0.1f);
            if (_rightView != null) Destroy(_rightView.gameObject, 0.1f);
            if (_kingLeftView != null) Destroy(_kingLeftView.gameObject, 0.1f);
            if (_kingRightView != null) Destroy(_kingRightView.gameObject, 0.1f);
            if (_princessLeftTopView != null) Destroy(_princessLeftTopView.gameObject, 0.1f);
            if (_princessLeftBottomView != null) Destroy(_princessLeftBottomView.gameObject, 0.1f);
            if (_princessRightTopView != null) Destroy(_princessRightTopView.gameObject, 0.1f);
            if (_princessRightBottomView != null) Destroy(_princessRightBottomView.gameObject, 0.1f);
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(0, 0, Screen.width, 90), GUIContent.none);

            var leftStyle = new GUIStyle(GUI.skin.label);
            leftStyle.fontSize = 18;
            leftStyle.normal.textColor = Color.white;

            var rightStyle = new GUIStyle(GUI.skin.label);
            rightStyle.fontSize = 18;
            rightStyle.normal.textColor = Color.white;
            rightStyle.alignment = TextAnchor.UpperRight;

            string leftText = BuildSideText(PlayerSide.Left);
            string rightText = BuildSideText(PlayerSide.Right);

            GUI.Label(new Rect(10, 5, 700, 85), leftText, leftStyle);
            GUI.Label(new Rect(Screen.width - 710, 5, 700, 85), rightText, rightStyle);

            if (_matchOver)
            {
                var winStyle = new GUIStyle(GUI.skin.label);
                winStyle.fontSize = 56;
                winStyle.normal.textColor = Color.yellow;
                winStyle.alignment = TextAnchor.MiddleCenter;
                winStyle.fontStyle = FontStyle.Bold;
                GUI.Label(new Rect(0, Screen.height / 2 - 60, Screen.width, 80), $"WINNER: {_winner}", winStyle);

                var subStyle = new GUIStyle(GUI.skin.label);
                subStyle.fontSize = 18;
                subStyle.normal.textColor = Color.white;
                subStyle.alignment = TextAnchor.MiddleCenter;
                GUI.Label(new Rect(0, Screen.height / 2 + 20, Screen.width, 40), _matchSummary, subStyle);
            }
        }

        private string BuildSideText(PlayerSide side)
        {
            int level = side == PlayerSide.Left ? _leftPlayerLevel : _rightPlayerLevel;
            Tower king = side == PlayerSide.Left ? _kingLeft : _kingRight;
            Tower princessTop = side == PlayerSide.Left ? _princessLeftTop : _princessRightTop;
            Tower princessBottom = side == PlayerSide.Left ? _princessLeftBottom : _princessRightBottom;
            Tower[] enemyTowers = side == PlayerSide.Left
                ? new[] { _kingRight, _princessRightTop, _princessRightBottom }
                : new[] { _kingLeft, _princessLeftTop, _princessLeftBottom };
            bool kingDormant = side == PlayerSide.Left ? !_kingLeftActivated : !_kingRightActivated;

            string kingStatus = king == null ? "-" : $"Volcán Lvl {king.Level} HP {king.CurrentHp}/{king.MaxHp}{(kingDormant ? " 💤" : "")}";
            string princessStatus = princessTop == null ? "-"
                : $"Princesa Lvl {princessTop.Level} HP {princessTop.CurrentHp}/{princessTop.MaxHp} (Top) / {princessBottom?.CurrentHp ?? 0}/{princessBottom?.MaxHp ?? 0} (Bot)";

            string unitStatus;
            Unit ourUnit = side == PlayerSide.Left ? _leftUnit : _rightUnit;
            Unit enemyUnit = side == PlayerSide.Left ? _rightUnit : _leftUnit;
            if (ourUnit != null)
                unitStatus = $"{ourUnit.DisplayName} HP {ourUnit.CurrentHp}/{ourUnit.MaxHp}";
            else
                unitStatus = "Unit: -";

            int aliveTowers = 0;
            foreach (var t in enemyTowers) if (t != null && !t.IsDestroyed) aliveTowers++;
            string enemyTowersStatus = $"Enemigas vivas: {aliveTowers}/3";

            return $"LEFT King Lvl {level}\n{kingStatus}\n{princessStatus}\n{unitStatus}\n{enemyTowersStatus}";
        }
    }
}