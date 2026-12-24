using System;
using UnityEngine;

[Serializable]
public class IntVariableReference
{
    [SerializeField] private int _constantValue;
    public IntVariable Variable;
    public bool IsConstant;
    
    public int Value
    {
        get
        {
            if (!IsConstant) return Variable.Value;

            return _constantValue;
        }
    }
}
