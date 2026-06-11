using UnityEngine;
using UnityEngine.InputSystem;
using R3;        // R3 core
using System.Collections;               

public class Player : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] float jumpSpeed;

    public float MaxLife => 100f;
    public ReactiveProperty<float> life { get; private set; } = new();

    PlayerInput playerInput;
    Rigidbody2D rb;

    bool isGrounded;

    [SerializeField] Sprite normalSprite;   // 通常
    [SerializeField] Sprite attackSprite;   // 攻撃モーション
    [SerializeField] float attackTime = 0.1f;

    SpriteRenderer sr;
    bool isAttacking;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        life.Value = MaxLife;
    }

    // Update is called once per frame
    void Update()
    {

        // 移動
        var move = playerInput.actions["Move"].ReadValue<Vector2>();
        if (move.x != 0f)
        {
            rb.linearVelocityX = move.x * speed;

            // 向き
            var localScale = transform.localScale;
            if (move.x < 0)
            {
                localScale.x = 1f;
            }
            else
            {
                localScale.x = -1f;
            }
            transform.localScale = localScale;
        }

        // ジャンプ
        if (playerInput.actions["Jump"].WasPressedThisFrame() && isGrounded)
        {
            rb.linearVelocityY = jumpSpeed;
        }

        if (playerInput.actions["Attack"].WasPressedThisFrame() && !isAttacking)
        {
            StartCoroutine(AttackRoutine());
        }

    }
    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.collider.CompareTag("Floor"))
            isGrounded = true;
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (col.collider.CompareTag("Floor"))
            isGrounded = false;
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;

        sr.sprite = attackSprite;          // 攻撃モーションに切り替え
        yield return new WaitForSeconds(attackTime);

        sr.sprite = normalSprite;          // 元に戻す
        isAttacking = false;
    }



}
