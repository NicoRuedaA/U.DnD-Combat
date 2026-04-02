using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitManager : MonoBehaviour
{
    // ── Singleton ─────────────────────────────────────────────────────────────
    private static UnitManager _instance;
    public static UnitManager instance
    {
        get
        {
            if (_instance == null)
                Debug.LogError("UnitManager instance is Null!");
            return _instance;
        }
    }

    // ── Estado interno ────────────────────────────────────────────────────────
    [SerializeField] private Unit _selectedUnit;        // visible en Inspector para debug
    private Hex     _previouslySelectedHex;
    private ActionMode _currentAction = ActionMode.None;

    // ── Unity lifecycle ───────────────────────────────────────────────────────
    private void Awake()
    {
        _instance = this;
    }

    // ── API pública llamada desde CanvasManager ───────────────────────────────

    /// <summary>
    /// El jugador ha pulsado Move o Attack en la UI.
    /// Se guarda el modo y se activa el estado correspondiente en la unidad.
    /// </summary>
    public void SetActionMode(ActionMode mode)
    {
        if (_selectedUnit == null)
        {
            Debug.LogWarning("SetActionMode: no hay unidad seleccionada.");
            return;
        }

        _currentAction = mode;

        switch (mode)
        {
            case ActionMode.Move:
                Debug.Log($"Modo MOVE activado para {_selectedUnit.name}");
                MovementSystem.instance.ShowRange(_selectedUnit);
                break;

            case ActionMode.Attack:
                Debug.Log($"Modo ATTACK activado para {_selectedUnit.name}");
                MovementSystem.instance.ShowAttackRange(_selectedUnit);
                break;
        }
    }

    // ── Handlers de selección (llamados desde SelectionManager via UnityEvent) ─

    /// <summary>
    /// El jugador ha hecho click sobre un GameObject con componente Unit.
    /// </summary>
    public void HandleUnitSelected(GameObject unit)
    {
        Unit unitReference = unit.GetComponent<Unit>();

        if (!IsPlayerTurn(unit)) return;

        // Caso: tenemos unidad seleccionada en modo Attack -> atacar al objetivo
        if (_selectedUnit != null && _currentAction == ActionMode.Attack)
        {
            if (unitReference == _selectedUnit)
            {
                Debug.Log("No puedes atacarte a ti mismo.");
                return;
            }
            PrepareForAttack(unitReference);
            return;
        }

        // Caso: click sobre la misma unidad seleccionada -> deseleccionar
        if (CheckIfTheSameUnitSelected(unitReference)) return;

        // Caso: seleccionar nueva unidad
        if (_selectedUnit != null) ClearOldSelection();

        _selectedUnit = unitReference;
        _selectedUnit.Select();
        _currentAction = ActionMode.None;

        CanvasManager.instance.EnableButtons();
        Debug.Log($"Unidad seleccionada: {_selectedUnit.name}. Elige accion (Move / Attack).");
    }

    /// <summary>
    /// El jugador ha hecho click sobre un hex del terreno.
    /// </summary>
    public void HandleTerrainSelect(GameObject hexGo)
    {
        if (_selectedUnit == null || GameManager.instance.TurnOwner == turnOwner.IA) return;

        if (_currentAction != ActionMode.Move)
        {
            Debug.Log("Selecciona primero la accion Move antes de elegir destino.");
            return;
        }

        Hex selectedHex = hexGo.GetComponentInParent<Hex>();
        if (selectedHex == null) return;

        if (HandleHexOutOfRange(selectedHex.HexCoords) || HandleSelectedHexIsUnitHex(selectedHex.HexCoords))
            return;

        HandleTargetHexSelected(selectedHex);
    }

    // ── Logica interna ────────────────────────────────────────────────────────

    private static bool IsPlayerTurn(GameObject unit)
    {
        return GameManager.instance.TurnOwner == turnOwner.player
               && unit.GetComponent<Unit>().IsMyTurn();
    }

    private bool CheckIfTheSameUnitSelected(Unit unitReference)
    {
        if (_selectedUnit == unitReference)
        {
            ClearOldSelection();
            return true;
        }
        return false;
    }

    private void PrepareForAttack(Unit targetUnit)
    {
        Debug.Log($"{_selectedUnit.name} ataca a {targetUnit.name}");
        _selectedUnit.Attack(targetUnit);
        CombatManager.instance.NextTurn();
        GameManager.instance.TurnOwner = turnOwner.player;
        ClearOldSelection();
    }

    private void HandleTargetHexSelected(Hex selectedHex)
    {
        // Primer click: mostrar camino
        if (_previouslySelectedHex == null || _previouslySelectedHex != selectedHex)
        {
            _previouslySelectedHex = selectedHex;
            MovementSystem.instance.ShowPath(selectedHex.HexCoords);
        }
        // Segundo click en el mismo hex: confirmar movimiento
        else
        {
            MovementSystem.instance.MoveUnit(_selectedUnit);
            GameManager.instance.TurnOwner = turnOwner.IA;
            _selectedUnit.MovementFinished += ResetTurn;
            ClearOldSelection();
        }
    }

    // ── Limpieza de seleccion ─────────────────────────────────────────────────

    public void ClearSelection()
    {
        if (_selectedUnit != null) _selectedUnit.MovementFinished -= ResetTurn;
        ClearOldSelection();
    }

    private void ClearOldSelection()
    {
        _previouslySelectedHex = null;
        _currentAction = ActionMode.None;

        if (_selectedUnit != null)
        {
            _selectedUnit.Deselect();
            MovementSystem.instance.HideRange();
            _selectedUnit = null;
        }

        CanvasManager.instance.DesableButtons();
    }

    // ── Comprobaciones ────────────────────────────────────────────────────────

    private bool HandleSelectedHexIsUnitHex(Vector3Int hexPosition)
    {
        foreach (var character in CombatManager.instance.CharactersList)
        {
            if (hexPosition == HexGrid.instance.GetClosestHex(character.transform.position))
            {
                Debug.Log("Hex ocupado por una unidad.");
                ClearOldSelection();
                return true;
            }
        }
        return false;
    }

    private bool HandleHexOutOfRange(Vector3Int hexPosition)
    {
        if (!MovementSystem.instance.IsHexInRange(hexPosition))
        {
            Debug.Log("Hex fuera de rango.");
            CanvasManager.instance.DesableButtons();
            return true;
        }
        return false;
    }

    // ── Callback fin de movimiento ────────────────────────────────────────────

    private void ResetTurn(Unit movedUnit)
    {
        movedUnit.MovementFinished -= ResetTurn;
        GameManager.instance.TurnOwner = turnOwner.player;
        Debug.Log("Turno devuelto al jugador.");
    }
}
