using System;
using UnityEngine;

[Serializable]
public class GameData
{
    [SerializeField] private float life;
    [SerializeField] private float maxLife;

    [SerializeField] private float mana;
    [SerializeField] private float maxMana;
    [SerializeField] private int potionsCount;

    [SerializeField] private int maxJumps;
    [SerializeField] private float damage;
    [SerializeField] private int currency;
    [SerializeField] private bool slide;
    [SerializeField] private bool dash;
    [SerializeField] private bool magicAttack;
    
    [SerializeField] private int scene;
    [SerializeField] private Vector3 savePosition;
    //Constructor
    public GameData()
    {
        life = 50f;
        maxLife = 50f;
        mana = 30f;
        maxMana = 30f;
        maxJumps = 1;
        damage = 10f;
        currency = 0;
        potionsCount = 3;
        scene = 1;
        slide = false;
        dash = false;
    }
    
    //
    public float Life
    {
        get { return life; }
        set { life = value; }
    }
    public float MaxLife
    {
        get { return maxLife; }
        set { maxLife = value; }
    }
    public float Mana
    {
        get { return mana; }
        set { mana = value; }
    }
    public float MaxMana
    {
        get { return maxMana; }
        set { maxMana = value; }
    }

    public int PotionsCount
    {
        get { return potionsCount; }
        set { potionsCount = value; }
    }
    public int MaxJumps
    {
        get { return maxJumps; }
        set { maxJumps = value; }
    }
    public float Damage
    {
        get { return damage; }
        set { damage = value; }
    }
    public int Currency
    {
        get { return currency; }
        set { currency = value; }
    }

    public bool Dash
    {
        get { return dash; }
        set { dash = value; }
    }

    public bool Slide
    {
        get { return slide; }
        set { slide = value; }
    }

    public bool MagicAttack
    {
        get { return magicAttack; }
        set { magicAttack = value; }
    }

    public int Scene
    {
        get { return scene; }
        set { scene = value; }
    }
    public Vector3 SavePosition
    {
        get { return savePosition; }
        set { savePosition = value; }
    }
}
