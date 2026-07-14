using UnityEngine;
using ClashTico.Application.UseCases;
using ClashTico.Domain.Entities;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;
using ClashTico.Presentation.Cards;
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
        [SerializeField] private GameObject _arenaPrefab;

        [Header("Tower prefabs")]
        [SerializeField] private GameObject _volcanoGreenPrefab;
        [SerializeField] private GameObject _volcanoRedPrefab;
        [SerializeField] private GameObject _towerGreenPrefab;
        [SerializeField] private GameObject _towerRedPrefab;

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

        [Header("Phase 1 demo units (used as dummy opponents)")]
        [SerializeField] private string _rightDummyCardId = "la_cegua";

        [Header("Colors (fallback for placeholder sprites)")]
        [SerializeField] private Color _leftColor = new Color(0.20f, 0.80f, 0.20f);
        [SerializeField] private Color _rightColor = new Color(1.00f, 0.20f, 0.20f);

        [Header("Phase 2 components (auto-created if null)")]
        [SerializeField] private PlayerMatchController _playerMatch;
        [SerializeField] private CardsCanvas _cardsCanvas;
        [SerializeField] private HandInputController _handInput;
        [SerializeField] private GameStateController _gameState;

        private Unit _rightUnit;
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
        private float _rightUnitCooldown;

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
            EnsurePhase2Components();
            BuildArena();
            WirePhase2Events();
            LogSpawnSummary();
        }

        private void EnsurePhase2Components()
        {
            if (_playerMatch == null) _playerMatch = gameObject.AddComponent<PlayerMatchController>();
            if (_cardsCanvas == null) _cardsCanvas = gameObject.AddComponent<CardsCanvas>();
            if (_handInput == null) _handInput = gameObject.AddComponent<HandInputController>();
            if (_gameState == null) _gameState = gameObject.AddComponent<GameStateController>();

            var bootstrap = FindAnyObjectByType<Bootstrap>();
            var cardRepo = bootstrap?.Context?.CardRepository;
            _playerMatch.BuildDeck(new BuildMatchDeckUseCase(), cardRepo);
        }

        private void WirePhase2Events()
        {
            _cardsCanvas.Hand.OnCardClicked += HandleCardClicked;
            _handInput.OnDeploymentRequested += HandleDeploymentRequested;
            _handInput.OnPlacementCancelled += HandlePlacementCancelled;
            _playerMatch.OnStateChanged += RefreshPlayerUI;
            _gameState.OnStateChanged += HandleGameStateChanged;
        }

        private void HandleCardClicked(string cardId)
        {
            if (_gameState.Current != GameStateController.GameState.Playing) return;
            var data = _playerMatch.GetCardData(cardId);
            if (data == null) return;
            var sprite = data.Artwork;
            _handInput.SelectCard(cardId, data, sprite);
        }

        private void HandleDeploymentRequested(string cardId, TilePosition tile)
        {
            if (_gameState.Current != GameStateController.GameState.Playing) return;
            var bootstrap = FindAnyObjectByType<Bootstrap>();
            var deploy = bootstrap?.Context?.DeployCardUseCase;
            if (deploy == null) return;
            if (_playerMatch.TryDeploy(cardId, tile, deploy))
            {
                _playerMatch.RefillHand(new RefillHandUseCase());
                RefreshPlayerUI();
            }
        }

        private void HandlePlacementCancelled()
        {
            RefreshPlayerUI();
        }

        private void HandleGameStateChanged(GameStateController.GameState newState)
        {
            if (newState == GameStateController.GameState.Result)
            {
                _gameState.EnterResult(_winner ?? "DRAW");
            }
        }

        private void RefreshPlayerUI()
        {
            if (_playerMatch == null || _cardsCanvas == null) return;
            var cardIds = _playerMatch.Hand?.GetAll() ?? new System.Collections.Generic.List<string>();
            var cardData = new System.Collections.Generic.Dictionary<string, CardDisplayData>();
            foreach (var id in cardIds)
            {
                var d = _playerMatch.GetCardData(id);
                if (d != null) cardData[id] = d;
            }
            _cardsCanvas.Hand.SetHand(cardIds, cardData, _playerMatch.ElixirAmount, _handInput?.SelectedCardId);
            _cardsCanvas.ElixirBar.SetElixir(_playerMatch.ElixirAmount, _playerMatch.MaxElixir);
        }

        private void SetupCamera()
        {
            var cam = Camera.main;
            if (cam == null) return;
            cam.orthographic = false;
            var center = new Vector3(_widthTiles / 2f, 0f, _heightTiles / 2f);
            cam.transform.position = center + new Vector3(0f, 28f, -18f);
            cam.transform.LookAt(center);
            cam.fieldOfView = 50f;
        }

        private void BuildArena()
        {
            SetupCamera();
            DestroyLegacySprites();
            CreateFloor();
            SpawnAllTowers();
            SpawnDummyOpponent();
            RefreshPlayerUI();
        }

        private void DestroyLegacySprites()
        {
            var allRoot = gameObject.scene.GetRootGameObjects();
            var count = 0;
            foreach (var go in allRoot)
            {
                if (go == gameObject || go.GetComponent<Camera>() != null) continue;
                if (go.GetComponent<SpriteRenderer>() != null ||
                    go.name == "arena" || go.name.StartsWith("arena ("))
                {
                    Object.DestroyImmediate(go);
                    count++;
                }
            }
            Debug.Log($"[Arena] Destroyed {count} legacy/dynamic objects.");
        }

        private void CreateFloor()
        {
            if (_arenaPrefab != null)
            {
                var arena = Instantiate(_arenaPrefab);
                arena.name = "Arena_3D";
                arena.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
                var mr = arena.GetComponentInChildren<MeshRenderer>();
                if (mr != null)
                {
                    var b0 = mr.bounds;
                    Debug.Log($"[Arena] Original bounds: center={b0.center} size={b0.size} min={b0.min} max={b0.max}");
                    float multiplier;
                    if (b0.size.x < 0.01f || b0.size.z < 0.01f)
                        multiplier = 20f;
                    else
                    {
                        float scaleX = _widthTiles / b0.size.x;
                        float scaleZ = _heightTiles / b0.size.z;
                        multiplier = Mathf.Max(scaleX, scaleZ) * 1.5f;
                    }
                    Vector3 currentScale = arena.transform.localScale;
                    float finalScale = currentScale.x * multiplier;
                    arena.transform.localScale = new Vector3(finalScale, finalScale, finalScale);
                    var b1 = mr.bounds;
                    Debug.Log($"[Arena] Scaled x{finalScale}: bounds={b1.center}/{b1.size} min.y={b1.min.y}");
                    arena.transform.position = new Vector3(_widthTiles / 2f, -b1.min.y, _heightTiles / 2f);
                    var b2 = mr.bounds;
                    Debug.Log($"[Arena] Final bounds: center={b2.center} size={b2.size} pos={arena.transform.position}");
                }
                else
                {
                    Debug.LogWarning("[Arena] Arena_3D has no MeshRenderer!");
                    arena.transform.position = new Vector3(_widthTiles / 2f, 0f, _heightTiles / 2f);
                }
            }
            else
            {
                Debug.LogWarning("[Arena] _arenaPrefab is null!");
            }
        }

        private void SpawnAllTowers()
        {
            Debug.Log("[Arena] Spawning towers...");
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

            Debug.Log($"[Arena] Tower prefabs: V={_volcanoGreenPrefab?.name}, R={_towerRedPrefab?.name}");
            _kingLeftView = TowerFactory.Create(_kingLeft, _volcanoGreenPrefab, _leftColor, "Tower_King_Green");
            _princessLeftTopView = TowerFactory.Create(_princessLeftTop, _towerGreenPrefab, _leftColor, "Tower_Princess_Green_Top");
            _princessLeftBottomView = TowerFactory.Create(_princessLeftBottom, _towerGreenPrefab, _leftColor, "Tower_Princess_Green_Bottom");

            _kingRightView = TowerFactory.Create(_kingRight, _volcanoRedPrefab, _rightColor, "Tower_King_Red");
            _princessRightTopView = TowerFactory.Create(_princessRightTop, _towerRedPrefab, _rightColor, "Tower_Princess_Red_Top");
            _princessRightBottomView = TowerFactory.Create(_princessRightBottom, _towerRedPrefab, _rightColor, "Tower_Princess_Red_Bottom");

            _kingLeftActivated = false;
            _kingRightActivated = false;

            foreach (var v in new[] { _kingLeftView, _princessLeftTopView, _princessLeftBottomView, _kingRightView, _princessRightTopView, _princessRightBottomView })
            {
                if (v == null) Debug.LogWarning("[Arena] A tower view is null!");
                else Debug.Log($"[Arena] Tower {v.name} at {v.transform.position} has renderer: {v.GetComponentInChildren<MeshRenderer>() != null}");
            }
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

        private void SpawnDummyOpponent()
        {
            _rightUnit = CreateUnitFromStats(_rightDummyCardId, "La Cegua",
                hp: 600, dmg: 200, dmgType: DamageType.Physical,
                moveSpeed: 3.0f, attackSpeed: 0.8f, range: 1,
                pos: new TilePosition(_widthTiles - 3, _heightTiles - 6), side: PlayerSide.Right);
            _rightView = UnitFactory.Create(_rightUnit, _rightColor, $"Unit_{_rightDummyCardId}");
        }

        private static Unit CreateUnitFromStats(
            string id, string displayName, int hp, int dmg, DamageType dmgType,
            float moveSpeed, float attackSpeed, int range,
            TilePosition pos, PlayerSide side)
        {
            return new Unit(id, displayName, 1, "Phase 1 dummy opponent",
                hp, new Damage(dmg, dmgType), moveSpeed, attackSpeed, range, pos, side);
        }

        private void LogSpawnSummary()
        {
            Debug.Log($"[Arena] King Left  Lvl={_kingLeft.Level} HP={_kingLeft.MaxHp} DMG={_kingLeft.DamagePerSecond} (dormant)");
            Debug.Log($"[Arena] King Right Lvl={_kingRight.Level} HP={_kingRight.MaxHp} DMG={_kingRight.DamagePerSecond} (dormant)");
            Debug.Log($"[Arena] Princesses (active): Princess_L_Top HP={_princessLeftTop.MaxHp}, Princess_L_Bot HP={_princessLeftBottom.MaxHp}, Princess_R_Top HP={_princessRightTop.MaxHp}, Princess_R_Bot HP={_princessRightBottom.MaxHp}");
            Debug.Log($"[Arena] Dummy opponent: {_rightUnit.DisplayName} HP={_rightUnit.MaxHp}");
            Debug.Log($"[Arena] Player hand: {_playerMatch.Hand.Count} cards, deck remaining: {_playerMatch.Deck.Count}");
        }

        private void Update()
        {
            if (_matchOver) return;

            CheckPrincessFallen();

            TickTower(_kingLeft, _kingCooldown, ref _kingLeftCooldown, _kingLeftActivated);
            TickTower(_kingRight, _kingCooldown, ref _kingRightCooldown, _kingRightActivated);
            TickTower(_princessLeftTop, _princessCooldown, ref _princessLeftTopCooldown, true);
            TickTower(_princessLeftBottom, _princessCooldown, ref _princessLeftBottomCooldown, true);
            TickTower(_princessRightTop, _princessCooldown, ref _princessRightTopCooldown, true);
            TickTower(_princessRightBottom, _princessCooldown, ref _princessRightBottomCooldown, true);

            TickUnit(_rightUnit, ref _rightUnitCooldown);

            if (_gameState.Current == GameStateController.GameState.Playing && _playerMatch != null)
            {
                _playerMatch.TickElixir(Time.deltaTime);
            }

            CheckWinner();
        }

        private void TickTower(Tower tower, float maxCooldown, ref float cooldown, bool activated)
        {
            if (tower == null || tower.IsDestroyed || !activated) return;

            Unit nearest = FindNearestEnemyUnitInRange(tower);
            if (nearest == null) return;

            cooldown -= Time.deltaTime;
            if (cooldown <= 0f)
            {
                _resolveAttack.Resolve(tower, nearest);
                cooldown = maxCooldown;
            }
        }

        private Unit FindNearestEnemyUnitInRange(Tower tower)
        {
            Unit enemyUnit = tower.OwnerSide == PlayerSide.Left ? _rightUnit : FindLeftPlayerUnit();
            if (enemyUnit == null || enemyUnit.IsDead) return null;

            int dx = enemyUnit.Position.X - tower.Position.X;
            int dy = enemyUnit.Position.Y - tower.Position.Y;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            return dist <= tower.AttackRange ? enemyUnit : null;
        }

        private Unit FindLeftPlayerUnit()
        {
            return null;
        }

        private void TickUnit(Unit attacker, ref float cooldown)
        {
            if (attacker == null || attacker.IsDead) return;

            var (closestUnit, closestTower, dx, dy, dist) = FindClosestEnemy(attacker);
            if (closestUnit == null && closestTower == null) return;

            if (dist > attacker.AttackRange)
            {
                Vector2 dir = new Vector2(dx, dy);
                if (dir.sqrMagnitude < 0.0001f) return;
                dir.Normalize();
                float step = attacker.MovementSpeed * Time.deltaTime;
                int newX = Mathf.RoundToInt(attacker.Position.X + dir.x * step);
                int newY = Mathf.RoundToInt(attacker.Position.Y + dir.y * step);
                newX = Mathf.Clamp(newX, 0, _widthTiles - 1);
                newY = Mathf.Clamp(newY, 0, _heightTiles - 1);
                attacker.MoveTo(new TilePosition(newX, newY));
            }
            else
            {
                cooldown -= Time.deltaTime;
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

            Tower[] enemyTowers = attacker.OwnerSide == PlayerSide.Left
                ? new[] { _kingRight, _princessRightTop, _princessRightBottom }
                : new[] { _kingLeft, _princessLeftTop, _princessLeftBottom };

            if (attacker.OwnerSide == PlayerSide.Left && _rightUnit != null && !_rightUnit.IsDead)
            {
                int dx = _rightUnit.Position.X - attacker.Position.X;
                int dy = _rightUnit.Position.Y - attacker.Position.Y;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                if (dist < minDist)
                {
                    minDist = dist;
                    closestUnit = _rightUnit;
                    finalDx = dx;
                    finalDy = dy;
                }
            }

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
                $"Dummy Unit HP={_rightUnit?.CurrentHp ?? 0}/{_rightUnit?.MaxHp ?? 0}";
            Debug.Log($"[Arena] WINNER: {winner} | {_matchSummary}");
            if (_kingLeftView != null) Destroy(_kingLeftView.gameObject, 0.1f);
            if (_kingRightView != null) Destroy(_kingRightView.gameObject, 0.1f);
            if (_princessLeftTopView != null) Destroy(_princessLeftTopView.gameObject, 0.1f);
            if (_princessLeftBottomView != null) Destroy(_princessLeftBottomView.gameObject, 0.1f);
            if (_princessRightTopView != null) Destroy(_princessRightTopView.gameObject, 0.1f);
            if (_princessRightBottomView != null) Destroy(_princessRightBottomView.gameObject, 0.1f);
            if (_rightView != null) Destroy(_rightView.gameObject, 0.1f);

            _gameState.EnterResult(winner);
        }
    }
}